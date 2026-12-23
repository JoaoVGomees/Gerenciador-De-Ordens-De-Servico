using GestaoOscAPI.Models.Enums;

namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Novos dados de um usuário existente.</summary>
    public class AtualizarUsuarioRequest
    {
        /// <summary>Nome completo.</summary>
        /// <example>Helena Prado</example>
        public string Nome { get; set; } = string.Empty;

        /// <summary>E-mail usado no login.</summary>
        /// <example>helena@empresa.com</example>
        public string Email { get; set; } = string.Empty;

        /// <summary>Nova senha. Deixe em branco para manter a atual.</summary>
        /// <example></example>
        public string Senha { get; set; } = string.Empty;

        /// <summary>O que o usuário pode fazer no sistema.</summary>
        public PerfilUsuario Perfil { get; set; }

        /// <summary>Setor pelo qual o usuário assina. Use Nenhum para quem não assina ordens.</summary>
        public Setor Setor { get; set; }
    }
}
