using LoginWebApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoginWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly appDbContext _context;

        public AuthController(appDbContext context)
        {
            _context = context;
        }


        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            var user = _context.Usuarios.FirstOrDefault(
                u => u.Usuario1 == request.Email);

            if (user == null)
            {
                return Unauthorized(new { message = "Usiario no encontrado"});
            }

            if(!user.Estado)
            {
                return Unauthorized(new { message = "usuario incactivo" });
            }

            if(user.Contraseña != request.Password)
            {
                return Unauthorized(new { message = "Contraseña Incorrecta" });
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenkey = Encoding.UTF8.GetBytes("MI_CLAVE_ULTRA_SECRETA_PARA_JWT_2026_SEGURA");


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new System.Security.Claims.ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Usuario1)
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(tokenkey),
                    SecurityAlgorithms.HmacSha256Signature
                    )
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return Ok(new
            {

                message = "Login Exitoso",
                token = tokenHandler.WriteToken(token),
                Usuario = user.Usuario1


            });
        }

        [HttpPost("Register")]
        public IActionResult Register([FromBody] Models.RegisterRequest request)
        {

            var existe = _context.Usuarios.Any(u => u.Usuario1 == request.Email);

            if (existe) {
                return BadRequest(new { message = "Usuario ya existe" });
            }

            var NuevoUsuario = new Usuario
            {
                Usuario1 = request.Email,
                Contraseña = request.Password,
                Estado = true,
                Rolid = request.Rolid,
                Fechamod = DateTime.Now
            };

            _context.Usuarios.Add(NuevoUsuario);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Usuario Creado Corectamente"
            }
                );
        }
                
    }
}
