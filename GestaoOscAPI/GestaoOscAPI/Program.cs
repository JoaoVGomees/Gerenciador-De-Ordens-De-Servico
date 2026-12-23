using GestaoOscAPI.Data;
using GestaoOscAPI.Repositories;
using GestaoOscAPI.Services;
using GestaoOscAPI.Swagger;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()
        );
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerDocumentacao();

builder.Services.AddCors();

// ← Registra o TokenService
builder.Services.AddScoped<TokenService>();

// Limite de tentativas de login (singleton: a contagem vale para todas as requisições)
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<LimiteLoginService>();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<OscRepository>();
builder.Services.AddScoped<UsuarioService>();
builder.Services.AddScoped<OscService>();


// Conexão com Supabase com PostgreeSQL
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//Conexão com o Oracle Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseOracle(builder.Configuration.GetConnectionString("DefaultConnection")));

// Consulta o banco periodicamente para o Oracle Always Free não desligar por inatividade
builder.Services.AddHostedService<ManterBancoAtivoService>();


// ← Configura o JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };

        // O token vale 30 minutos, mas quem foi excluído perde o acesso na hora.
        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = contexto =>
            {
                var usuarioService = contexto.HttpContext.RequestServices.GetRequiredService<UsuarioService>();

                if (contexto.Principal == null || usuarioService.BuscarLogado(contexto.Principal) == null)
                    contexto.Fail("O usuário deste token não existe mais.");

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwaggerDocumentacao();

app.UseCors(x => x.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
app.UseHttpsRedirection();
app.UseAuthentication(); // ← antes do UseAuthorization
app.UseAuthorization();
app.MapControllers();

app.Run();
