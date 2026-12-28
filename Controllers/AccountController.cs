using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using IsbulNet.Models;
using IsbulNet.Services;

namespace IsbulNet.Controllers;

public class AccountController(JsonDataStore store) : Controller
{
    [HttpGet] public IActionResult Register() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string fullName, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || password.Length < 8)
        { ViewBag.Error = "Tüm alanları doldurun. Şifre en az 8 karakter olmalı."; return View(); }
        var users = await store.GetAll<AppUser>();
        if (users.Any(x => x.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)))
        { ViewBag.Error = "Bu e-posta adresi zaten kayıtlı."; return View(); }
        users.Add(new AppUser { FullName = fullName.Trim(), Email = email.Trim().ToLowerInvariant(), PasswordHash = HashPassword(password), Role = "User" });
        await store.SaveAll(users);
        return await SignInUser(users[^1]);
    }

    [HttpGet] public IActionResult Login() => View();
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        var users = await store.GetAll<AppUser>();
        var user = users.FirstOrDefault(x => x.Email.Equals(email?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (user == null || !VerifyPassword(password ?? "", user.PasswordHash))
        { ViewBag.Error = "E-posta veya şifre hatalı."; return View(); }
        return await SignInUser(user);
    }

    private async Task<IActionResult> SignInUser(AppUser user)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, user.Id), new(ClaimTypes.Name, user.FullName), new(ClaimTypes.Email, user.Email), new(ClaimTypes.Role, user.Role) };
        var identity = new ClaimsIdentity(claims, "IsbulCookie");
        await HttpContext.SignInAsync("IsbulCookie", new ClaimsPrincipal(identity));
        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("IsbulCookie");
        return RedirectToAction("Index", "Home");
    }
    public IActionResult AccessDenied() => View();

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
    }
    private static bool VerifyPassword(string password, string stored)
    {
        try {
            var parts = stored.Split('.');
            var salt = Convert.FromBase64String(parts[0]);
            var expected = Convert.FromBase64String(parts[1]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 120000, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        } catch { return false; }
    }
}
