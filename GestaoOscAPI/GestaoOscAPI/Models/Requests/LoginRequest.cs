using System.ComponentModel.DataAnnotations;

namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Credenciais de acesso.</summary>
    public class LoginRequest
    {
        /// <summary>E-mail cadastrado.</summary>
        /// <example>admin@empresa.com</example>
        [Required(ErrorMessage = "Informe o e-mail.")]
        public string Email { get; set; } = string.Empty;

        /// <summary>Senha em texto puro (a API compara com o hash BCrypt salvo).</summary>
        /// <example>sua-senha</example>
        [Required(ErrorMessage = "Informe a senha.")]
        public string Senha { get; set; } = string.Empty;

    }
}
