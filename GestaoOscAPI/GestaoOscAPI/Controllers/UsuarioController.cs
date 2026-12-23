using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;
using GestaoOscAPI.Models.Requests;
using GestaoOscAPI.Models.Responses;
using GestaoOscAPI.Services;
using GestaoOscAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GestaoOscAPI.Controllers;

[ApiController]
[Route("/auth")]
[Produces("application/json")]
public class UsuarioController : ControllerBase
{
    private readonly UsuarioService usuarioService;
    private readonly TokenService tokenService;
    private readonly LimiteLoginService limiteLogin;

    public UsuarioController(UsuarioService usuarioService, TokenService tokenService, LimiteLoginService limiteLogin)
    {
        this.usuarioService = usuarioService;
        this.tokenService = tokenService;
        this.limiteLogin = limiteLogin;
    }


    /// <summary>Faz login e devolve o token JWT.</summary>
    /// <remarks>
    /// Único endpoint público da API. O token devolvido vale 30 minutos e deve ser enviado
    /// nos demais endpoints no header <c>Authorization: Bearer {token}</c>.
    /// Após 5 tentativas erradas do mesmo e-mail e IP, o login fica travado por até 15 minutos.
    /// </remarks>
    /// <response code="200">Login aceito. Devolve o token e os dados do usuário (sem a senha).</response>
    /// <response code="400">JSON malformado, ou e-mail ou senha em branco.</response>
    /// <response code="401">E-mail não cadastrado ou senha incorreta.</response>
    /// <response code="429">Muitas tentativas erradas. Espere até 15 minutos.</response>
    [Tags(ApiTags.Autenticacao)]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Login", Exemplos.LoginCorpo)]
    [ExemploResposta(200, "Login aceito", Exemplos.LoginAceito)]
    [ExemploResposta(400, "E-mail em branco", Exemplos.EmailEmBranco)]
    [ExemploResposta(401, "Credenciais recusadas", Exemplos.NaoAutorizado)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ExemploResposta(429, "Muitas tentativas", Exemplos.MuitasTentativas)]
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!limiteLogin.RegistrarTentativa(request.Email, HttpContext))
            return Problem($"Muitas tentativas de login. Tente de novo em {LimiteLoginService.JanelaMinutos} minutos.",
                statusCode: StatusCodes.Status429TooManyRequests);

        Usuario? user = usuarioService.ValidarLogin(request.Email, request.Senha);
        if (user == null)
            return Unauthorized();

        limiteLogin.Limpar(request.Email, HttpContext);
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
    /// Quem cadastra é identificado pelo token.
    /// A senha é gravada com hash BCrypt e nunca é devolvida pela API.
    /// </remarks>
    /// <response code="200">Usuário cadastrado.</response>
    /// <response code="400">JSON malformado, campo em branco, e-mail inválido, ou perfil/setor inexistente.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Administrador.</response>
    /// <response code="409">Já existe outro usuário com esse e-mail (maiúsculas e minúsculas contam como iguais).</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Gerente de setor", Exemplos.CriarGerente)]
    [ExemploCorpo("Emitente", Exemplos.CriarEmitente)]
    [ExemploResposta(200, "Usuário cadastrado", Exemplos.Gerente)]
    [ExemploResposta(400, "E-mail em branco", Exemplos.EmailEmBranco)]
    [ExemploResposta(401, "Quem cadastra não é administrador", Exemplos.NaoAutorizado)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ExemploResposta(409, "E-mail repetido", Exemplos.EmailRepetido)]
    [HttpPost("/usuarios")]
    public IActionResult InserirUsuario([FromBody] CriarUsuarioRequest request)
    {
        var logado = usuarioService.BuscarLogado(User);

        if (logado == null || logado.Perfil != PerfilUsuario.Administrador)
            return Unauthorized();

        if (usuarioService.EmailEmUso(request.Email))
            return Problem("Já existe um usuário com esse e-mail.", statusCode: StatusCodes.Status409Conflict);

        Usuario? usuario = usuarioService.CriarUsuario(request.Nome, request.Email, request.Senha, request.Perfil!.Value, request.Setor!.Value, logado);

        if (usuario == null)
            return Unauthorized();

        return Ok(UsuarioResponse.FromUsuario(usuario));

    }

    /// <summary>Atualiza os dados de um usuário (apenas administradores).</summary>
    /// <remarks>
    /// Quem faz a alteração é identificado pelo token. Envie <c>senha</c> em branco
    /// (ou omita o campo) para manter a senha atual. O administrador não pode tirar o próprio perfil de Administrador.
    /// </remarks>
    /// <param name="id">Id do usuário a alterar.</param>
    /// <param name="request">Novos dados do usuário.</param>
    /// <response code="200">Usuário atualizado.</response>
    /// <response code="400">Campo em branco, e-mail inválido, perfil/setor inexistente, <c>id</c> que não é número, ou administrador tirando o próprio perfil.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Administrador.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    /// <response code="409">Já existe outro usuário com esse e-mail (maiúsculas e minúsculas contam como iguais).</response>
    [Tags(ApiTags.Usuarios)]
    [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Authorize]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Manter a senha", Exemplos.AtualizarSemSenha)]
    [ExemploCorpo("Trocar a senha", Exemplos.AtualizarComSenha)]
    [ExemploResposta(200, "Usuário atualizado", Exemplos.Gerente)]
    [ExemploResposta(400, "E-mail em branco", Exemplos.EmailEmBranco)]
    [ExemploResposta(401, "Quem altera não é administrador", Exemplos.NaoAutorizado)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ExemploResposta(409, "E-mail repetido", Exemplos.EmailRepetido)]
    [HttpPut("/usuarios/{id}")]
    public IActionResult AtualizarUsuario(int id, [FromBody] AtualizarUsuarioRequest request)
    {

        var logado = usuarioService.BuscarLogado(User);

        if (logado == null || logado.Perfil != PerfilUsuario.Administrador)
            return Unauthorized();

        Usuario? usuario = usuarioService.BuscarPorId(id);
        if (usuario == null)
            return NotFound();

        if (id == logado.Id && request.Perfil != PerfilUsuario.Administrador)
            return Problem("Você não pode tirar o próprio perfil de Administrador.", statusCode: StatusCodes.Status400BadRequest);

        if (usuarioService.EmailEmUso(request.Email, id))
            return Problem("Já existe um usuário com esse e-mail.", statusCode: StatusCodes.Status409Conflict);

        usuario.Nome = request.Nome.Trim();
        usuario.Email = request.Email.Trim();

        if (!string.IsNullOrWhiteSpace(request.Senha))
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(request.Senha);

        usuario.Perfil = request.Perfil!.Value;
        usuario.Setor = request.Setor!.Value;

        usuarioService.Atualizar(usuario);
        return Ok(UsuarioResponse.FromUsuario(usuario));
    }

    /// <summary>Exclui um usuário (apenas administradores).</summary>
    /// <remarks>Quem faz a exclusão é identificado pelo token e não pode excluir a própria conta, para o sistema nunca ficar sem administrador.</remarks>
    /// <param name="id">Id do usuário a excluir.</param>
    /// <response code="200">Usuário excluído. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro, ou é o da própria conta.</response>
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
    [ExemploResposta(400, "Própria conta", Exemplos.PropriaConta)]
    [HttpDelete("/usuarios/{id}")]
    public IActionResult DeletarUsuario (int id)
    {
        var logado = usuarioService.BuscarLogado(User);

        if (logado == null || logado.Perfil != PerfilUsuario.Administrador)
            return Unauthorized();


        Usuario? usuario = usuarioService.BuscarPorId(id);
        if (usuario == null) 
            return NotFound();

        if (id == logado.Id)
            return Problem("Você não pode excluir a própria conta.", statusCode: StatusCodes.Status400BadRequest);

        usuarioService.Deletar(id);
        return Ok();

    }
}

