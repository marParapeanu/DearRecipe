using System.ComponentModel.DataAnnotations;
using DearRecipe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DearRecipe.Areas.Identity.Pages.Account
{
    // Our own version of the Register page. It replaces the default Identity page
    // so we can also ask for the user's first and last name.
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        // The data typed in the form. [BindProperty] fills it automatically on POST.
        [BindProperty]
        public InputModel Input { get; set; } = new();

        // The page the user is sent to after registering (the home page by default).
        public string? ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "First name is required.")]
            [StringLength(50, ErrorMessage = "First name can have at most {1} characters.")]
            [Display(Name = "First name")]
            public string FirstName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Last name is required.")]
            [StringLength(50, ErrorMessage = "Last name can have at most {1} characters.")]
            [Display(Name = "Last name")]
            public string LastName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Password is required.")]
            [StringLength(100, MinimumLength = 6, ErrorMessage = "The password must be at least {2} characters long.")]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        // GET: shows the empty form.
        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
        }

        // POST: the user pressed "Create account".
        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl;
            returnUrl ??= Url.Content("~/");

            // Server-side validation: if a rule above is broken, show the form again with the errors.
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new ApplicationUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                FirstName = Input.FirstName.Trim(),
                LastName = Input.LastName.Trim()
            };

            // Identity hashes the password and saves the user in the AspNetUsers table.
            var result = await _userManager.CreateAsync(user, Input.Password);

            if (result.Succeeded)
            {

                await _userManager.AddToRoleAsync(user, "User");

                _logger.LogInformation("A new account was created for {Email}.", Input.Email);

                // Log the user in right away and send them to the home page.
                await _signInManager.SignInAsync(user, isPersistent: false);
                return LocalRedirect(returnUrl);
            }

            // Errors from Identity (e.g. email already used, weak password) are shown at the top of the form.
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}
