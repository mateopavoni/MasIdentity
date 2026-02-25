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

            var rolExiste = await _roleManager.RoleExistsAsync(nombreRol);
            if (rolExiste)
            {
                ModelState.AddModelError(string.Empty, "Este rol ya existe en el sistema.");
                return View();
            }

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

        // ==========================================
        // NUEVO: SECCIÓN DE EDICIÓN
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Editar(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var rol = await _roleManager.FindByIdAsync(id);
            if (rol == null)
            {
                TempData["Error"] = "El rol que intentas editar no existe.";
                return RedirectToAction(nameof(Index));
            }

            // 🛑 Seguro de vida: No dejamos editar el nombre del rol Administrador
            if (rol.Name == "Administrador")
            {
                TempData["Error"] = "Operación denegada. No puedes modificar el rol principal de Administrador.";
                return RedirectToAction(nameof(Index));
            }

            return View(rol); // Le mandamos el objeto IdentityRole a la vista
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(string id, string newName)
        {
            var rol = await _roleManager.FindByIdAsync(id);
            if (rol == null)
            {
                TempData["Error"] = "El rol no se encontró en la base de datos.";
                return RedirectToAction(nameof(Index));
            }

            // Seguro de vida en el POST (por si intentan hackear la petición)
            if (rol.Name == "Administrador")
            {
                TempData["Error"] = "Operación denegada. No puedes modificar el rol Administrador.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(newName))
            {
                ModelState.AddModelError(string.Empty, "El nombre del rol no puede estar vacío.");
                return View(rol);
            }

            // Chequeamos si el nuevo nombre ya lo está usando OTRO rol distinto a este
            var rolExistente = await _roleManager.FindByNameAsync(newName);
            if (rolExistente != null && rolExistente.Id != id)
            {
                ModelState.AddModelError(string.Empty, "Ya existe otro rol con este nombre en el sistema.");
                return View(rol);
            }

            rol.Name = newName;
            var resultado = await _roleManager.UpdateAsync(rol);

            if (resultado.Succeeded)
            {
                TempData["Exito"] = $"El rol se actualizó correctamente a '{newName}'.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(rol);
        }

        // ==========================================
        // SECCIÓN DE BORRADO
        // ==========================================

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