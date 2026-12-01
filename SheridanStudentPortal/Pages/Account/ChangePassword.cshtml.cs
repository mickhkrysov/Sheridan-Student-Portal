using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace SheridanStudentPortal.Pages.Account
{
	[Authorize]
	public sealed class ChangePasswordModel(UserManager<IdentityUser> users, SignInManager<IdentityUser> signInManager) : PageModel
	{
		[BindProperty]
		public PasswordInput Input { get; set; } = new();

		[TempData]
		public string? StatusMessage { get; set; }

		public async Task<IActionResult> OnPostAsync()
		{
			if(!ModelState.IsValid)
				return Page();

			IdentityUser? account = await users.GetUserAsync(User);

			if(account is null)
			{
				await signInManager.SignOutAsync();
				return RedirectToPage("/Account/Login");
			}

			IdentityResult result = await users.ChangePasswordAsync(account, Input.CurrentPassword, Input.NewPassword);

			if(!result.Succeeded)
			{
				IdentityError[] errors = result.Errors.ToArray();

				for(int index = 0 ; index < errors.Length ; index++)
					ModelState.AddModelError(string.Empty, errors[index].Description);

				return Page();
			}

			await signInManager.RefreshSignInAsync(account);

			StatusMessage = "Your password was changed.";
			return RedirectToPage("/Account/ChangePassword");
		}

		public async Task<IActionResult> OnPostLogoutAsync()
		{
			await signInManager.SignOutAsync();
			return RedirectToPage("/Index");
		}

		public sealed class PasswordInput
		{
			[Required]
			[Display(Name = "Current password")]
			[DataType(DataType.Password)]
			public string CurrentPassword { get; set; } = string.Empty;

			[Required]
			[Display(Name = "New password")]
			[DataType(DataType.Password)]
			public string NewPassword { get; set; } = string.Empty;

			[Required]
			[Display(Name = "Confirm new password")]
			[DataType(DataType.Password)]
			[Compare(nameof(NewPassword), ErrorMessage = "The new passwords do not match.")]
			public string ConfirmPassword { get; set; } = string.Empty;
		}
	}
}