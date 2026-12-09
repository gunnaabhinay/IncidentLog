using IncidentLogbook.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace IncidentLogbook.Pages;

public class IndexModel(IIncidentStore store) : PageModel
{
    [BindProperty(SupportsGet = true)] public int InstitutionId { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public DateOnly From { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
    [BindProperty(SupportsGet = true)] public DateOnly To { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public List<IncidentRow> Results { get; private set; } = [];

    public async Task OnGetAsync() => Results = await store.SearchAsync(InstitutionId, From, To);
}
