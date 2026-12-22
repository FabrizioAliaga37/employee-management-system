using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.Models.Entities;


public class Department
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Free-text note. Optional, purely descriptive.</summary>
    [StringLength(400)]
    public string? Description { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
