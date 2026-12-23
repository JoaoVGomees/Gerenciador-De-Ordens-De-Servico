using GestaoOscAPI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Novos dados de um usuário existente.</summary>
    public class AtualizarUsuarioRequest
    {
        /// <summary>Nome completo.</summary>
        /// <example>Helena Prado</example>
        [Required(ErrorMessage = "Informe o nome.")]
        [StringLength(2000, ErrorMessage = "Use no máximo 2000 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        /// <summary>E-mail usado no login.</summary>
        /// <example>helena@empresa.com</example>
        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        [StringLength(2000, ErrorMessage = "Use no máximo 2000 caracteres.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>Nova senha. Deixe em branco para manter a atual.</summary>
        /// <example></example>
        public string Senha { get; set; } = string.Empty;

        /// <summary>O que o usuário pode fazer no sistema.</summary>
        [Required(ErrorMessage = "Informe o perfil.")]
        [EnumDataType(typeof(PerfilUsuario), ErrorMessage = "Perfil inexistente.")]
        public PerfilUsuario? Perfil { get; set; }

        /// <summary>Setor pelo qual o usuário assina. Use Nenhum para quem não assina ordens.</summary>
        [Required(ErrorMessage = "Informe o setor (use Nenhum para quem não tem).")]
        [EnumDataType(typeof(Setor), ErrorMessage = "Setor inexistente.")]
        public Setor? Setor { get; set; }
    }
}
