//aroslava Krysova 
using Microsoft.AspNetCore.Mvc; using Microsoft.AspNetCore.Authentication; using Microsoft.AspNetCore.Authentication.Cookies; using System.Security.Claims;
namespace Forum.Controllers;
public class AccountController : Controller {
    public IActionResult Login()=>View();
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(string username,string password){var accounts=new Dictionary<string,(string Password,string Role)>{{"student1",("DemoStudent1!","Student")},{"student2",("DemoStudent2!","Student")},{"staff",("DemoStaff1!","Staff")}};if(!accounts.TryGetValue(username??"",out var a)||a.Password!=password){ViewBag.Error="Invalid login";return View();}var identity=new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,username!),new Claim(ClaimTypes.Role,a.Role)},CookieAuthenticationDefaults.AuthenticationScheme);await HttpContext.SignInAsync(new ClaimsPrincipal(identity));return RedirectToAction("Index",a.Role=="Staff"?"Petition":"Post");}
    [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await HttpContext.SignOutAsync();return RedirectToAction("Login");}
}