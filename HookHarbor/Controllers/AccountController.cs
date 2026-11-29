using HookHarbor.Repositories;
using HookHarbor.ViewModels;
using Microsoft.AspNetCore.Mvc;
using HookHarbor.Models;



using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace HookHarbor.Controllers
{
    public class AccountController : Controller
    {

        private readonly IUserRepository _userRepository;

        public AccountController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }



        [HttpGet]
        public IActionResult Signup()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }

            var existingUser = await _userRepository.GetByEmailAsync(model.Email);
            if (existingUser != null) {
                ModelState.AddModelError("Email", "This email is already registered");
                    return View(model);
            }

            var user = new User {
                Username = model.Username,
                Email = model.Email,
                Role = "Developer",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                IsActive = true


            };

            await _userRepository.CreateAsync(user);
            return RedirectToAction("Login");



        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }

            var user = await _userRepository.GetByEmailAsync(model.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password");
                return View(model);
            }

            if (!user.IsActive) {

                ModelState.AddModelError(string.Empty, "Account is disabled");
                return View(model);
            }


            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    };

            var identity = new ClaimsIdentity(claims, "Cookies");
            await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

            return RedirectToAction("Index", "Home");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("Cookies");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

    }
    }