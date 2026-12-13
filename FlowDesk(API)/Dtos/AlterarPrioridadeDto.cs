using FlowDesk_API_.Modelos;
using System.ComponentModel.DataAnnotations;
using static FlowDesk_API_.Modelos.PrioridadeChamadoEnum;

namespace FlowDesk_API_.Dtos
{
    public class AlterarPrioridadeDto
    {
        [Required(ErrorMessage = "A prioridade é obrigatória.")]
        public PrioridadeChamado PrioridadeChamado { get; set; }
    }
}
