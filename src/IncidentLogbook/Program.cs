using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using IncidentLogbook.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(o =>
{
    o.Conventions.AuthorizeFolder("/");
    o.Conventions.AllowAnonymousToPage("/Login");
    o.Conventions.AuthorizePage("/Edit", "Editor");
});
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o => { o.LoginPath = "/Login"; o.AccessDeniedPath = "/Denied"; });
builder.Services.AddAuthorization(o => o.AddPolicy("Editor", p => p.RequireRole("Editor")));
builder.Services.AddScoped<IIncidentStore, SqlIncidentStore>();

var app = builder.Build();
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

// REST API
var api = app.MapGroup("/api/incidents").RequireAuthorization();
api.MapGet("/", async (int institutionId, DateOnly from, DateOnly to, IIncidentStore store) =>
    Results.Ok(await store.SearchAsync(institutionId, from, to)));
api.MapGet("/{id:int}", async (int id, IIncidentStore store) =>
    await store.GetAsync(id) is { } found ? Results.Ok(found) : Results.NotFound());
api.MapPost("/", async (IncidentInput input, IIncidentStore store, ClaimsPrincipal user) =>
{
    var errors = new List<ValidationResult>();
    if (!Validator.TryValidateObject(input, new ValidationContext(input), errors, true))
        return Results.BadRequest(errors.Select(e => e.ErrorMessage));
    input.IncidentId = 0;
    var id = await store.SaveAsync(input, user.Identity!.Name!);
    return Results.Created($"/api/incidents/{id}", new { id });
}).RequireAuthorization("Editor");

app.Run();

public partial class Program { }
