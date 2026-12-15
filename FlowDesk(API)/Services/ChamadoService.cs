using FlowDesk_API_.Context;
using FlowDesk_API_.Dtos;
using FlowDesk_API_.Exceptions;
using FlowDesk_API_.Interfaces;
using FlowDesk_API_.Modelos;
using FlowDesk_API_.RabbitMQ.Messages;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static FlowDesk_API_.Modelos.StatusChamadoEnum;

namespace FlowDesk_API_.Services
{
    public class ChamadoService
    {

        private FlowDeskContext _context;
        private readonly UserManager<Usuario> _userManager;
        private readonly IProducerChamados _producerChamados;

        private readonly IClassificadorPrioridade _classificadorPrioridade; 
        public ChamadoService(FlowDeskContext context, UserManager<Usuario> userManager, IProducerChamados producerChamados, IClassificadorPrioridade classificadorPrioridade)
        {
            _context = context;
            _userManager = userManager;
            _producerChamados = producerChamados;
            _classificadorPrioridade = classificadorPrioridade;
        }

        public async Task<LerChamadoDto> PublicarChamado(CriarChamadoDto dto, string clientId, Guid empresaId)
        {
            Chamado chamado = new Chamado
            {
                Id = Guid.NewGuid(),
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                CriadoEmUtc = DateTimeOffset.UtcNow,
                StatusChamado = StatusChamado.Aberto,
                Clienteid = clientId,
                EmpresaId = empresaId
            };

            
            chamado.PrioridadeChamado = await _classificadorPrioridade.ClassificarPrioridade(dto.Titulo, dto.Descricao);
            _context.Add(chamado);
            await _context.SaveChangesAsync();

            await _producerChamados.PublicarChamadoAsync(new ChamadoPublicadoMensagem
            (
                chamado.Id,
                chamado.Titulo,
                chamado.Descricao,
                chamado.CriadoEmUtc
            ));

            return new LerChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                PrioridadeChamado = chamado.PrioridadeChamado
            };
        }

        public async Task<List<Chamado>> ListarChamados()
        {
            List<Chamado> chamado = await _context.Chamados.ToListAsync();
            return chamado;
        }

        public async Task<LerChamadoDto> ListarChamadoPorId(Guid id)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);

            if(chamado == null)
            {
                return null;
            }

            return new LerChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                PrioridadeChamado = chamado.PrioridadeChamado
            };
        }

        public async Task<List<Chamado>> ListarChamadoPorEmpresa(Guid EmpresaId)
        {
            return await _context.Chamados.Where(c => c.EmpresaId == EmpresaId).ToListAsync();
        }

        public async Task AtribuirComentario(CriarComentarioDto dto, Guid id,string usuarioId, bool ehGestor)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);

            if (chamado == null)
            {
                throw new Exception("Chamado nullo");
            }
            if (!ehGestor && chamado.TecnicoResponsavelId != usuarioId)
                throw new AcessoChamadoNegadoException();
            var novoComentario = new Comentario
            {
                Id = Guid.NewGuid(),
                AutorId = usuarioId,
                ConteudoComentario = dto.ConteudoComentario,
                CriadoEmUtc = DateTimeOffset.UtcNow
            };
            chamado.Comentarios.Add(novoComentario);
            await _context.SaveChangesAsync();

        }

        public async Task DeletarChamado(Guid id)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);
            if (chamado == null)
            {
                throw new Exception("Não foi possivel encontrar o chamado");
            }
            if(chamado.StatusChamado == StatusChamado.Aberto)
            {
                throw new Exceptions.ExcluirChamadoAbertoException();
            }
            _context.Remove(chamado);
            await _context.SaveChangesAsync();
        }

        public async Task<LerChamadoDto> AlterarStatus(AlterarStatusDto dto, Guid id)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);
            if (chamado == null)
            {
                throw new Exception("Não foi possivel encontrar o chamado");
            }
            if (!Enum.IsDefined(dto.StatusChamado))
            {
                throw new Exception("Status do chamado invalido");
            }
            if (chamado.StatusChamado is StatusChamado.Fechado
                or StatusChamado.Cancelado)
            {
                throw new InvalidOperationException(
                    "Não é possível alterar um chamado encerrado.");
            }

            chamado.StatusChamado = dto.StatusChamado;
          
            _context.Update(chamado);

            await _context.SaveChangesAsync();

            return new LerChamadoDto
            {
                Id = chamado.Id,
                Titulo = chamado.Titulo,
                Descricao = chamado.Descricao,
                PrioridadeChamado = chamado.PrioridadeChamado
            };
        }

        public async Task<AlterarPrioridadeDto> AlterarPrioridadeChamado(AlterarPrioridadeDto dto, Guid id)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);
            if (chamado == null)
            {
                throw new Exception("Não foi possivel encontrar o chamado");
            }
            if (!Enum.IsDefined(dto.PrioridadeChamado))
            {
                throw new Exception("Prioridade do chamado invalida");
            }
            chamado.PrioridadeChamado = dto.PrioridadeChamado;
            _context.Update(chamado);
            await _context.SaveChangesAsync();
            return new AlterarPrioridadeDto
            {
                PrioridadeChamado = chamado.PrioridadeChamado
            };
        }

        public async Task<LerChamadoDto> AtribuirTecnico(AtribuirTecnicoDto dto, Guid id)
        {
            Chamado? chamado = await _context.Chamados.FirstOrDefaultAsync(c => c.Id == id);
            if (chamado == null)
            {
                throw new Exception("Não foi possivel encontrar o chamado");
            }

            Usuario? tecnico = await _context.Users.FirstOrDefaultAsync(t => t.Id == dto.TecnicoResponsavelId);
          
            if(tecnico == null)
            {
                throw new Exception("Não foi possivel encontrar o tecnico pesquisado");
            }
            if(!await _userManager.IsInRoleAsync(tecnico, "Tecnico"))
            {
                throw new Exceptions.UsuarioNaoTecnicoException();
            }

            chamado.TecnicoResponsavelId = dto.TecnicoResponsavelId; 

            await _context.SaveChangesAsync();

            return new LerChamadoDto
            {
                Titulo = chamado.Titulo,
                TecnicoResponsavelId = chamado.TecnicoResponsavelId
            };


        }

    }
}
