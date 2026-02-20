using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MásIdentity.Models;

namespace MásIdentity.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUsuarios> _userManager;
        private readonly SignInManager<AppUsuarios> _signInManager;

        public AccountController(UserManager<AppUsuarios> userManager, SignInManager<AppUsuarios> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]

        public async Task<IActionResult> Registro(RegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new AppUsuarios
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Nombre = model.Nombre,
                    Url = model.Url,
                    CodigoPais = model.CodigoPais,
                    PhoneNumber = model.PhoneNumber,
                    Pais = model.Pais,
                    Ciudad = model.Ciudad,
                    Direccion = model.Direccion,
                    FechaDeNacimiento = model.FechaDeNacimiento,
                    Estado = model.Estado
                };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }
            return View(model);
        }


    }
}