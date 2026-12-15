namespace FlowDesk_API_.RabbitMQ.Messages;

public record ChamadoPublicadoMensagem(Guid ChamadoId, string Titulo, string Descricao, DateTimeOffset DataCriacao);
