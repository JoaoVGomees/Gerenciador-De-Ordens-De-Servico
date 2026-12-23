using GestaoOscAPI.Models.Enums;

namespace GestaoOscAPI.Models.Requests
{
    /// <summary>Dados para cadastrar um usuário.</summary>
    public class CriarUsuarioRequest
    {
        /// <summary>Nome completo.</summary>
        /// <example>Helena Prado</example>
        public string Nome { get; set; } = string.Empty;

        /// <summary>E-mail usado no login.</summary>
        /// <example>helena@empresa.com</example>
        public string Email { get; set; } = string.Empty;

        /// <summary>Senha inicial. É gravada com hash BCrypt.</summary>
        /// <example>senha-inicial</example>
        public string Senha { get; set; } = string.Empty;

        /// <summary>O que o usuário pode fazer no sistema.</summary>
        public PerfilUsuario Perfil { get; set; }

        /// <summary>Setor pelo qual o usuário assina. Use Nenhum para quem não assina ordens.</summary>
        public Setor Setor { get; set; }

        /// <summary>Id do Administrador que está fazendo o cadastro.</summary>
        /// <example>1</example>
        public int AdminId { get; set; }
    }
}
