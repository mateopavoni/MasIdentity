using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MásIdentity.Controllers
{
    [Authorize]
    public class ClaimsDemoController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Authorize(Policy = "PuedeCrear")]
        public IActionResult Crear()
        {
            return Content("¡Éxito! Tienes el permiso (Claim) necesario para CREAR.");
        }

        [HttpGet]
        [Authorize(Policy = "PuedeEditar")]
        public IActionResult Editar()
        {
            return Content("¡Éxito! Tienes el permiso (Claim) necesario para EDITAR.");
        }

        [HttpGet]
        [Authorize(Policy = "PuedeEliminar")]
        public IActionResult Eliminar()
        {
            return Content("¡Éxito! Tienes el permiso (Claim) necesario para ELIMINAR.");
        }

        [HttpGet]
        [Authorize(Policy = "PlanPremium")]
        public IActionResult Premium()
        {
            return Content("¡Bienvenido VIP! Tienes el plan Premium activo.");
        }


    }
}