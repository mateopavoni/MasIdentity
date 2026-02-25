using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MásIdentity.Controllers
{
    [Authorize(Roles = "Administrador")] // 🛡️ Solo los administradores pueden entrar aquí
    public class RolesController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RolesController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Index()
        {
            // Traemos todos los roles de la base de datos y los mandamos a la vista
            var roles = _roleManager.Roles.ToList();
            return View(roles);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(nombreRol))
            {
                ModelState.AddModelError(string.Empty, "El nombre del rol no puede estar vacío.");
                return View();
            }

            // Verificamos si alguien ya creó un rol con ese mismo nombre
            var rolExiste = await _roleManager.RoleExistsAsync(nombreRol);
            if (rolExiste)
            {
                ModelState.AddModelError(string.Empty, "Este rol ya existe en el sistema.");
                return View();
            }

            // Creamos el rol en la base de datos
            var resultado = await _roleManager.CreateAsync(new IdentityRole(nombreRol));

            if (resultado.Succeeded)
            {
                TempData["Exito"] = $"El rol '{nombreRol}' fue creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrar(string id)
        {
            var rol = await _roleManager.FindByIdAsync(id);
            if (rol == null)
            {
                TempData["Error"] = "No se encontró el rol.";
                return RedirectToAction(nameof(Index));
            }

            // 🛑 Seguro de vida: Evitamos que alguien borre el rol de Administrador por accidente
            if (rol.Name == "Administrador")
            {
                TempData["Error"] = "Operación denegada. No puedes eliminar el rol principal de Administrador.";
                return RedirectToAction(nameof(Index));
            }

            var resultado = await _roleManager.DeleteAsync(rol);
            if (resultado.Succeeded)
            {
                TempData["Exito"] = $"El rol '{rol.Name}' fue eliminado del sistema.";
            }
            else
            {
                TempData["Error"] = "Ocurrió un error al intentar eliminar el rol.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}