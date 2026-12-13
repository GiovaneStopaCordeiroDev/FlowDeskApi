using static FlowDesk_API_.Modelos.PrioridadeChamadoEnum;

namespace FlowDesk_API_.Interfaces
{
    public interface IClassificadorPrioridade
    {

        public Task<PrioridadeChamado> ClassificarPrioridade(string titulo, string descricao);

    }
}
