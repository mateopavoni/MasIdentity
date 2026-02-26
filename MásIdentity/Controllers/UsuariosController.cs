using MásIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MásIdentity.Controllers
{
    [Authorize(Roles = "Administrador")] // 🛡️ El candado maestro
    public class UsuariosController : Controller
    {
        private readonly UserManager<AppUsuarios> _userManager;

        // 92. Configurar el Controlador de Administración de Usuarios
        public UsuariosController(UserManager<AppUsuarios> userManager)
        {
            _userManager = userManager;
        }

        // 93. Listar Usuarios (Acción GET)
        [HttpGet]
        public async Task<IActionResult> ListaUsuarios()
        {
            // Traemos a todos los usuarios registrados en la base de datos
            var usuarios = await _userManager.Users.ToListAsync();

            return View(usuarios);
        }
    }
}