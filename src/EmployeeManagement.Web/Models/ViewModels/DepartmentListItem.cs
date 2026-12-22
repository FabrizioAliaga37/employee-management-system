namespace EmployeeManagement.Web.Models.ViewModels;

public class DepartmentListItem
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public int EmployeeCount { get; init; }
}
