using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace IncidentLogbook.Pages;

public class LoginModel(IWebHostEnvironment env) : PageModel
{
    public IActionResult OnGet() => env.IsDevelopment() ? Page() : NotFound();

    public async Task<IActionResult> OnPostAsync(string role)
    {
        if (!env.IsDevelopment() || role is not ("Editor" or "Viewer")) return NotFound();
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.Name, $"demo-{role}"), new Claim(ClaimTypes.Role, role)],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(new ClaimsPrincipal(identity));
        return RedirectToPage("/Index");
    }
}
