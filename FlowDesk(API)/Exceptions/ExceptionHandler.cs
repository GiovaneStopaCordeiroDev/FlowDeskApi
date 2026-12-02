using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk_API_.Exceptions
{
    public class ExceptionHandler : IExceptionHandler
    {

        private readonly ILogger<ExceptionHandler> _logger;

        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
            _logger = logger;
       
        }
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
        {
            int statusCode = exception switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                AcessoChamadoNegadoException => StatusCodes.Status403Forbidden,
                ExcluirChamadoAbertoException => StatusCodes.Status403Forbidden,
                UsuarioNaoTecnicoException => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            };
            if (statusCode == 500)
            {
                _logger.LogError(
                    exception, "Erro inesperado no FlowDesk");
            }

            context.Response.StatusCode = statusCode;

            var problema = new ProblemDetails
            {
                Status = statusCode,
                Title = statusCode == 500
                    ? "Erro interno do servidor"
                    : "Erro na operação",
                Detail = statusCode == 500
                    ? "Ocorreu um erro inesperado."
                    : exception.Message
            };

            await context.Response.WriteAsJsonAsync(
                problema,
                cancellationToken);

            return true;
        }

        

        
    }

}
