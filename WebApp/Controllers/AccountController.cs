using DtaAccess.BsnLogic.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using WebApp.ViewModels;


namespace WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public AccountController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            var vm = new LoginVm { ReturnUrl = returnUrl };
            return View(vm);
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginVm vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var usuario = await _usuarioService
                .ValidarUsuarioAsync(vm.UserName);

            if (usuario == null)
            {
                ModelState.AddModelError(
                    string.Empty, "Usuario o contraseña inválidos.");
                return View(vm);
            }

            // VALIDACIÓN DE PASSWORD HASH
            var hasher = new PasswordHasher<object>();

            var result = hasher.VerifyHashedPassword(
                null,
                usuario.Contrasena,   // hash guardado en BD
                vm.Password             // password ingresado
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(
                    string.Empty, "Usuario o contraseña inválidos.");
                return View(vm);
            }

            // Claims ROL 
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.UserName),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme, principal);

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            return RedirectToAction("Index", "Formulas");
        }



        // GET: /Account/Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        // AccountController.cs
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
