using EmployeeManagement.Web.Models.Entities;
using EmployeeManagement.Web.Payroll;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Web.Models.ViewModels;

public class EmployeeIndexViewModel
{
    public IReadOnlyList<EmployeeRow> Employees { get; init; } = Array.Empty<EmployeeRow>();
    public IEnumerable<SelectListItem> Departments { get; init; } = Enumerable.Empty<SelectListItem>();

    // Current filter state, echoed back so the form keeps its values.
    public string? Search { get; init; }
    public int? DepartmentId { get; init; }
    public bool IncludeInactive { get; init; }

    public string CurrencyCode { get; init; } = "CAD";
}

public class EmployeeRow
{
    public required Employee Employee { get; init; }
    public required PayrollBreakdown Pay { get; init; }
}
