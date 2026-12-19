using System.Security.Claims;
using CMS_PersonalPortofolio.DTO.Account;
using CMS_PersonalPortofolio.WEB.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using CMS_PersonalPortofolio.Service.Interfaces;

namespace CMS_PersonalPortofolio.WEB.Controllers
{
    public class AccountController : Controller
    {
        // Controller HANYA bergantung pada Service Layer!
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid) return View(model);

            // Petakan ViewModel ke LoginDTO
            var loginDto = new LoginDTO
            {
                Email = model.email,
                Password = model.password
            };

            // Panggil AuthService
            var result = await _authService.LoginAsync(loginDto);
            if (!result.Success || result.User == null)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            // Buat Cookie Auth menggunakan data UserDTO
            var claims = new List<Claim>
{
                new Claim(
                    ClaimTypes.NameIdentifier,
                    result.User.UserID.ToString()
                ),

                new Claim(
                    ClaimTypes.Name,
                    result.User.Email
                ),

                new Claim(
                    "FullName",
                    result.User.Name
                ),

                new Claim(
                    ClaimTypes.Role,
                    string.Equals(result.User.Role, "admin", StringComparison.OrdinalIgnoreCase) ? "Admin" : "Editor"
                )
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties
                {
                    //Selalu ingat pengguna
                    IsPersistent = true,
                    //Cookie akan kedaluwarsa otomatis dalam 7 hari sejak login
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                }
            );

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Petakan ViewModel ke RegisterDTO
            var registerDto = new RegisterDTO
            {
                Name = model.name,
                Email = model.email,
                Password = model.password
            };

            // Panggil AuthService
            var result = await _authService.RegisterAsync(registerDto);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }

            TempData["SuccessMessage"] = result.Message;
            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}

