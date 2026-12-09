using System.ComponentModel.DataAnnotations;
namespace IncidentLogbook.Data;

public record IncidentRow(int IncidentId, DateTime OccurredOn, string Category, string Status, string Summary);

// The rules here are checked on every save, from both the web pages and the API.
public class IncidentInput
{
    public int IncidentId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose an institution.")]
    public int InstitutionId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a category.")]
    public int CategoryId { get; set; }

    [Display(Name = "Date and time")]
    public DateTime OccurredOn { get; set; } = DateTime.Today;

    [RegularExpression("Open|Closed", ErrorMessage = "Choose Open or Closed.")]
    public string Status { get; set; } = "Open";

    [Required(ErrorMessage = "Enter a summary."), StringLength(200, ErrorMessage = "Summary must be 200 characters or fewer.")]
    public string Summary { get; set; } = "";
}

// Same lists as database/02_seed.sql
public static class Lookups
{
    public static readonly string[] Institutions = ["North Facility", "South Facility", "East Facility", "West Facility", "Central Facility"];
    public static readonly string[] Categories = ["Maintenance", "Medical", "Safety", "Visitor"];
}
