using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;

namespace GestaoOscAPI.Models.Responses
{
    /// <summary>Usuário como a API devolve: sem a senha.</summary>
    public class UsuarioResponse
    {
        /// <summary>Id do usuário.</summary>
        /// <example>2</example>
        public int Id { get; set; }

        /// <summary>Nome completo.</summary>
        /// <example>Helena Prado</example>
        public string Nome { get; set; } = string.Empty;

        /// <summary>E-mail usado no login.</summary>
        /// <example>helena@empresa.com</example>
        public string Email { get; set; } = string.Empty;

        /// <summary>O que o usuário pode fazer no sistema.</summary>
        public PerfilUsuario Perfil { get; set; }

        /// <summary>Setor pelo qual o usuário assina (Nenhum se não assina).</summary>
        public Setor Setor { get; set; }

        public static UsuarioResponse FromUsuario(Usuario usuario)
        {
            return new UsuarioResponse
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Perfil = usuario.Perfil,
                Setor = usuario.Setor
            };
        }
    }


}
