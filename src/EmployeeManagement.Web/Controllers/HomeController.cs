using EmployeeManagement.Web.Models;
using EmployeeManagement.Web.Payroll;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPayrollReportService _reports;

    public HomeController(IPayrollReportService reports) => _reports = reports;

    /// <summary>
    /// Landing page. It reuses the report service rather than re-querying, so
    /// the headline numbers can never disagree with the report itself.
    /// </summary>
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        return View(await _reports.BuildAsync(includeInactive: false, ct));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
