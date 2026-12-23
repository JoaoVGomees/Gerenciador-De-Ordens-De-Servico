namespace GestaoOscAPI.Models.Responses
{
    /// <summary>Resultado de um login aceito.</summary>
    public class LoginResponse
    {
        /// <summary>Token JWT, válido por 30 minutos.</summary>
        /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
        public string Token { get; set; } = string.Empty;

        /// <summary>Dados do usuário que entrou.</summary>
        public UsuarioResponse Usuario { get; set; } = new UsuarioResponse();
    }
}
