using System.Reflection;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace GestaoOscAPI.Swagger
{
    /// <summary>Toda a configuração do Swagger em um lugar só, para o Program.cs ficar enxuto.</summary>
    public static class SwaggerExtensions
    {
        public const string EsquemaBearer = "Bearer";

        private const string Descricao =
            "API para gerenciar o ciclo de vida de Ordens de Serviço: emissão, assinatura dos três setores " +
            "(Qualidade, Engenharia e Produção) e validação final pelo administrador.\n\n" +
            "Front-end: [os.joaovgomes.com.br](https://os.joaovgomes.com.br)\n\n" +
            "### Como testar por aqui\n" +
            "1. Execute `POST /auth/login` com e-mail e senha.\n" +
            "2. Copie o valor de `token` da resposta.\n" +
            "3. Clique em **Authorize**, cole o token (sem escrever `Bearer`) e confirme.\n\n" +
            "O token vale **30 minutos**. Depois disso os endpoints protegidos respondem `401` e é preciso logar de novo.\n\n" +
            "### Fluxo da ordem\n" +
            "`AguardandoAssinaturas` → `AguardandoValidacao` → `Concluida`, " +
            "podendo ir para `Cancelada` enquanto não estiver concluída.\n\n" +
            "### Perfis\n" +
            "- **Emitente**: emite ordens e acompanha as que emitiu.\n" +
            "- **Gerente**: assina as ordens em nome do seu setor.\n" +
            "- **Administrador**: conclui ou cancela ordens e gerencia usuários.\n" +
            "- **Executante**: apenas consulta.\n\n" +
            "Os enums (`perfil`, `setor`, `status`) trafegam como texto, por exemplo `\"Gerente\"` e `\"Producao\"`.\n\n" +
            "### Erros\n" +
            "- `400`: corpo ou parâmetro com formato inválido. O campo `errors` diz qual.\n" +
            "- `401` **sem corpo**: token ausente, inválido ou expirado. Faça login de novo.\n" +
            "- `401` **com corpo**: o token vale, mas a regra de negócio recusou a ação.\n" +
            "- `404`: o registro não existe.\n" +
            "- `409`: já existe outro usuário com esse e-mail.\n" +
            "- `429`: muitas tentativas de login erradas.";

        public static IServiceCollection AddSwaggerDocumentacao(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "GestaoOscAPI",
                    Version = "v1",
                    Description = Descricao,
                    Contact = new OpenApiContact
                    {
                        Name = "Repositório no GitHub",
                        Url = new Uri("https://github.com/JoaoVGomees/Gerenciador-De-Ordens-De-Servico")
                    }
                });

                // Esquema HTTP Bearer: no botão Authorize basta colar o token,
                // o Swagger acrescenta o prefixo "Bearer " sozinho.
                c.AddSecurityDefinition(EsquemaBearer, new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Cole apenas o token devolvido por POST /auth/login."
                });

                c.OperationFilter<AuthorizeOperationFilter>();
                c.OperationFilter<ExemplosOperationFilter>();
                c.DocumentFilter<TagsDocumentFilter>();

                // Sem isso, a descrição dos campos do tipo enum não aparece no schema.
                c.UseAllOfToExtendReferenceSchemas();

                // Leva os comentários /// dos controllers e dos models para a documentação.
                var arquivoXml = Path.Combine(
                    AppContext.BaseDirectory,
                    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

                if (File.Exists(arquivoXml))
                    c.IncludeXmlComments(arquivoXml);
            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentacao(this WebApplication app)
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "GestaoOscAPI v1");
                c.DocumentTitle = "GestaoOscAPI | Documentação";
                c.DocExpansion(DocExpansion.List);      // grupos abertos, endpoints recolhidos
                c.DefaultModelsExpandDepth(0);          // schemas recolhidos no fim da página
                c.DisplayRequestDuration();             // mostra o tempo de cada chamada
                c.EnablePersistAuthorization();         // mantém o token ao recarregar a página
                c.EnableTryItOutByDefault();            // já abre os campos prontos para testar
            });

            return app;
        }
    }
}
