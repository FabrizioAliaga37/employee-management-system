using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.Models.ViewModels;

/// <summary>
/// Form models are bound instead of entities so that a crafted POST cannot set
/// fields the form never showed (over-posting).
/// </summary>
public class DepartmentFormModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Department name is required.")]
    [StringLength(100)]
    [Display(Name = "Department name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(400)]
    public string? Description { get; set; }
}
