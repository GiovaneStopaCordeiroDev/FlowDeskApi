using FlowDesk_API_.Modelos;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FlowDesk_API_.Services
{
    public class TokenService 
    {
        private readonly IConfiguration _configuration;
        private UserManager<Usuario> _userManager;
        public TokenService(UserManager<Usuario> userManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _configuration = configuration;
        }

        public async Task<string> GenerateToken(Usuario usuario)
        {
            var roles = await _userManager.GetRolesAsync(usuario);
            List<Claim> claims = new List<Claim>
            {
                new Claim("username", usuario.Nome),
                new Claim(ClaimTypes.NameIdentifier, usuario.Id),

            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]));

            var signinCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken
                (
                expires: DateTime.Now.AddMinutes(10),
                claims: claims,
                signingCredentials: signinCredentials
                ); 
            if (usuario.StatusUsuario != StatusUsuario.Ativo)
            {
                return null;
            }

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}