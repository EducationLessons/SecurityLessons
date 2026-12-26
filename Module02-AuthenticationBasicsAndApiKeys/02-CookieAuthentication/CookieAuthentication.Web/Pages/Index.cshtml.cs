using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CookieAuthentication.Web.Pages;

// 5- A page that needs a login. Without one, the browser is redirected to /Login.
[Authorize]
public class IndexModel : PageModel
{
    // 7- Logout deletes the cookie.
    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync();
        return RedirectToPage("/Login");
    }
}
