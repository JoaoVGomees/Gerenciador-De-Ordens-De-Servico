using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;
using GestaoOscAPI.Models.Requests;
using GestaoOscAPI.Models.Responses;
using GestaoOscAPI.Services;
using GestaoOscAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestaoOscAPI.Controllers;

[ApiController]
[Route("/auth")]
[Produces("application/json")]
public class UsuarioController : ControllerBase
{
    private readonly UsuarioService usuarioService;
    private readonly TokenService tokenService;

    public UsuarioController(UsuarioService usuarioService, TokenService tokenService)
    {
        this.usuarioService = usuarioService;
        this.tokenService = tokenService;
    }


    /// <summary>Faz login e devolve o token JWT.</summary>
    /// <remarks>
    /// Único endpoint público da API. O token devolvido vale 30 minutos e deve ser enviado
    /// nos demais endpoints no header <c>Authorization: Bearer {token}</c>.
    /// </remarks>
    /// <response code="200">Login aceito. Devolve o token e os dados do usuário (sem a senha).</response>
    /// <response code="400">JSON malformado ou campo enviado como <c>null</c>.</response>
    /// <response code="401">E-mail não cadastrado ou senha incorreta.</response>
    [Tags(ApiTags.Autenticacao)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Login", Exemplos.LoginCorpo)]
    [ExemploResposta(200, "Login aceito", Exemplos.LoginAceito)]
    [ExemploResposta(400, "Campo nulo", Exemplos.CampoNulo)]
    [ExemploResposta(401, "Credenciais recusadas", Exemplos.NaoAutorizado)]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        Usuario? user = usuarioService.ValidarLogin(request.Email, request.Senha);
        if (user == null)
            return Unauthorized();

        var token = tokenService.GerarToken(user);

        return Ok( new LoginResponse
        {
            Token = token,
            Usuario = UsuarioResponse.FromUsuario(user)
        });
    }

    /// <summary>Lista todos os usuários.</summary>
    /// <remarks>Qualquer usuário logado pode consultar. As senhas nunca são devolvidas.</remarks>
    /// <response code="200">Lista de usuários, sem as senhas.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(List<UsuarioResponse>), StatusCodes.Status200OK)]
    [Authorize]
    [ExemploResposta(200, "Usuários", Exemplos.ListaUsuarios)]
    [HttpGet("/usuarios")]
    public IActionResult ListarUsuarios()
    {
        var usuarios = usuarioService.ListarTodos();
        var usuariosResponse = usuarios.Select(u => UsuarioResponse.FromUsuario(u)).ToList();

        return Ok(usuariosResponse);
    }

    /// <summary>Busca um usuário pelo id.</summary>
    /// <remarks>Devolve o perfil e o setor, que definem o que o usuário pode fazer nas ordens.</remarks>
    /// <param name="id">Id do usuário.</param>
    /// <response code="200">Usuário encontrado.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Usuário encontrado", Exemplos.Gerente)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [HttpGet("/usuarios/{id}")]
    public IActionResult BuscarUsuarioPorId(int id)
    {
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario == null)
            return NotFound();

