using EmployeeManagement.Web.Data;
using EmployeeManagement.Web.Models.Entities;
using EmployeeManagement.Web.Models.ViewModels;
using EmployeeManagement.Web.Payroll;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EmployeeManagement.Web.Controllers;

public class EmployeesController : Controller
{
    private readonly AppDbContext _db;
    private readonly IPayrollCalculator _calculator;
    private readonly PayrollOptions _options;

    public EmployeesController(
        AppDbContext db, IPayrollCalculator calculator, IOptions<PayrollOptions> options)
    {
        _db = db;
        _calculator = calculator;
        _options = options.Value;
    }

    public async Task<IActionResult> Index(
        string? search, int? departmentId, bool includeInactive, CancellationToken ct)
    {
        var query = _db.Employees.AsNoTracking().Include(e => e.Department).AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(e => e.IsActive);
        }

        if (departmentId is > 0)
        {
            query = query.Where(e => e.DepartmentId == departmentId);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e =>
                EF.Functions.Like(e.FirstName, $"%{term}%") ||
                EF.Functions.Like(e.LastName, $"%{term}%") ||
                EF.Functions.Like(e.Email, $"%{term}%") ||
                EF.Functions.Like(e.JobTitle, $"%{term}%"));
        }

        var employees = await query
            .OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
            .ToListAsync(ct);

        return View(new EmployeeIndexViewModel
        {
            Employees = employees
                .Select(e => new EmployeeRow { Employee = e, Pay = _calculator.Calculate(e.AnnualSalary) })
                .ToList(),
            Departments = await DepartmentOptionsAsync(ct),
            Search = search,
            DepartmentId = departmentId,
            IncludeInactive = includeInactive,
            CurrencyCode = _options.CurrencyCode
        });
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var employee = await _db.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (employee is null) return NotFound();

        ViewBag.CurrencyCode = _options.CurrencyCode;
        ViewBag.TaxRate = _calculator.TaxRate;

        return View(new EmployeeRow
        {
            Employee = employee,
            Pay = _calculator.Calculate(employee.AnnualSalary)
        });
    }

    public async Task<IActionResult> Create(CancellationToken ct)
    {
        return View("Form", new EmployeeFormModel { Departments = await DepartmentOptionsAsync(ct) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeFormModel form, CancellationToken ct)
    {
        await ValidateAsync(form, ct);

        if (!ModelState.IsValid)
        {
            form.Departments = await DepartmentOptionsAsync(ct);
            return View("Form", form);
        }

        _db.Employees.Add(new Employee
        {
            FirstName = form.FirstName.Trim(),
            LastName = form.LastName.Trim(),
            Email = form.Email.Trim(),
            JobTitle = form.JobTitle.Trim(),
            AnnualSalary = form.AnnualSalary,
            HireDate = form.HireDate,
            IsActive = form.IsActive,
            DepartmentId = form.DepartmentId
        });

        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"{form.FirstName.Trim()} {form.LastName.Trim()} was added.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var employee = await _db.Employees.FindAsync([id], ct);
        if (employee is null) return NotFound();

        return View("Form", new EmployeeFormModel
        {
            Id = employee.Id,
            FirstName = employee.FirstName,
            LastName = employee.LastName,
            Email = employee.Email,
            JobTitle = employee.JobTitle,
            AnnualSalary = employee.AnnualSalary,
            HireDate = employee.HireDate,
            IsActive = employee.IsActive,
            DepartmentId = employee.DepartmentId,
            Departments = await DepartmentOptionsAsync(ct)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeFormModel form, CancellationToken ct)
    {
        if (id != form.Id) return BadRequest();

        await ValidateAsync(form, ct);

        if (!ModelState.IsValid)
        {
            form.Departments = await DepartmentOptionsAsync(ct);
            return View("Form", form);
        }

        var employee = await _db.Employees.FindAsync([id], ct);
        if (employee is null) return NotFound();

        employee.FirstName = form.FirstName.Trim();
        employee.LastName = form.LastName.Trim();
        employee.Email = form.Email.Trim();
        employee.JobTitle = form.JobTitle.Trim();
        employee.AnnualSalary = form.AnnualSalary;
        employee.HireDate = form.HireDate;
        employee.IsActive = form.IsActive;
        employee.DepartmentId = form.DepartmentId;

        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"{employee.FullName} was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var employee = await _db.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, ct);

        if (employee is null) return NotFound();

        return View(employee);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var employee = await _db.Employees.FindAsync([id], ct);
        if (employee is null) return NotFound();

        _db.Employees.Remove(employee);
        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"{employee.FullName} was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Marks a leaver inactive - the usual alternative to deleting the row.</summary>
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var employee = await _db.Employees.FindAsync([id], ct);
        if (employee is null) return NotFound();

        employee.IsActive = false;
        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"{employee.FullName} was marked as a leaver and is excluded from payroll totals.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateAsync(EmployeeFormModel form, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(form.Email))
        {
            var email = form.Email.Trim();
            if (await _db.Employees.AnyAsync(e => e.Id != form.Id && e.Email == email, ct))
            {
                ModelState.AddModelError(nameof(form.Email), "Another employee already uses that email address.");
            }
        }

        if (form.DepartmentId > 0 && !await _db.Departments.AnyAsync(d => d.Id == form.DepartmentId, ct))
        {
            ModelState.AddModelError(nameof(form.DepartmentId), "That department no longer exists.");
        }

        if (form.HireDate > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(form.HireDate), "Hire date cannot be in the future.");
        }
    }

    private async Task<List<SelectListItem>> DepartmentOptionsAsync(CancellationToken ct) =>
        await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
            .ToListAsync(ct);
}
