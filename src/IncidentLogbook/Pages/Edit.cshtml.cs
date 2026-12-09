using IncidentLogbook.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace IncidentLogbook.Pages;

public class EditModel(IIncidentStore store) : PageModel
{
    [BindProperty] public IncidentInput Input { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null) return Page();
        var found = await store.GetAsync(id.Value);
        if (found is null) return NotFound();
        Input = found;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await store.SaveAsync(Input, User.Identity!.Name!);
        return RedirectToPage("/Index", new { InstitutionId = Input.InstitutionId });
    }
}
