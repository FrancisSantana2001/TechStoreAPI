using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TechStoreAPI.Models;
using TechStoreAPI.Services;

namespace TechStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly Services.UserService _userService;
        public UserController(UserService service)
        { 
            _userService = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user)
        {
            var result = await _userService.CreateUser(user);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var results = await _userService.GetUsers();
            return Ok(results);
        }

        [HttpGet("{id}")]
        public async Task<User?> GetUserById(int id) => await _userService.GetUserId(id);

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        { 
            var user = await _userService.Login(request.Email, request.Password);

            if(user == null)
            {
                return Unauthorized("Email inválido");
            }

            return Ok(new
            {
                mensaje = "Inicio de sesión exitoso",
                usuario = new
                {
                    id = user.Id,
                    nombre = user.Nombre,
                    email = user.Email,
                    role = user.Role
                }
            });
        }
    }
}
