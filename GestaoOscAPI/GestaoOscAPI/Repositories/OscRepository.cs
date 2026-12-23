using GestaoOscAPI.Data;
using GestaoOscAPI.Models.Entities;
using GestaoOscAPI.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestaoOscAPI.Repositories
{
    public class OscRepository
    {
        private readonly AppDbContext context;

        public OscRepository(AppDbContext context)
        {
            this.context = context;
        }

        public bool Adicionar(Osc osc)
        {
            context.Oscs.Add(osc);
            context.SaveChanges();
            return true;
        }

        public List<Osc> ListarTodas()
        {
            return context.Oscs.ToList();
        }

        public List<Osc> BuscarPorEmitente (int emitendeId)
        {
            return context.Oscs
                .Where(o => o.EmitenteId == emitendeId)
                .ToList();
        }

        public List<Osc> BuscarPorGerente(int usuarioId)
        {
            Usuario? usuario = context.Usuarios.FirstOrDefault(u => u.Id == usuarioId);
            if (usuario == null)
                return new List<Osc>();

            return context.Oscs
                .Where(o =>
                    o.Status == StatusOsc.AguardandoAssinaturas &&
                    ((usuario.Setor == Setor.Qualidade &&!o.QualidadeAssinou) ||
                    (usuario.Setor == Setor.Engenharia &&!o.EngenhariaAssinou) ||
                    (usuario.Setor == Setor.Producao && !o.ProducaoAssinou)))
                .ToList();
        }

        public Osc? BuscarPorId(int id)
        {
            return context.Oscs
                .FirstOrDefault(o => o.Id == id);
        }

        /// <summary>
        /// Devolve false se outra requisição mudou a ordem nesse meio-tempo.
        /// Nesse caso a ordem é recarregada do banco, pronta para uma nova tentativa.
        /// </summary>
        public bool Atualizar(Osc osc)
        {
            try
            {
                context.Oscs.Update(osc);
                context.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                context.Entry(osc).Reload();
                return false;
            }
        }

        public bool Deletar(int id)
        {
            Osc? osc = context.Oscs.FirstOrDefault(osc => osc.Id == id);

            if (osc == null)
                return false;

            try
            {
                context.Oscs.Remove(osc);
                context.SaveChanges();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                // Alguém assinou ou excluiu a ordem neste instante: relê e tenta de novo.
                context.Entry(osc).Reload();
                return Deletar(id);
            }
        }


    }
}
