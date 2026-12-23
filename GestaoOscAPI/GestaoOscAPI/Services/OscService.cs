using GestaoOscAPI.Repositories;
using GestaoOscAPI.Models.Enums;
using GestaoOscAPI.Models.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestaoOscAPI.Services
{
    public class OscService
    {
        private readonly OscRepository oscRepository;

        public OscService(OscRepository oscRepository)
        {
            this.oscRepository = oscRepository;
        }

        public Osc CriarOsc(string descricao, string equipamento, string AcaoTomada, Usuario usuarioLogado)
        {
            Osc osc = new Osc 
            {
                Descricao = descricao.Trim(),
                Equipamento = equipamento.Trim(),
                AcaoTomada = AcaoTomada.Trim(),
                DataEmissao = DateTime.UtcNow,
                EmitenteId = usuarioLogado.Id,
                EmitenteNome = usuarioLogado.Nome,
                EmitenteSetor = usuarioLogado.Setor.ToString()

            };

            oscRepository.Adicionar(osc);
            return osc;
        } 

        public List<Osc> ListarTodas()
        {
            return oscRepository.ListarTodas();
        }

        public Osc? BuscarPorId(int id)
        {
            return oscRepository.BuscarPorId(id);
        }

        public List<Osc> BuscarPorEmitente(int emitenteId)
        {
            return oscRepository.BuscarPorEmitente(emitenteId);
        }

        public List<Osc> BuscarPorGerente(int usuarioId)
        {
            return oscRepository.BuscarPorGerente(usuarioId); 
        }

        public bool Concluir(int oscId, Usuario? usuario)
        {
            if (usuario == null || usuario.Perfil != PerfilUsuario.Administrador)
                return false;

            return Alterar(oscId, osc =>
            {
                if (osc.Status != StatusOsc.AguardandoValidacao)
                    return false;

                osc.Status = StatusOsc.Concluida;
                return true;
            });
        }

        public bool Cancelar(int oscId, Usuario? usuario)
        {
            if (usuario == null || usuario.Perfil != PerfilUsuario.Administrador)
                return false;

            return Alterar(oscId, osc =>
            {
                if (osc.Status == StatusOsc.Concluida)
                    return false;

                osc.Status = StatusOsc.Cancelada;
                return true;
            });
        }

        public bool AssinarOSC (int oscId, Usuario? usuario)
        {
            if (usuario == null || usuario.Perfil != PerfilUsuario.Gerente)
                return false;

            return Alterar(oscId, osc =>
            {
                if (osc.Status != StatusOsc.AguardandoAssinaturas)
                    return false;

                if (usuario.Setor == Setor.Qualidade && !osc.QualidadeAssinou)
                    osc.QualidadeAssinou = true;
                else if (usuario.Setor == Setor.Engenharia && !osc.EngenhariaAssinou)
                    osc.EngenhariaAssinou = true;
                else if (usuario.Setor == Setor.Producao && !osc.ProducaoAssinou)
                    osc.ProducaoAssinou = true;
                else
                    return false;

                if (osc.QualidadeAssinou && osc.EngenhariaAssinou && osc.ProducaoAssinou)
                    osc.Status = StatusOsc.AguardandoValidacao;

                return true;
            });
        }

        /// <summary>
        /// Aplica a regra e grava. Se outra pessoa mudou a ordem ao mesmo tempo, relê e
        /// confere a regra de novo com os dados atuais, em vez de sobrescrever.
        /// </summary>
        private bool Alterar(int oscId, Func<Osc, bool> regra)
        {
            const int tentativas = 5;

            for (int i = 0; i < tentativas; i++)
            {
                Osc? osc = oscRepository.BuscarPorId(oscId);

                if (osc == null || !regra(osc))
                    return false;

                if (oscRepository.Atualizar(osc))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Só o Administrador ou um Gerente do setor da ordem (o setor de quem a emitiu).
        /// Ordem emitida por alguém sem setor só pode ser excluída pelo Administrador.
        /// </summary>
        public bool PodeExcluir(Osc osc, Usuario? usuario)
        {
            if (usuario == null)
                return false;
            if (usuario.Perfil == PerfilUsuario.Administrador)
                return true;

            return usuario.Perfil == PerfilUsuario.Gerente
                && usuario.Setor != Setor.Nenhum
                && osc.EmitenteSetor == usuario.Setor.ToString();
        }

        public bool Deletar (int id)
        {
            return oscRepository.Deletar(id);
        }
    }
}
