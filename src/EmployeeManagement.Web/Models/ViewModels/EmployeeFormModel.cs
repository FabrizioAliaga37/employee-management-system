using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Web.Models.ViewModels;

public class EmployeeFormModel
{
    public int Id { get; set; }

    [Required, StringLength(50), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(200)]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100), Display(Name = "Job title")]
    public string JobTitle { get; set; } = string.Empty;

    [Display(Name = "Annual gross salary")]
    [Range(0.01, 100_000_000, ErrorMessage = "Salary must be greater than zero.")]
    [DataType(DataType.Currency)]
    public decimal AnnualSalary { get; set; }

    [Display(Name = "Hire date"), DataType(DataType.Date)]
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Display(Name = "Currently employed")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Department")]
    [Range(1, int.MaxValue, ErrorMessage = "Select a department.")]
    public int DepartmentId { get; set; }

    /// <summary>Populated by the controller; never bound from the request.</summary>
    public IEnumerable<SelectListItem> Departments { get; set; } = Enumerable.Empty<SelectListItem>();
}
