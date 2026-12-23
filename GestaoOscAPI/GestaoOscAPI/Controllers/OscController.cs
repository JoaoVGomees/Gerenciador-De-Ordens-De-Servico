using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;
using GestaoOscAPI.Models.Requests;
using GestaoOscAPI.Models.Responses;
using GestaoOscAPI.Services;
using GestaoOscAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;

namespace GestaoOscAPI.Controllers;

[Authorize]
[ApiController]
[Route("/osc")]
[Produces("application/json")]
public class OscController : ControllerBase
{
    private readonly OscService oscService;
    private readonly UsuarioService usuarioService;

    public OscController(OscService oscService, UsuarioService usuarioService)
    {
        this.oscService = oscService;
        this.usuarioService = usuarioService;
    }

    /// <summary>Lista todas as ordens de serviço.</summary>
    /// <remarks>Não filtra por perfil: qualquer usuário logado recebe todas as ordens, sem paginação.</remarks>
    /// <response code="200">Todas as ordens, em qualquer situação.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(typeof(IEnumerable<OscResponse>), StatusCodes.Status200OK)]
    [ExemploResposta(200, "Com ordens", Exemplos.ListaOrdens)]
    [ExemploResposta(200, "Sem ordens", Exemplos.ListaVazia)]
    [HttpGet]
    public IActionResult ListarTodas()
    {
        var oscs = oscService.ListarTodas();
        var oscsResponse = oscs.Select(osc => OscResponse.FromOsc(osc));
        return Ok(oscsResponse);
    }

    /// <summary>Busca uma ordem pelo id.</summary>
    /// <remarks>Mostra a etapa atual da ordem e quais setores já assinaram.</remarks>
    /// <param name="id">Id da ordem.</param>
    /// <response code="200">Ordem encontrada.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="404">Não existe ordem com esse id.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(typeof(OscResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Ordem em assinatura", Exemplos.OrdemEmAssinatura)]
    [ExemploResposta(200, "Ordem concluída", Exemplos.OrdemConcluida)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(404, "Ordem inexistente", Exemplos.NaoEncontrado)]
    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        Osc? osc = oscService.BuscarPorId(id);

        if (osc == null)
            return NotFound();

