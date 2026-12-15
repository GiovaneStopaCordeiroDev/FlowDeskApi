using FlowDesk_API_.Controllers;
using FlowDesk_API_.Interfaces;
using FlowDesk_API_.Modelos;
using Microsoft.Extensions.AI;
using OllamaSharp;
using static FlowDesk_API_.Modelos.PrioridadeChamadoEnum;

namespace FlowDesk_API_.Services
{
    public class ClassificadorOllamaService : IClassificadorPrioridade
    {

        private readonly IChatClient _client;

        public ClassificadorOllamaService(IChatClient client)
        {
            _client = client;
        }
        public async Task<PrioridadeChamado> ClassificarPrioridade(string titulo, string descricao)
        {
            try
            {
                List<ChatMessage> messages = new List<ChatMessage>
                    {
                        new ChatMessage(ChatRole.System, "Você classifica a prioridade de chamados de suporte técnico.\r\nResponda APENAS com uma palavra: Baixa, Media, Alta ou Critica.\r\n\r\nCritérios:\r\n- Critica: a empresa inteira não consegue trabalhar, ou existe risco de segurança ou vazamento de dados.\r\n- Alta: um grupo ou setor não consegue trabalhar, ou a empresa inteira trabalha com dificuldade.\r\n- Media: uma pessoa não consegue trabalhar, ou um grupo trabalha com dificuldade.\r\n- Baixa: uma pessoa trabalha com dificuldade, ou é um pedido sem urgência. Se o chamado envolver segurança (golpe, e-mail pedindo senha, vírus, arquivos sequestrados, vazamento de dados, acesso indevido), a prioridade é SEMPRE Critica, não importa quantas pessoas sejam afetadas."),
                        new ChatMessage(ChatRole.User, $"Título: {titulo}\nDescrição: {descricao}")
                    };
                var resposta = await _client.GetResponseAsync(messages);
                var respostaTexto = resposta.Text.Trim().TrimEnd('.');
                var convertePrioridade = Enum.TryParse<PrioridadeChamado>(respostaTexto, ignoreCase: true, out var propriedade);

                if (convertePrioridade)
                {
                    return propriedade;
                }

                    return PrioridadeChamado.Media; // Valor padrão caso a classificação falhe

            }
            catch
            {
                return PrioridadeChamado.Media; // Valor padrão caso a classificação falhe
            }
        }
    }
}
