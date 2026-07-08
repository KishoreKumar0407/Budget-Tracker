using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using ExpenseTracker.Models;
using ExpenseTracker.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            
            // Log for debugging
            Console.WriteLine($"DEBUG LOGIN: Email='{model?.Email}', Password='{model?.Password}'");

            if (ModelState.IsValid)
            {
                var emailNormalized = model.Email?.Trim().ToLower();

                // 1. Check database first
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalized);
                
                bool isValid = false;
                string displayName = "User";

                if (user != null && user.Password == model.Password)
                {
                    isValid = true;
                    displayName = user.Name;
                }
                // 2. Hardcoded fallback fallback for admin if not found in DB
                else if (emailNormalized == "admin@spendly.com" && model.Password == "Admin123")
                {
                    isValid = true;
                    displayName = "Kishore Kumar";
                }

                if (isValid)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, displayName),
                        new Claim(ClaimTypes.Email, model.Email ?? string.Empty),
                        new Claim(ClaimTypes.Role, "Admin"),
                    };

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.RememberMe,
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    return LocalRedirect(returnUrl ?? "/Home/Index");
                }
                
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            else
            {
                // Print validation errors for debugging
                foreach (var state in ModelState)
                {
                    Console.WriteLine($"VALIDATION ERROR: Key={state.Key}, Errors={string.Join(", ", state.Value.Errors.Select(e => e.ErrorMessage))}");
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var emailNormalized = model.Email?.Trim().ToLower();
                var alreadyExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == emailNormalized);
                
                if (alreadyExists)
                {
                    ModelState.AddModelError("Email", "Email address is already registered.");
                    return View(model);
                }

                var newUser = new User
                {
                    Email = model.Email.Trim(),
                    Password = model.Password, // simple plaintext storage for prototype demo
                    Name = model.Name.Trim()
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                // Automatically sign in the user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, newUser.Name),
                    new Claim(ClaimTypes.Email, newUser.Email),
                    new Claim(ClaimTypes.Role, "User")
                };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity));

                return LocalRedirect(returnUrl ?? "/Home/Index");
            }
            
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
