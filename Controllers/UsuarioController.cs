using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Todo.Context;
using Todo.Models;

namespace Todo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly TodoDbContext _context;
        private readonly IConfiguration _config;

        public record LoginData(string email, string senha);
        public record CadastroData(string nome, string email, string senha);

        public UsuarioController(TodoDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginData data)
        {
            var qry = from usuario in _context.Usuarios
                      where usuario.Email == data.email && usuario.Senha == data.senha
                      select usuario;

            var usuarioEncontrado = await qry.FirstOrDefaultAsync();
            if (usuarioEncontrado == null)
            {
                return Unauthorized("Email/Senha Incorreto.");
            }

            var key = _config["Jwt:Key"];
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuarioEncontrado.Id.ToString()),
                new Claim(ClaimTypes.Email, usuarioEncontrado.Email),
                new Claim(ClaimTypes.Name, usuarioEncontrado.Nome)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(6),
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenGerado = tokenHandler.WriteToken(token);

            return Ok(new
            {
                Token = tokenGerado,
                User = new
                {
                    usuarioEncontrado.Id,
                    usuarioEncontrado.Nome,
                    usuarioEncontrado.Email
                }
            });
        }

        [HttpPost("cadastro")]
        public async Task<IActionResult> CadastrarUsuario([FromBody] CadastroData data)
        {
            var novoUsuario = new Usuario(data.nome, data.email, data.senha);
            _context.Usuarios.Add(novoUsuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(CadastrarUsuario), new { id = novoUsuario.Id }, novoUsuario);
        }
    }
}
