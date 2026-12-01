using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using IdentitySignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace SheridanStudentPortal.Pages.Account
{
	[AllowAnonymous]
	public sealed class LoginModel(SignInManager<IdentityUser> signInManager) : PageModel
	{
		[BindProperty]
		public LoginInput Input { get; set; } = new();

		[BindProperty(SupportsGet = true)]
		public string? ReturnUrl { get; set; }

		public async Task<IActionResult> OnPostAsync()
		{
			if(!ModelState.IsValid)
				return Page();

			IdentitySignInResult result = await signInManager.PasswordSignInAsync(Input.UserId, Input.Password, isPersistent: false, lockoutOnFailure: true);

			if(!result.Succeeded)
			{
				ModelState.AddModelError(string.Empty, "Invalid User ID or password, or sign-in is temporarily unavailable.");
				return Page();
			}

			if(ReturnUrl is string returnUrl && Url.IsLocalUrl(returnUrl))
				return LocalRedirect(returnUrl);

			return RedirectToPage("/Index");
		}

		public sealed class LoginInput
		{
			[Required]
			[Display(Name = "User ID")]
			[RegularExpression(@"^[1-9][0-9]{8}\z", ErrorMessage = "Enter your 9-digit User ID.")]
			public string UserId { get; set; } = string.Empty;

			[Required]
			[DataType(DataType.Password)]
			public string Password { get; set; } = string.Empty;
		}
	}
}