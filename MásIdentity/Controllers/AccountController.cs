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
    }
}