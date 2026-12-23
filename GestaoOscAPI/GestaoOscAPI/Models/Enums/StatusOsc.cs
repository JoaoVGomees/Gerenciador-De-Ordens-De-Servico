namespace GestaoOscAPI.Models.Enums
{
    /// <summary>
    /// Etapa da ordem: AguardandoAssinaturas (faltam setores), AguardandoValidacao (os três assinaram),
    /// Concluida (validada pelo administrador) ou Cancelada (encerrada sem conclusão).
    /// </summary>
    public enum StatusOsc
    {
        AguardandoAssinaturas,
        AguardandoValidacao,
        Concluida,
        Cancelada

    }
}
