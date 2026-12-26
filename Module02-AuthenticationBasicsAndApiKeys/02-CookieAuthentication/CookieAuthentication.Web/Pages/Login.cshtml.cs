using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookieAuthentication.Web.Pages;

public class LoginModel : PageModel
{
    [BindProperty] public string UserName { get; set; } = "";
    [BindProperty] public string Password { get; set; } = "";
    [BindProperty(SupportsGet = true)] public string? ReturnUrl { get; set; }

    // 4- Check the password, then write the user into the encrypted cookie.
    public async Task<IActionResult> OnPostAsync()
    {
        if (UserName != "ali" || Password != "demo-password")
        {
            ModelState.AddModelError("", "Wrong user name or password.");
            return Page();
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, UserName)], "Cookies");
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return LocalRedirect(ReturnUrl ?? "/");
    }
}
