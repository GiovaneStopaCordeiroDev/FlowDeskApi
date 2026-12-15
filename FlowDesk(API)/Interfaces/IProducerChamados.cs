using FlowDesk_API_.RabbitMQ.Messages;

namespace FlowDesk_API_.Interfaces
{
    public interface IProducerChamados 
    {

        public Task PublicarChamadoAsync(ChamadoPublicadoMensagem chamado);

    }
}