        return Ok(OscResponse.FromOsc(osc));
    }

    /// <summary>Lista as ordens emitidas por um usuário.</summary>
    /// <remarks>Traz as ordens em qualquer situação, inclusive concluídas e canceladas.</remarks>
    /// <param name="id">Id do emitente.</param>
    /// <response code="200">Ordens emitidas por ele, em qualquer situação.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(typeof(IEnumerable<OscResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Com ordens", Exemplos.ListaOrdens)]
    [ExemploResposta(200, "Nenhuma ordem emitida", Exemplos.ListaVazia)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [HttpGet("emitente/{id}")]
    public IActionResult BuscarPorEmitente(int id)
    {
        var emitente = usuarioService.BuscarPorId(id);

        if (emitente != null)
        {
            return Ok(oscService.BuscarPorEmitente(emitente.Id).Select(o => OscResponse.FromOsc(o)));
        }

        return NotFound();
    }

    /// <summary>Lista as ordens que aguardam a assinatura do setor de um gerente.</summary>
    /// <remarks>
    /// Devolve só as ordens em <c>AguardandoAssinaturas</c> que o setor desse usuário ainda não assinou.
    /// </remarks>
    /// <param name="id">Id do gerente.</param>
    /// <response code="200">Ordens pendentes para o setor (lista vazia se não houver).</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="404">Não existe usuário com esse id.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(typeof(IEnumerable<OscResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(200, "Com pendências", Exemplos.ListaPendentes)]
    [ExemploResposta(200, "Nada pendente", Exemplos.ListaVazia)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(404, "Usuário inexistente", Exemplos.NaoEncontrado)]
    [HttpGet("gerente/{id}")]
    public IActionResult BuscarPorGerente(int id)
    {
        var gerente = usuarioService.BuscarPorId(id);

        if (gerente != null)
        {
            return Ok(oscService.BuscarPorGerente(gerente.Id).Select(o => OscResponse.FromOsc(o)));
        }

        return NotFound();
    }

    /// <summary>Emite uma nova ordem de serviço (emitentes e administradores).</summary>
    /// <remarks>
    /// O emitente é o usuário logado, identificado pelo token.
    /// A ordem nasce em <c>AguardandoAssinaturas</c>, sem nenhuma assinatura, e não pode ser editada depois.
    /// </remarks>
    /// <response code="200">Ordem emitida.</response>
    /// <response code="400">JSON malformado, ou descrição, equipamento ou ação tomada em branco.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Emitente nem Administrador.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(typeof(OscResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploCorpo("Nova ordem", Exemplos.CriarOrdem)]
    [ExemploResposta(200, "Ordem emitida", Exemplos.OrdemEmitida)]
    [ExemploResposta(400, "Descrição em branco", Exemplos.DescricaoEmBranco)]
    [ExemploResposta(401, "Emissão recusada", Exemplos.NaoAutorizado)]
    [HttpPost]
    public IActionResult InserirOsc([FromBody] CriarOscRequest request)
    {
        Usuario? usuarioLogado = usuarioService.BuscarLogado(User);

        if (usuarioLogado == null ||
            (usuarioLogado.Perfil != PerfilUsuario.Emitente && usuarioLogado.Perfil != PerfilUsuario.Administrador))
            return Unauthorized();

        Osc osc = oscService.CriarOsc(request.Descricao, request.Equipamento, request.AcaoTomada, usuarioLogado);
        return Ok(OscResponse.FromOsc(osc));

    }

    /// <summary>Assina a ordem em nome do setor do gerente logado.</summary>
    /// <remarks>
    /// Quem assina é identificado pelo token, sem corpo na requisição.
    /// Qualquer Gerente do setor pode assinar, uma única vez por setor, e a assinatura não pode ser desfeita.
    /// Com as três assinaturas a ordem passa para <c>AguardandoValidacao</c>.
    /// </remarks>
    /// <param name="id">Id da ordem.</param>
    /// <response code="200">Assinatura registrada. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="401">
    /// Token inválido, ou a assinatura foi recusada: usuário não é Gerente, ordem inexistente ou fora de
    /// <c>AguardandoAssinaturas</c>, gerente sem setor, ou setor que já assinou.
    /// </response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(401, "Assinatura recusada", Exemplos.NaoAutorizado)]
    [HttpPost("{id}/assinar")]
    public IActionResult AssinarOsc(int id)
    {
        bool resultado = oscService.AssinarOSC(id, usuarioService.BuscarLogado(User));

        if (!resultado)
            return Unauthorized();

        return Ok();

    }

    /// <summary>Cancela a ordem (apenas administradores).</summary>
    /// <remarks>
    /// O administrador é identificado pelo token, sem corpo na requisição.
    /// Vale em qualquer etapa antes da conclusão. Repetir o cancelamento também responde 200. Uma ordem cancelada não pode ser reaberta.
    /// </remarks>
    /// <param name="id">Id da ordem.</param>
    /// <response code="200">Ordem cancelada. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="401">
    /// Token inválido, ou o cancelamento foi recusado: usuário não é Administrador,
    /// ordem inexistente ou já concluída.
    /// </response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(401, "Cancelamento recusado", Exemplos.NaoAutorizado)]
    [HttpPut("{id}/cancelar")]
    public IActionResult CancelarOsc(int id)
    {
        if (oscService.Cancelar(id, usuarioService.BuscarLogado(User)))
            return Ok();

        return Unauthorized();
    }

    /// <summary>Valida e conclui a ordem (apenas administradores).</summary>
    /// <remarks>
    /// O administrador é identificado pelo token, sem corpo na requisição.
    /// Só é possível quando a ordem está em <c>AguardandoValidacao</c>, ou seja, com as três assinaturas.
    /// </remarks>
    /// <param name="id">Id da ordem.</param>
    /// <response code="200">Ordem concluída. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="401">
    /// Token inválido, ou a conclusão foi recusada: usuário não é Administrador,
    /// ordem inexistente ou fora de <c>AguardandoValidacao</c>.
    /// </response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(401, "Conclusão recusada", Exemplos.NaoAutorizado)]
    [HttpPut("{id}/concluir")]
    public IActionResult ConcluirOsc(int id)
    {
        if (oscService.Concluir(id, usuarioService.BuscarLogado(User)))
            return Ok();

        return Unauthorized();
    }

    /// <summary>Exclui a ordem definitivamente (administrador ou gerente do setor da ordem).</summary>
    /// <remarks>
    /// O setor da ordem é o de quem a emitiu (<c>emitenteSetor</c>). Se ele for <c>Nenhum</c>, só o Administrador pode excluir.
    /// Quem exclui é identificado pelo token. Remove o registro do banco: para encerrar uma ordem mantendo o histórico, use o cancelamento.
    /// </remarks>
    /// <param name="id">Id da ordem.</param>
    /// <response code="200">Ordem excluída. Responde sem corpo.</response>
    /// <response code="400">O <c>id</c> não é um número inteiro.</response>
    /// <response code="401">Token inválido, ou o usuário logado não é Administrador nem Gerente do setor da ordem.</response>
    /// <response code="404">Não existe ordem com esse id.</response>
    [Tags(ApiTags.Ordens)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ExemploResposta(400, "Id inválido", Exemplos.IdInvalido)]
    [ExemploResposta(401, "Exclusão recusada", Exemplos.NaoAutorizado)]
    [ExemploResposta(404, "Ordem inexistente", Exemplos.NaoEncontrado)]
    [HttpDelete("{id}")]
    public IActionResult DeletarOsc(int id)
    {
        Osc? osc = oscService.BuscarPorId(id);

        if (osc == null)
            return NotFound();

        if (!oscService.PodeExcluir(osc, usuarioService.BuscarLogado(User)))
            return Unauthorized();

        if (oscService.Deletar(id))
            return Ok();

        return NotFound();
    }
}
