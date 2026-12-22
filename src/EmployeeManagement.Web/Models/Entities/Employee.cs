using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.Models.Entities;

public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(200), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>Annual gross salary in the organisation's single reporting currency.</summary>
    public decimal AnnualSalary { get; set; }

    public DateOnly HireDate { get; set; }

    /// <summary>
    /// False for leavers. Rows are kept rather than deleted so that historical
    /// department totals do not silently change when someone leaves.
    /// </summary>
    public bool IsActive { get; set; } = true;

    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
