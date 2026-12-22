using System.Globalization;
using System.Text;
using EmployeeManagement.Web.Payroll;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.Web.Controllers;

public class ReportsController : Controller
{
    private readonly IPayrollReportService _reports;

    public ReportsController(IPayrollReportService reports) => _reports = reports;

    public async Task<IActionResult> Payroll(bool includeInactive, CancellationToken ct)
    {
        return View(await _reports.BuildAsync(includeInactive, ct));
    }

    
    public async Task<IActionResult> PayrollCsv(bool includeInactive, CancellationToken ct)
    {
        var report = await _reports.BuildAsync(includeInactive, ct);

        var csv = new StringBuilder();
        csv.AppendLine("Department,Headcount,Gross,Tax,Net,Average salary,Share of payroll %");

        foreach (var row in report.Rows)
        {
            csv.AppendLine(string.Join(',', [
                Escape(row.DepartmentName),
                row.Headcount.ToString(CultureInfo.InvariantCulture),
                Money(row.TotalGross),
                Money(row.TotalTax),
                Money(row.TotalNet),
                Money(row.AverageSalary),
                row.ShareOfPayrollPercent.ToString("0.0", CultureInfo.InvariantCulture)
            ]));
        }

        csv.AppendLine(string.Join(',', [
            "TOTAL",
            report.Totals.Headcount.ToString(CultureInfo.InvariantCulture),
            Money(report.Totals.TotalGross),
            Money(report.Totals.TotalTax),
            Money(report.Totals.TotalNet),
            Money(report.Totals.AverageSalary),
            "100.0"
        ]));

        var fileName = $"payroll-by-department-{DateTime.UtcNow:yyyy-MM-dd}.csv";
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", fileName);
    }

    private static string Money(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Escape(string value) =>
        value.Contains(',') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
}
