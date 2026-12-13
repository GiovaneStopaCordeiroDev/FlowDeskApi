using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using OllamaSharp;

namespace FlowDesk_API_.Controllers
{
    [Route("api/v1/IAController")]
    [ApiController]
    public class IAController: ControllerBase
    {

        [HttpPost("PostIA")]
        public async Task<IActionResult> IaAsync([FromBody] Question question)
        {
            IChatClient client = new OllamaApiClient("http://localhost:11434", "llama3.2:3b");
            List<ChatMessage> messages = new List<ChatMessage>
            {
                new ChatMessage(ChatRole.System, "Você classifica a prioridade de chamados de suporte técnico.\r\nResponda APENAS com uma palavra: Baixa, Media, Alta ou Critica.\r\n\r\nCritérios:\r\n- Critica: a empresa inteira não consegue trabalhar, ou existe risco de segurança ou vazamento de dados.\r\n- Alta: um grupo ou setor não consegue trabalhar, ou a empresa inteira trabalha com dificuldade.\r\n- Media: uma pessoa não consegue trabalhar, ou um grupo trabalha com dificuldade.\r\n- Baixa: uma pessoa trabalha com dificuldade, ou é um pedido sem urgência.\r\n\r\nTítulo: ...\r\nDescrição: ..."),
                new ChatMessage(ChatRole.User, question.prompt)
            };

            var response = await client.GetResponseAsync(messages);
            return Ok(response.Text);
        }
    }

    public record Question(string prompt);
}
