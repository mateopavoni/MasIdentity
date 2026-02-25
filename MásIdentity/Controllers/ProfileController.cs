using MásIdentity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MásIdentity.Controllers
{
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUsuarios> _userManager;

        public ProfileController(UserManager<AppUsuarios> userManager)
        { 
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var usuario = await _userManager.GetUserAsync(User);

            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var modelo = new EditarPerfilViewModel
            {
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                PhoneNumber = usuario.PhoneNumber,
                CodigoPais = usuario.CodigoPais,
                Pais = usuario.Pais,
                Ciudad = usuario.Ciudad,
                Direccion = usuario.Direccion,
                Url = usuario.Url,
                FechaDeNacimiento = usuario.FechaDeNacimiento
            };

            return View(modelo);
        }
    }
}
