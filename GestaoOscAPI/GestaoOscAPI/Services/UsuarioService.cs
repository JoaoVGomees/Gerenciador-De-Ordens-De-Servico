using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;
using GestaoOscAPI.Models.Responses;
using GestaoOscAPI.Repositories;
using System.Security.Claims;

namespace GestaoOscAPI.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository usuarioRepository;

        public UsuarioService(UsuarioRepository usuarioRepository)
        {
            this.usuarioRepository = usuarioRepository;
        }


        public Usuario? CriarUsuario(string nome, string email, string senha, PerfilUsuario perfil, Setor setor, int adminId)
        {
            Usuario? admin = usuarioRepository.BuscarPorId(adminId);

            if (admin != null && admin.Perfil == PerfilUsuario.Administrador)
            {
                Usuario usuario = new Usuario
                {
                    Nome = nome,
                    Email = email,
                    Senha = BCrypt.Net.BCrypt.HashPassword(senha),
                    Perfil = perfil,
                    Setor = setor

                };

                usuarioRepository.Adicionar(usuario);
                return usuario;
            }

            return null;

        }


        public Usuario? ValidarLogin(string email, string senha)
        {
            Usuario? user = usuarioRepository.BuscarPorEmail(email);

            if (user == null)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(senha, user.Senha))
                return null;

            return user;
            
        }

        public List<Usuario> ListarTodos()
        {
            return usuarioRepository.ListarTodos();
        }

        /// <summary>
        /// Quem está fazendo a requisição, segundo o token. O perfil e o setor vêm do banco,
        /// então uma mudança de perfil vale na hora, sem esperar o token expirar.
        /// </summary>
        public Usuario? BuscarLogado(ClaimsPrincipal principal)
        {
            if (!int.TryParse(principal.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int id))
                return null;

            return usuarioRepository.BuscarPorId(id);
        }

        public Usuario? BuscarPorId(int id)
        {
            return usuarioRepository.BuscarPorId(id);
        }

        public Usuario? BuscarPorEmail(string email)
        {
            return usuarioRepository.BuscarPorEmail(email);
        }

        public List<Usuario> BuscarPorSetor(Setor setor)
        {
            return usuarioRepository.BuscarPorSetor(setor);
        }

        public bool Atualizar(Usuario usuario)
        {
            return usuarioRepository.Atualizar(usuario);
        }

        public bool Deletar(int id)
        {
            return usuarioRepository.Deletar(id);
        }

    }
}
