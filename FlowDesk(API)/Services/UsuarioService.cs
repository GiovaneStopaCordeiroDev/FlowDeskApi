using FlowDesk_API_.Context;
using FlowDesk_API_.Modelos;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FlowDesk_API_.Services
{
    public class UsuarioService
    {

        private UserManager<Usuario> _userManager;
        private RoleManager<IdentityRole> _roleManager;

        private readonly FlowDeskContext _context;

        public UsuarioService(UserManager<Usuario> userManager, RoleManager<IdentityRole> roleManager, FlowDeskContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        public async Task<IdentityResult> AtribuirPerfil(string id, string perfil)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                throw new Exception("Resultado nulo");
            }

            string[] perfisPermitidos =
            {
                "Administrador",
                "Gestor",
                "Tecnico",
                "Cliente"
            };

            var perfilValido = perfisPermitidos.FirstOrDefault(p => p.Equals(perfil, StringComparison.OrdinalIgnoreCase));
            if (perfilValido == null || !await _roleManager.RoleExistsAsync(perfilValido))
            {
                return IdentityResult.Failed(new IdentityError { Description = "Perfil inválido" });
            }

            if (await _userManager.IsInRoleAsync(usuario, perfilValido))
            {
                return IdentityResult.Success;
            }
            return  await _userManager.AddToRoleAsync(usuario, perfilValido);
        }

        public async Task VincularEmpresa(
    string usuarioId,
    Guid empresaId)
        {
            var usuario = await _userManager.FindByIdAsync(usuarioId);

            if (usuario is null)
                throw new KeyNotFoundException("Usuário não encontrado.");

            if (!await _userManager.IsInRoleAsync(usuario, "Cliente"))
                throw new InvalidOperationException(
                    "Somente usuários clientes podem ser vinculados.");

            var empresa = await _context.Empresas.FindAsync(empresaId);

            if (empresa is null)
                throw new KeyNotFoundException("Empresa não encontrada.");

            if (empresa.Status != StatusEmpresaEnum.Ativo)
                throw new InvalidOperationException("Empresa inativa.");

            usuario.EmpresaId = empresa.Id;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (!resultado.Succeeded)
                throw new InvalidOperationException(
                    "Não foi possível vincular o cliente à empresa.");
        }

    }
}
