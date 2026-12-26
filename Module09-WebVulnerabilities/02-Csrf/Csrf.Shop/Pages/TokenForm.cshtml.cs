using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Csrf.Shop.Pages;

// 9- Razor Pages check the token by themselves before OnPost runs. A missing or wrong token gives 400.
public class TokenFormModel : PageModel
{
    [BindProperty] public int Amount { get; set; } = 10;
    public string Message { get; private set; } = "";

    public void OnPost() => Message = $"Received {Amount}";
}
