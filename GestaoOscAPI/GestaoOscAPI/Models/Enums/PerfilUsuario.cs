namespace GestaoOscAPI.Models.Enums
{
    /// <summary>
    /// Perfil de acesso. Emitente emite ordens; Gerente assina pelo seu setor;
    /// Administrador conclui/cancela ordens e gerencia usuários; Executante apenas consulta.
    /// </summary>
    public enum PerfilUsuario
    {
        Emitente = 1,
        Gerente = 2,
        Administrador = 3,
        Executante = 4
    }
}
