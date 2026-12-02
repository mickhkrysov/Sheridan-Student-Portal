// Iaroslava Krysova
// Authenticates users and registers accounts using SQLite.

using Forum.Data;
using Forum.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Forum.Controllers;

public class AccountController : Controller
{
    /// <summary>Database context.</summary>
    private readonly ForumContext _db;

    /// <summary>Password hashing service.</summary>
    private readonly IPasswordHasher<User> _hasher;

    /// <summary>Initializes the account controller.</summary>
    public AccountController(
        ForumContext db,
        IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    /// <summary>Displays the login page.</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    /// <summary>Authenticates an existing user.</summary>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        string username, string password)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Username == username);

        if (user == null || string.IsNullOrEmpty(password))
        {
            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        var result = _hasher.VerifyHashedPassword(
            user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Invalid username or password.";
            return View();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(ClaimTypes.NameIdentifier,
                user.Id.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        if (user.Role == "Staff")
        {
            return RedirectToAction("Index", "Petition");
        }

        return RedirectToAction("Index", "Post");
    }

    /// <summary>Displays the registration page.</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    /// <summary>Registers a new student account.</summary>
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(
        string? username,
        string? password,
        string? confirmPassword)
    {
        username = username?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(username) ||
            username.Length > 100)
        {
            ViewBag.Error = "Please enter a valid username.";
            return View();
        }

        if (string.IsNullOrEmpty(password) ||
            password.Length < 12)
        {
            ViewBag.Error =
                "Password must contain at least 12 characters.";

            return View();
        }

        if (password != confirmPassword)
        {
            ViewBag.Error = "Passwords do not match.";
            return View();
        }

        if (await _db.Users.AnyAsync(
            u => u.Username == username))
        {
            ViewBag.Error = "Username already exists.";
            return View();
        }

        var user = new User
        {
            Username = username,
            Role = "Student"
        };

        user.PasswordHash =
            _hasher.HashPassword(user, password);

        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ViewBag.Error = "Unable to create account.";
            return View();
        }

        return RedirectToAction("Login");
    }

    /// <summary>Signs the user out.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    /// <summary>Displays an authorization error.</summary>
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return Content("Access denied.");
    }
}