        return Ok(UsuarioResponse.FromUsuario(usuario));
    }

    /// <summary>Busca um usuário pelo e-mail.</summary>
    /// <remarks>O e-mail vai na query string, por exemplo <c>/usuarios/email?email=helena@empresa.com</c>.</remarks>
    /// <param name="email">E-mail exato do cadastro.</param>
    /// <response code="200">Usuário encontrado.</response>
    /// <response code="400">O parâmetro <c>email</c> não foi informado.</response>
    /// <response code="404">Não existe usuário com esse e-mail.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Usuário encontrado", Exemplos.Gerente)]
    [ExemploResposta(400, "E-mail não informado", Exemplos.EmailAusente)]
    [ExemploResposta(404, "E-mail não cadastrado", Exemplos.NaoEncontrado)]
    [HttpGet("/usuarios/email")]
    public IActionResult BuscarUsuarioPorEmail([FromQuery] string email)
    {
        Usuario? usuario = usuarioService.BuscarPorEmail(email);

        if (usuario == null)
            return NotFound();

        return Ok(UsuarioResponse.FromUsuario(usuario));
    }

    /// <summary>Lista os usuários de um setor.</summary>
    /// <remarks>Usado para saber quem pode assinar por Qualidade, Engenharia ou Producao.</remarks>
    /// <param name="setor">Setor desejado: Qualidade, Engenharia, Producao ou Nenhum.</param>
    /// <response code="200">Usuários do setor (lista vazia se não houver nenhum).</response>
    /// <response code="400">O setor não existe.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(List<UsuarioResponse>), StatusCodes.Status200OK)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Com usuários", Exemplos.ListaGerentes)]
    [ExemploResposta(200, "Setor sem usuários", Exemplos.ListaVazia)]
    [ExemploResposta(400, "Setor inválido", Exemplos.SetorInvalido)]
    [HttpGet("/usuarios/gerentes/{setor}")]
    public IActionResult BuscarGerentesPorSetor(Setor setor)
    {
        var gerentes = usuarioService.BuscarPorSetor(setor);

        var response = gerentes.Select(u => UsuarioResponse.FromUsuario(u)).ToList();

        return Ok(response);
    }

    /// <summary>Cadastra um usuário (apenas administradores).</summary>
    /// <remarks>
    /// O campo <c>adminId</c> do corpo precisa ser o id de um Administrador.
    /// A senha é gravada com hash BCrypt e nunca é devolvida pela API.
    /// </remarks>
    /// <response code="200">Usuário cadastrado.</response>
    /// <response code="400">JSON malformado, campo enviado como <c>null</c>, ou perfil/setor inexistente.</response>
    /// <response code="401">Token inválido, ou o <c>adminId</c> informado não é de um Administrador.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Gerente de setor", Exemplos.CriarGerente)]
    [ExemploCorpo("Emitente", Exemplos.CriarEmitente)]
    [ExemploResposta(200, "Usuário cadastrado", Exemplos.Gerente)]
    [ExemploResposta(400, "Campo nulo", Exemplos.CampoNulo)]
    [ExemploResposta(401, "Quem cadastra não é administrador", Exemplos.NaoAutorizado)]
    [HttpPost("/usuarios")]
    public IActionResult InserirUsuario([FromBody] CriarUsuarioRequest request)
    {
        Usuario? usuario = usuarioService.CriarUsuario(request.Nome, request.Email, request.Senha, request.Perfil, request.Setor, request.AdminId);

        if (usuario == null)
            return Unauthorized();

        return Ok(UsuarioResponse.FromUsuario(usuario));

    }

    /// <summary>Atualiza os dados de um usuário (apenas administradores).</summary>
    /// <remarks>
    /// Quem faz a alteração é identificado pelo token. Envie <c>senha</c> em branco
    /// (ou omita o campo) para manter a senha atual.
    /// </remarks>
    /// <param name="id">Id do usuário a alterar.</param>
    /// <param name="request">Novos dados do usuário.</param>
    /// <response code="200">Usuário atualizado.</response>
    /// <response code="400">Corpo ou <c>id</c> com formato inválido.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Administrador.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Manter a senha", Exemplos.AtualizarSemSenha)]
    [ExemploCorpo("Trocar a senha", Exemplos.AtualizarComSenha)]
    [ExemploResposta(200, "Usuário atualizado", Exemplos.Gerente)]
    [ExemploResposta(400, "Campo nulo", Exemplos.CampoNulo)]
    [ExemploResposta(401, "Quem altera não é administrador", Exemplos.NaoAutorizado)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [HttpPut("/usuarios/{id}")]
    public IActionResult AtualizarUsuario(int id, [FromBody] AtualizarUsuarioRequest request)
    {

        var logadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var logado = usuarioService.BuscarPorId(logadoId);

        if (logado == null || logado.Perfil != PerfilUsuario.Administrador)
            return Unauthorized();

        Usuario? usuario = usuarioService.BuscarPorId(id);
        if (usuario == null)
            return NotFound();

        usuario.Nome = request.Nome;
        usuario.Email = request.Email;

        if (!string.IsNullOrWhiteSpace(request.Senha))
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        usuario.Perfil = request.Perfil;
        usuario.Setor = request.Setor;

        usuarioService.Atualizar(usuario);
        return Ok(UsuarioResponse.FromUsuario(usuario));
    }

    /// <summary>Exclui um usuário (apenas administradores).</summary>
    /// <remarks>Quem faz a exclusão é identificado pelo token.</remarks>
    /// <param name="id">Id do usuário a excluir.</param>
    /// <response code="200">Usuário excluído. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Administrador.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(401, "Quem exclui não é administrador", Exemplos.NaoAutorizado)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [HttpDelete("/usuarios/{id}")]
    public IActionResult DeletarUsuario (int id)
    {
        var logadoId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
        var logado = usuarioService.BuscarPorId(logadoId);

        if (logado == null || logado.Perfil != PerfilUsuario.Administrador)
            return Unauthorized();


        Usuario? usuario = usuarioService.BuscarPorId(id);
        if (usuario == null) 
            return NotFound();

        usuarioService.Deletar(id);
        return Ok();

    }
}

