using FlowDesk_API_.Dtos;
using FlowDesk_API_.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlowDesk_API_.Controllers
{
    [ApiController]
    [Route("api/v1/empresa")]
    public class EmpresaController : ControllerBase
    {

        private EmpresaService _empresaService;
        public EmpresaController(EmpresaService empresaService)
        {
            _empresaService = empresaService;
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost("cadastraEmpresa")]
        public async Task<IActionResult> CadastraEmpresa(CriarEmpresaDto dto)
        {
            await _empresaService.CadastraEmpresa(dto);
            return Created();
        }
    }
}
