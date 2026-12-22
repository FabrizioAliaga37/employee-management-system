using EmployeeManagement.Web.Data;
using EmployeeManagement.Web.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Web.Payroll;

public interface IPayrollReportService
{
    Task<PayrollReportViewModel> BuildAsync(bool includeInactive, CancellationToken cancellationToken = default);
}

public class PayrollReportService : IPayrollReportService
{
    private readonly AppDbContext _db;
    private readonly IPayrollCalculator _calculator;
    private readonly PayrollOptions _options;

    public PayrollReportService(
        AppDbContext db,
        IPayrollCalculator calculator,
        Microsoft.Extensions.Options.IOptions<PayrollOptions> options)
    {
        _db = db;
        _calculator = calculator;
        _options = options.Value;
    }

    public async Task<PayrollReportViewModel> BuildAsync(
        bool includeInactive, CancellationToken cancellationToken = default)
    {
        // Every department is listed, including empty ones: "which departments
        // cost us nothing" is a legitimate answer for this report to give.
        var departments = await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new { d.Id, d.Name })
            .ToListAsync(cancellationToken);

        var salaries = await _db.Employees
            .AsNoTracking()
            .Where(e => includeInactive || e.IsActive)
            .Select(e => new { e.DepartmentId, e.AnnualSalary })
            .ToListAsync(cancellationToken);

        // Tax is summed per employee rather than taken from the department total.
        // With a flat rate the two agree to within a cent, but per-employee is
        // what a payroll system actually charges, so it is what is reported.
        var byDepartment = salaries
            .GroupBy(s => s.DepartmentId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(s => _calculator.Calculate(s.AnnualSalary)).ToList());

        var rows = departments.Select(department =>
        {
            var pay = byDepartment.TryGetValue(department.Id, out var found)
                ? found
                : new List<PayrollBreakdown>();

            var totalGross = pay.Sum(p => p.Gross);

            return new DepartmentPayrollRow
            {
                DepartmentId = department.Id,
                DepartmentName = department.Name,
                Headcount = pay.Count,
                TotalGross = totalGross,
                TotalTax = pay.Sum(p => p.Tax),
                TotalNet = pay.Sum(p => p.Net),
                AverageSalary = pay.Count == 0
                    ? 0m
                    : Math.Round(totalGross / pay.Count, 2, MidpointRounding.AwayFromZero),
                LowestSalary = pay.Count == 0 ? 0m : pay.Min(p => p.Gross),
                HighestSalary = pay.Count == 0 ? 0m : pay.Max(p => p.Gross)
            };
        }).ToList();

        var totals = new PayrollTotals
        {
            Headcount = rows.Sum(r => r.Headcount),
            DepartmentCount = rows.Count,
            TotalGross = rows.Sum(r => r.TotalGross),
            TotalTax = rows.Sum(r => r.TotalTax),
            TotalNet = rows.Sum(r => r.TotalNet)
        };

        foreach (var row in rows)
        {
            row.ShareOfPayrollPercent = totals.TotalGross == 0m
                ? 0m
                : Math.Round(row.TotalGross / totals.TotalGross * 100m, 1, MidpointRounding.AwayFromZero);
        }

        return new PayrollReportViewModel
        {
            Rows = rows.OrderByDescending(r => r.TotalGross).ThenBy(r => r.DepartmentName).ToList(),
            Totals = totals,
            TaxRate = _calculator.TaxRate,
            CurrencyCode = _options.CurrencyCode,
            IncludeInactive = includeInactive
        };
    }
}
