using EmployeeManagement.Web.Data;
using EmployeeManagement.Web.Models.Entities;
using EmployeeManagement.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Web.Controllers;

public class DepartmentsController : Controller
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var departments = await _db.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentListItem
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                EmployeeCount = d.Employees.Count(e => e.IsActive)
            })
            .ToListAsync(ct);

        return View(departments);
    }

    public IActionResult Create() => View("Form", new DepartmentFormModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DepartmentFormModel form, CancellationToken ct)
    {
        await GuardDuplicateNameAsync(form, ct);

        if (!ModelState.IsValid)
        {
            return View("Form", form);
        }

        _db.Departments.Add(new Department { Name = form.Name.Trim(), Description = form.Description?.Trim() });
        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"Department \"{form.Name.Trim()}\" was created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var department = await _db.Departments.FindAsync([id], ct);
        if (department is null) return NotFound();

        return View("Form", new DepartmentFormModel
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DepartmentFormModel form, CancellationToken ct)
    {
        if (id != form.Id) return BadRequest();

        await GuardDuplicateNameAsync(form, ct);

        if (!ModelState.IsValid)
        {
            return View("Form", form);
        }

        var department = await _db.Departments.FindAsync([id], ct);
        if (department is null) return NotFound();

        department.Name = form.Name.Trim();
        department.Description = form.Description?.Trim();
        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"Department \"{department.Name}\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var department = await _db.Departments
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DepartmentListItem
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                EmployeeCount = d.Employees.Count()
            })
            .FirstOrDefaultAsync(ct);

        if (department is null) return NotFound();

        return View(department);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        var department = await _db.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

        if (department is null) return NotFound();

        // Checked here as well as enforced by the FK: a clear message beats a
        // database exception surfacing as a 500.
        if (department.Employees.Count > 0)
        {
            TempData["Error"] =
                $"\"{department.Name}\" still has {department.Employees.Count} employee(s). " +
                "Reassign them before deleting the department.";
            return RedirectToAction(nameof(Index));
        }

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync(ct);

        TempData["Status"] = $"Department \"{department.Name}\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task GuardDuplicateNameAsync(DepartmentFormModel form, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(form.Name)) return;

        var name = form.Name.Trim();
        var clash = await _db.Departments
            .AnyAsync(d => d.Id != form.Id && d.Name == name, ct);

        if (clash)
        {
            ModelState.AddModelError(nameof(form.Name), "A department with that name already exists.");
        }
    }
}
