namespace EmployeeManagement.Web.Models.ViewModels;

/// <summary>
/// The report: annual payroll cost broken down by department, with the 10% tax
/// charge separated out from take-home pay.
///
/// It answers the questions a manager actually asks of this data - what does
/// each department cost us, how much of the payroll does it represent, and what
/// is the tax bill - rather than simply listing rows that already exist on the
/// employee screen.
/// </summary>
public class PayrollReportViewModel
{
    public required IReadOnlyList<DepartmentPayrollRow> Rows { get; init; }
    public required PayrollTotals Totals { get; init; }

    public decimal TaxRate { get; init; }
    public string CurrencyCode { get; init; } = "CAD";
    public bool IncludeInactive { get; init; }
    public DateTime GeneratedAtUtc { get; init; } = DateTime.UtcNow;

    public bool HasData => Totals.Headcount > 0;
}

public class DepartmentPayrollRow
{
    public required int DepartmentId { get; init; }
    public required string DepartmentName { get; init; }
    public required int Headcount { get; init; }
    public required decimal TotalGross { get; init; }
    public required decimal TotalTax { get; init; }
    public required decimal TotalNet { get; init; }
    public required decimal AverageSalary { get; init; }
    public required decimal LowestSalary { get; init; }
    public required decimal HighestSalary { get; init; }

    /// <summary>This department's share of total gross payroll, as a percentage.</summary>
    public decimal ShareOfPayrollPercent { get; set; }
}

public class PayrollTotals
{
    public required int Headcount { get; init; }
    public required int DepartmentCount { get; init; }
    public required decimal TotalGross { get; init; }
    public required decimal TotalTax { get; init; }
    public required decimal TotalNet { get; init; }
    public decimal AverageSalary => Headcount == 0
        ? 0m
        : Math.Round(TotalGross / Headcount, 2, MidpointRounding.AwayFromZero);
}
