using MásIdentity.Models;
using MásIdentity.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using QRCoder;
using System.Security.Claims;
using System.Text;

namespace MásIdentity.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly UserManager<AppUsuarios> _userManager;
        private readonly SignInManager<AppUsuarios> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(UserManager<AppUsuarios> userManager, SignInManager<AppUsuarios> signInManager, IEmailSender emailSender, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _roleManager = roleManager;
        }

        [HttpGet]
        [AllowAnonymous] 
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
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
                    var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                    var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                    await _userManager.AddToRoleAsync(user, "Usuario");

                    var url = Url.Action(
                        "ConfirmEmail",
                        "Account",
                        new { userId = user.Id, code = tokenCodificado },
                        protocol: Request.Scheme
                    );

                    var asunto = "Confirmación de Cuenta - Sistema MásIdentity";
                    var htmlMensaje = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e9ecef; border-radius: 8px;'>
                            <h2 style='color: #17a2b8; text-align: center;'>¡Bienvenido a MásIdentity!</h2>
                            <p style='color: #495057; font-size: 16px;'>Hola <strong>{user.Nombre}</strong>,</p>
                            <p style='color: #495057; font-size: 16px;'>Gracias por registrarte. Para completar tu registro y activar tu cuenta, por favor confirma tu dirección de correo electrónico haciendo clic en el siguiente botón:</p>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='{url}' style='background-color: #17a2b8; color: white; padding: 12px 25px; text-decoration: none; border-radius: 6px; font-weight: bold; font-size: 16px;'>Confirmar mi correo</a>
                            </div>
                            <p style='color: #6c757d; font-size: 14px;'>Si no creaste esta cuenta, puedes ignorar este correo de forma segura.</p>
                        </div>";

                    await _emailSender.SendEmailAsync(model.Email, asunto, htmlMensaje);

                    TempData["UrlConfirmacion"] = url;

                    return RedirectToAction("RegistroConfirmacion");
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

        [HttpGet]
        [AllowAnonymous] 
        public IActionResult RegistroConfirmacion()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmarEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Error", "Home");
            }

            var usuario = await _userManager.FindByIdAsync(userId);

            if (usuario == null)
            {
                return NotFound("No se encontró el usuario");
            }

            var tokenDecodificado = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));

            var resultado = await _userManager.ConfirmEmailAsync(usuario, tokenDecodificado);

            if (resultado.Succeeded) return View("ConfirmarEmail");

            return View("ErrorConfirmarEmail");
        }


        [HttpGet]
        [AllowAnonymous] 
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null && !await _userManager.IsEmailConfirmedAsync(user))
                {
                    ModelState.AddModelError(string.Empty, "Debes confirmar tu correo electrónico antes de poder iniciar sesión. Revisa tu bandeja de entrada.");
                    return View(model);
                }

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Home");
                    }
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToAction("VerificarCodigo2FA", new { returnUrl = returnUrl, recordarMe = model.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    return View("Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Intento de inicio de sesión no válido. Verifica tu correo y contraseña.");
                    return View(model);
                }
            }
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous] 
        public IActionResult OlvidoContrasena()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvidoContrasena(OlvidoContrasenaViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var tokenCodificado = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                    var url = Url.Action(
                        "ResetPassword",
                        "Account",
                        new { email = model.Email, token = tokenCodificado },
                        protocol: Request.Scheme
                    );

                    var asunto = "Restablecer Contraseña - Sistema MásIdentity";
                    var htmlMensaje = $@"
                        <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #e9ecef; border-radius: 8px;'>
                            <h2 style='color: #17a2b8; text-align: center;'>Recuperación de Contraseña</h2>
                            <p style='color: #495057; font-size: 16px;'>Hola <strong>{user.Nombre}</strong>,</p>
                            <p style='color: #495057; font-size: 16px;'>Hemos recibido una solicitud para restablecer la contraseña de tu cuenta. Haz clic en el siguiente botón para crear una nueva:</p>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='{url}' style='background-color: #17a2b8; color: white; padding: 12px 25px; text-decoration: none; border-radius: 6px; font-weight: bold; font-size: 16px;'>Restablecer mi contraseña</a>
                            </div>
                            <p style='color: #6c757d; font-size: 14px;'>Si no solicitaste este cambio, puedes ignorar este correo de forma segura.</p>
                        </div>";

                    await _emailSender.SendEmailAsync(model.Email, asunto, htmlMensaje);

                    TempData["UrlRecuperacion"] = url;
                }

                return RedirectToAction("OlvidoContrasenaConfirmacion");
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult OlvidoContrasenaConfirmacion()
        {
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string email, string token)
        {
            if (email == null || token == null)
            {
                return RedirectToAction("Login");
            }

            var model = new ResetPasswordViewModel { Email = email, Token = token };
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                return RedirectToAction("ResetPasswordConfirmacion");
            }

            var tokenDecodificadoBytes = WebEncoders.Base64UrlDecode(model.Token);
            var tokenDecodificado = Encoding.UTF8.GetString(tokenDecodificadoBytes);

            var result = await _userManager.ResetPasswordAsync(user, tokenDecodificado, model.Password);

            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmacion");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmacion()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult LoginExterno(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action("CallbackLoginExterno", "Account", new { ReturnUrl = returnUrl });

            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);

            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> CallbackLoginExterno(string returnUrl = null, string remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error del proveedor externo: {remoteError}");
                return View("Login");
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var result = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                return View("Lockout");
            }
            else
            {
                ViewData["ReturnUrl"] = returnUrl;
                ViewData["ProveedorMostrar"] = info.ProviderDisplayName;

                var email = info.Principal.FindFirstValue(ClaimTypes.Email);

                return View("ConfirmacionLoginExterno", new ConfirmarAccesoExternoViewModel { Email = email, ReturnUrl = returnUrl });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmacionLoginExterno(ConfirmarAccesoExternoViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var info = await _signInManager.GetExternalLoginInfoAsync();

            if (info == null)
            {
                TempData["Error"] = "No se pudo obtener la información del acceso externo";
                return RedirectToAction("Login");
            }

            var nombreFacebook = info.Principal.FindFirstValue(ClaimTypes.Name);

            var usuario = new AppUsuarios
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,

                Nombre = !string.IsNullOrEmpty(nombreFacebook) ? nombreFacebook : model.Email.Split('@')[0],

                Url = "Sin especificar",
                CodigoPais = 0,
                PhoneNumber = "0000000000",
                Pais = "Sin especificar",
                Ciudad = "Sin especificar",
                Direccion = "Sin especificar",
                FechaDeNacimiento = DateTime.UtcNow.Date,
                Estado = true
            };

            var crear = await _userManager.CreateAsync(usuario);

            if (!crear.Succeeded)
            {
                foreach (var error in crear.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            var resultado = await _userManager.AddLoginAsync(usuario, info);

            if (!resultado.Succeeded)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }

                return View(model);
            }

            await _signInManager.SignInAsync(usuario, isPersistent: false);

            return LocalRedirect(model.ReturnUrl ?? "/");
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> VerificarCodigo2FA(bool recordarMe, string returnUrl = null)
        {
            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();

            if (user == null)
            {
                return RedirectToAction("Login");
            }

            var model = new Login2FAViewModel
            {
                RecordarMe = recordarMe,
                ReturnUrl = returnUrl
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerificarCodigo2FA(Login2FAViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var codigoLimpio = model.Codigo.Replace(" ", string.Empty).Replace("-", string.Empty);

            var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(
                codigoLimpio,
                model.RecordarMe,
                model.RecordarDispositivo);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return Redirect(model.ReturnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
            {
                return View("Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "El código de autenticación es inválido o ha expirado.");
                return View(model);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string? returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> ActivarAutenticacion()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null) return RedirectToAction("Login");

            var clave = await _userManager.GetAuthenticatorKeyAsync(user);

            if (string.IsNullOrEmpty(clave))
            {
                await _userManager.ResetAuthenticatorKeyAsync(user);
                clave = await _userManager.GetAuthenticatorKeyAsync(user);
            }

            var email = await _userManager.GetEmailAsync(user);

            string qrCodeUri = GenerarUriOTP(email, clave);

            string qrImagenBase64 = GenerarImagenQR(qrCodeUri);

            var model = new AutentificacionDosFactoresViewModel
            {
                ClaveSecreta = FormatearClave(clave),
                CodigoQR = qrImagenBase64
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivarAutenticacion(AutentificacionDosFactoresViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            if (!ModelState.IsValid)
            {
                await CargarDatosAutenticacionAsync(user, model);
                return View(model);
            }

            var codigoLimpio = model.CodigoVerificacion.Replace(" ", string.Empty).Replace("-", string.Empty);

            var esValido = await _userManager.VerifyTwoFactorTokenAsync(
                user,
                _userManager.Options.Tokens.AuthenticatorTokenProvider,
                codigoLimpio);

            if (!esValido)
            {
                ModelState.AddModelError("CodigoVerificacion", "El código de verificación es inválido. Inténtalo de nuevo.");

                await CargarDatosAutenticacionAsync(user, model);

                return View(model);
            }

            await _userManager.SetTwoFactorEnabledAsync(user, true);

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, 10);

            TempData["RecoveryCodes"] = recoveryCodes.ToArray();
            TempData["Exito"] = "La Autenticación de Dos Factores ha sido activada correctamente en tu cuenta.";

            return RedirectToAction("AutenticacionConfirmada");
        }

        private async Task CargarDatosAutenticacionAsync(AppUsuarios user, AutentificacionDosFactoresViewModel model)
        {
            var clave = await _userManager.GetAuthenticatorKeyAsync(user);
            var email = await _userManager.GetEmailAsync(user);

            string qrCodeUri = GenerarUriOTP(email, clave);
            string qrImagenBase64 = GenerarImagenQR(qrCodeUri);

            model.ClaveSecreta = FormatearClave(clave);
            model.CodigoQR = qrImagenBase64;
        }

        [HttpGet]
        public IActionResult AutenticacionConfirmada()
        {
            var recoveryCodes = TempData["RecoveryCodes"] as string[];

            if (recoveryCodes == null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(recoveryCodes);
        }

        [HttpGet]
        public async Task<IActionResult> Administrar2FA()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            var vm = new Administrar2FAViewModel
            {
                Tiene2FAHabilitado = await _userManager.GetTwoFactorEnabledAsync(usuario),
                TieneClaveAuthenticator = await _userManager.GetAuthenticatorKeyAsync(usuario) != null,
                RecordarNavegador = await _signInManager.IsTwoFactorClientRememberedAsync(usuario),

                CodigosRecuperacion = Array.Empty<string>()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar2FA()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            var resultado = await _userManager.SetTwoFactorEnabledAsync(usuario, false);

            if (!resultado.Succeeded)
            {
                throw new InvalidOperationException($"Ocurrió un error inesperado al desactivar 2FA.");
            }

            await _signInManager.RefreshSignInAsync(usuario);

            await _userManager.ResetAuthenticatorKeyAsync(usuario);

            TempData["Exito"] = "La Autenticación de Dos Factores ha sido desactivada correctamente. Tu cuenta ya no cuenta con esta capa extra de seguridad.";

            return RedirectToAction("Administrar2FA");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerarNuevosCodigosRecuperacion()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            var tiene2FA = await _userManager.GetTwoFactorEnabledAsync(usuario);
            if (!tiene2FA)
            {
                return RedirectToAction("Administrar2FA");
            }

            var recoveryCodes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(usuario, 10);
            TempData["RecoveryCodes"] = recoveryCodes.ToArray();

            TempData["Exito"] = "Has generado nuevos códigos de recuperación. ¡Atención: los códigos que tenías guardados anteriormente ya no sirven!";

            return RedirectToAction("CodigosRegenerados");
        }

        [HttpGet]
        public IActionResult CodigosRegenerados()
        {
            var recoveryCodes = TempData["RecoveryCodes"] as string[];

            if (recoveryCodes == null)
            {
                return RedirectToAction("Administrar2FA");
            }

            return View(recoveryCodes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OlvidarNavegador2FA()
        {
            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return NotFound("Usuario no encontrado.");

            await _signInManager.ForgetTwoFactorClientAsync();

            TempData["Exito"] = "El navegador actual ha sido olvidado. Se te volverá a pedir tu código de seguridad la próxima vez que inicies sesión desde aquí.";

            return RedirectToAction("Administrar2FA");
        }

        [HttpGet]
        [Authorize(Roles = "Administrador")] 
        public IActionResult RegistroAdmin()
        {
            var roles = _roleManager.Roles.Select(r => r.Name).ToList();

            var modelo = new AdminRegistroViewModel
            {
                RolesDisponibles = roles,
                Estado = true
            };

            return View(modelo);
        }

        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegistroAdmin(AdminRegistroViewModel model)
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
                    Estado = model.Estado,

                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.RolSeleccionado);

                    TempData["Exito"] = $"El usuario {user.Nombre} fue creado exitosamente con el rol de {model.RolSeleccionado}.";

                    return RedirectToAction("RegistroAdmin");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            model.RolesDisponibles = _roleManager.Roles.Select(r => r.Name).ToList();

            return View(model);
        }

        private string FormatearClave(string clave)
        {
            if (string.IsNullOrWhiteSpace(clave)) return string.Empty;

            return string.Join(" ", Enumerable.Range(0, clave.Length / 4)
                                .Select(i => clave.Substring(i * 4, 4)));
        }

        private string GenerarUriOTP(string email, string claveSecreta)
        {
            string emisorUrlEncoded = System.Text.Encodings.Web.UrlEncoder.Default.Encode("MásIdentity");
            string emailUrlEncoded = System.Text.Encodings.Web.UrlEncoder.Default.Encode(email);

            return $"otpauth://totp/{emisorUrlEncoded}:{emailUrlEncoded}?secret={claveSecreta}&issuer={emisorUrlEncoded}&digits=6";
        }

        private string GenerarImagenQR(string textoUri)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            using (QRCodeData qrCodeData = qrGenerator.CreateQrCode(textoUri, QRCodeGenerator.ECCLevel.Q))
            using (PngByteQRCode qrCode = new PngByteQRCode(qrCodeData))
            {
                byte[] qrCodeImage = qrCode.GetGraphic(20);
                return $"data:image/png;base64,{Convert.ToBase64String(qrCodeImage)}";
            }
        }
    }
}