using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Personal.Models; // Esto quita el subrayado rojo

namespace Personal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Verificamos que los datos coincidan con tu prueba
            if (request.Email == "admin@test.com" && request.Password == "123456")
            {
                return Ok(new { success = true, message = "Bienvenido" });
            }

            return Unauthorized(new { success = false, message = "Credenciales incorrectas" });
        }
    }
}