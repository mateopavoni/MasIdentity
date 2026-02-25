using MásIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MásIdentity.Controllers
{
    [Authorize]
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(EditarPerfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            usuario.Nombre = model.Nombre;
            usuario.Url = model.Url;
            usuario.CodigoPais = model.CodigoPais;
            usuario.PhoneNumber = model.PhoneNumber;
            usuario.Pais = model.Pais;
            usuario.Ciudad = model.Ciudad;
            usuario.Direccion = model.Direccion;
            usuario.FechaDeNacimiento = model.FechaDeNacimiento;

            var resultado = await _userManager.UpdateAsync(usuario);

            if (resultado.Succeeded)
            {
                TempData["Exito"] = "¡Tu perfil ha sido actualizado correctamente!";

                return RedirectToAction("Editar");
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            model.Email = usuario.Email;

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CambiarContrasena()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarContrasena(CambiarContrasenaViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var result = await _userManager.ChangePasswordAsync(usuario, model.Password, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["Exito"] = "¡Tu contraseña ha sido actualizada con éxito! Ya puedes usarla en tu próximo inicio de sesión.";

                ModelState.Clear();
                return View();
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}