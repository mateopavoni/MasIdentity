using MásIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MásIdentity.Controllers
{
    [Authorize(Roles = "Administrador")] 
    public class UsuariosController : Controller
    {
        private readonly UserManager<AppUsuarios> _userManager;
        public UsuariosController(UserManager<AppUsuarios> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> ListaUsuarios()
        {
            var usuarios = await _userManager.Users.ToListAsync();

            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario en la base de datos.";
                return RedirectToAction(nameof(ListaUsuarios));
            }

            var modelo = new EditarUsuarioViewModel
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                PhoneNumber = usuario.PhoneNumber,
                CodigoPais = usuario.CodigoPais,
                Pais = usuario.Pais,
                Ciudad = usuario.Ciudad,
                Direccion = usuario.Direccion,
                FechaDeNacimiento = usuario.FechaDeNacimiento
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string id, EditarUsuarioViewModel modelo)
        {
            if (id != modelo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var usuario = await _userManager.FindByIdAsync(id);
                if (usuario == null)
                {
                    TempData["Error"] = "No se encontró el usuario.";
                    return RedirectToAction(nameof(ListaUsuarios));
                }

                usuario.Nombre = modelo.Nombre;
                usuario.Email = modelo.Email;
                usuario.UserName = modelo.Email; 
                usuario.PhoneNumber = modelo.PhoneNumber;
                usuario.CodigoPais = modelo.CodigoPais;
                usuario.Pais = modelo.Pais;
                usuario.Ciudad = modelo.Ciudad;
                usuario.Direccion = modelo.Direccion;
                usuario.FechaDeNacimiento = modelo.FechaDeNacimiento;

                var resultado = await _userManager.UpdateAsync(usuario);

                if (resultado.Succeeded)
                {
                    TempData["Exito"] = $"Los datos de {usuario.Nombre} fueron actualizados correctamente.";
                    return RedirectToAction(nameof(ListaUsuarios));
                }

                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(modelo);
        }
    }
}