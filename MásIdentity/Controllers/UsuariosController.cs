using MásIdentity.Datos;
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
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsuariosController(UserManager<AppUsuarios> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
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

        [HttpGet]
        public async Task<IActionResult> AdministrarRoles(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario.";
                return RedirectToAction(nameof(ListaUsuarios));
            }

            var modelo = new UsuarioRolesViewModel
            {
                UsuarioId = usuario.Id,
                Email = usuario.Email
            };

            foreach (var rol in _roleManager.Roles.ToList())
            {
                var rolSeleccionado = new RolSeleccionado
                {
                    RoleId = rol.Id,
                    RoleName = rol.Name!,
                    Seleccionado = await _userManager.IsInRoleAsync(usuario, rol.Name!)
                };

                modelo.Roles.Add(rolSeleccionado);
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdministrarRoles(UsuarioRolesViewModel modelo)
        {
            var usuario = await _userManager.FindByIdAsync(modelo.UsuarioId);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario.";
                return RedirectToAction(nameof(ListaUsuarios));
            }

            var rolesActuales = await _userManager.GetRolesAsync(usuario);

            var resultado = await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
            if (!resultado.Succeeded)
            {
                ModelState.AddModelError("", "Error al intentar remover los roles actuales del usuario.");
                return View(modelo);
            }

            var rolesSeleccionados = modelo.Roles.Where(x => x.Seleccionado).Select(y => y.RoleName);

            resultado = await _userManager.AddToRolesAsync(usuario, rolesSeleccionados);
            if (!resultado.Succeeded)
            {
                ModelState.AddModelError("", "Error al intentar asignar los nuevos roles al usuario.");
                return View(modelo);
            }

            TempData["Exito"] = $"Los roles del usuario {usuario.Email} se actualizaron correctamente.";
            return RedirectToAction(nameof(ListaUsuarios));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BloquearDesbloquear(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario.";
                return RedirectToAction(nameof(ListaUsuarios));
            }

            if (usuario.LockoutEnd != null && usuario.LockoutEnd > DateTimeOffset.Now)
            {
                usuario.LockoutEnd = DateTimeOffset.Now;
                usuario.Estado = true;

                TempData["Exito"] = $"El usuario {usuario.Email} ha sido desbloqueado y ya puede acceder.";
            }
            else
            {
                usuario.LockoutEnd = DateTimeOffset.Now.AddYears(100);
                usuario.Estado = false;

                TempData["Exito"] = $"El usuario {usuario.Email} ha sido bloqueado exitosamente.";
            }

            await _userManager.UpdateAsync(usuario);
            return RedirectToAction(nameof(ListaUsuarios));
        }

        [HttpGet]
        public async Task<IActionResult> AdministrarClaims(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);

            if (usuario == null) return NotFound("Usuario no encontrado");

            var claimsUsuario = await _userManager.GetClaimsAsync(usuario);

            var model = new AdministrarClaimsUsuarioViewModel
            {
                Usuarioid = usuario.Id,
                Email = usuario.Email
            };

            foreach (var claim in ClaimSistema.Lista)
            {
                var claimViewModel = new ClaimViewModel
                {
                    Tipo = claim,
                    Seleccionado = claimsUsuario.Any(c => c.Type == claim)
                };

                model.ClaimsDisponibles.Add(claimViewModel);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdministrarClaims(AdministrarClaimsUsuarioViewModel modelo)
        {
            var usuario = await _userManager.FindByIdAsync(modelo.Usuarioid);
            if (usuario == null)
            {
                TempData["Error"] = "No se encontró el usuario.";
                return RedirectToAction(nameof(ListaUsuarios));
            }

            var claimsActuales = await _userManager.GetClaimsAsync(usuario);

            var resultadoRemover = await _userManager.RemoveClaimsAsync(usuario, claimsActuales);
            if (!resultadoRemover.Succeeded)
            {
                ModelState.AddModelError("", "Error al intentar remover los claims actuales del usuario.");
                return View(modelo);
            }

            var claimsSeleccionados = modelo.ClaimsDisponibles
                .Where(c => c.Seleccionado)
                .Select(c => new System.Security.Claims.Claim(c.Tipo, c.Tipo))
                .ToList();

            var resultadoAsignar = await _userManager.AddClaimsAsync(usuario, claimsSeleccionados);
            if (!resultadoAsignar.Succeeded)
            {
                ModelState.AddModelError("", "Error al intentar asignar los nuevos claims al usuario.");
                return View(modelo);
            }

            TempData["Exito"] = $"Los permisos (Claims) de {usuario.Email} se actualizaron correctamente.";
            return RedirectToAction(nameof(ListaUsuarios));
        }
    }
}