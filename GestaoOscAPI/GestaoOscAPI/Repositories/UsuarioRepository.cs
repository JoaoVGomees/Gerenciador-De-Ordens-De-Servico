using GestaoOscAPI.Data;
using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;

namespace GestaoOscAPI.Repositories
{
    public class UsuarioRepository
    {
        private readonly AppDbContext context;

        public UsuarioRepository(AppDbContext context) 
        {
            this.context = context;
        }

        public bool Adicionar(Usuario usuario)
        {
            context.Usuarios.Add(usuario);
            context.SaveChanges();
            return true;
        }

        public List<Usuario> ListarTodos()
        {
            return context.Usuarios.ToList();
        }

        public Usuario? BuscarPorId(int id)
        {
            return context.Usuarios.FirstOrDefault(usuario => usuario.Id == id);
        }

        public Usuario? BuscarPorEmail(string email)
        {
            return context.Usuarios.FirstOrDefault(usuario => usuario.Email.Equals(email));
        }

        /// <summary>Ignora maiúsculas e espaços nas pontas. Use ignorarId ao editar, para não contar o próprio usuário.</summary>
        public bool EmailEmUso(string email, int? ignorarId = null)
        {
            string procurado = email.Trim().ToLower();

            // A comparação roda no banco, como um SELECT COUNT(*) com LOWER e TRIM no e-mail.
            return context.Usuarios.Count(usuario =>
                usuario.Email.Trim().ToLower() == procurado && usuario.Id != (ignorarId ?? 0)) > 0;
        }

        public List<Usuario> BuscarPorSetor(Setor setor)
        {
            return context.Usuarios.Where(usuario => usuario.Setor == setor).ToList();
        }

        public bool Atualizar(Usuario usuario)
        {
            context.Usuarios.Update(usuario);
            context.SaveChanges();
            return true;
        }

        public bool Deletar(int id)
        {
            Usuario? usuario = context.Usuarios.FirstOrDefault(usuario => usuario.Id == id);

            if (usuario == null)
                return false;

            context.Usuarios.Remove(usuario);
            context.SaveChanges();
            return true;
        }
    }
}
