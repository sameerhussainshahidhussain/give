
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngo_project_for_e_project.Data;
using ngo_project_for_e_project.Helpers;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Controllers
{
    public class AccountController : Controller
    {
        private readonly sqldb _context;

        public AccountController(sqldb context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin"))
                    return RedirectToAction("Dashboard", "Admin");
                return RedirectToAction("Dashboard", "User");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var identifier = (model.Email ?? string.Empty).Trim().Replace('#', '@');
            var lowerIdentifier = identifier.ToLower();

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.Email.ToLower() == lowerIdentifier ||
                u.FullName.ToLower() == lowerIdentifier ||
                (lowerIdentifier == "sameer" && (u.Email.ToLower() == "sameer@gmail.com" || u.Email.ToLower() == "sameer@giveaid.org" || u.FullName.ToLower().Contains("sameer"))) ||
                (lowerIdentifier == "admin" && (u.Role == "Admin" || u.Email.ToLower() == "sameer@gmail.com" || u.Email.ToLower() == "admin@giveaid.org")) ||
                (lowerIdentifier == "hammad" && (u.Email.ToLower() == "hammad@gmail.com" || u.Email.ToLower() == "hammad@giveaid.org")) ||
                (lowerIdentifier == "muhammar" && (u.Email.ToLower() == "muhammar@gmail.com" || u.Email.ToLower() == "muhammar@giveaid.org")) ||
                (lowerIdentifier == "bilal" && (u.Email.ToLower() == "bilal@gmail.com" || u.Email.ToLower() == "bilal@giveaid.org")) ||
                (lowerIdentifier == "zonain" && (u.Email.ToLower() == "zonain@gmail.com" || u.Email.ToLower() == "zonain@giveaid.org")) ||
                (lowerIdentifier == "donor" && (u.Role == "User" || u.Email.ToLower().StartsWith("donor") || u.Email.ToLower() == "hammad@gmail.com")));

            if (user == null || !SecurityHelper.VerifyPassword(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid login credentials. Please check your username/email and password.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "Your account has been deactivated. Please contact administrator.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(14) : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            TempData["SuccessMessage"] = $"Welcome back, {user.FullName}!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            if (user.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Dashboard", "User");
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Dashboard", "User");
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var cleanEmail = model.Email.Trim().Replace('#', '@').ToLower();
            var existingUser = await _context.Users.AnyAsync(u => u.Email.ToLower() == cleanEmail);
            if (existingUser)
            {
                ModelState.AddModelError("Email", "An account with this email address already exists.");
                return View(model);
            }

            var newUser = new User
            {
                FullName = model.FullName.Trim(),
                Email = cleanEmail,
                PasswordHash = SecurityHelper.HashPassword(model.Password),
                Phone = model.Phone?.Trim() ?? string.Empty,
                Gender = model.Gender ?? "Not Specified",
                DateOfBirth = model.DateOfBirth,
                Address = model.Address?.Trim() ?? string.Empty,
                City = model.City?.Trim() ?? string.Empty,
                Country = model.Country?.Trim() ?? "United States",
                Occupation = model.Occupation?.Trim() ?? string.Empty,
                Company = model.Company?.Trim() ?? string.Empty,
                Designation = model.Designation?.Trim() ?? string.Empty,
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, newUser.Id.ToString()),
                new Claim(ClaimTypes.Name, newUser.FullName),
                new Claim(ClaimTypes.Email, newUser.Email),
                new Claim(ClaimTypes.Role, newUser.Role)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties { IsPersistent = true });

            TempData["SuccessMessage"] = "Your account has been registered successfully! Welcome to Give-AID.";

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Dashboard", "User");
        }

        [HttpGet, HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["SuccessMessage"] = "You have been logged out successfully.";
            return RedirectToAction("Index", "Web");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
