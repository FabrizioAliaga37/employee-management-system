using EmployeeManagement.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Web.Data;

public static class DatabaseInitializer
{
    public static async Task InitialiseAsync(
        AppDbContext db, bool seedSampleData, ILogger logger)
    {
        logger.LogInformation("Applying EF Core migrations.");
        await db.Database.MigrateAsync();

        if (!seedSampleData || await db.Departments.AnyAsync())
        {
            return;
        }

        logger.LogInformation("Empty database detected - inserting sample data.");

        var engineering = new Department { Name = "Engineering", Description = "Product development and platform." };
        var finance = new Department { Name = "Finance", Description = "Accounting, payroll and procurement." };
        var people = new Department { Name = "People & Culture", Description = "Recruitment, HR and training." };
        var operations = new Department { Name = "Operations", Description = "Service delivery and support." };

        db.Departments.AddRange(engineering, finance, people, operations);

        db.Employees.AddRange(
            New("Amara", "Okafor", "amara.okafor@example.com", "Principal Engineer", 142_000m, 2019, 3, 4, engineering),
            New("Ravi", "Deshpande", "ravi.deshpande@example.com", "Senior Developer", 118_500m, 2021, 6, 14, engineering),
            New("Chloe", "Tremblay", "chloe.tremblay@example.com", "Developer", 92_750m, 2023, 1, 9, engineering),
            New("Marcus", "Bell", "marcus.bell@example.com", "QA Analyst", 78_300m, 2022, 9, 26, engineering),
            New("Priya", "Nair", "priya.nair@example.com", "Finance Manager", 121_000m, 2018, 11, 5, finance),
            New("Tom", "Whelan", "tom.whelan@example.com", "Payroll Specialist", 74_950m, 2020, 4, 20, finance),
            New("Sofia", "Marchetti", "sofia.marchetti@example.com", "Accounts Clerk", 61_200m, 2024, 2, 12, finance),
            New("Grace", "Adeyemi", "grace.adeyemi@example.com", "HR Business Partner", 96_400m, 2021, 8, 2, people),
            New("Daniel", "Kowalski", "daniel.kowalski@example.com", "Recruiter", 68_800m, 2023, 5, 15, people),
            New("Hannah", "Lindqvist", "hannah.lindqvist@example.com", "Operations Lead", 104_250m, 2017, 10, 30, operations),
            New("Omar", "Haddad", "omar.haddad@example.com", "Support Analyst", 66_500m, 2022, 12, 1, operations),
            New("Beatrice", "Nguyen", "beatrice.nguyen@example.com", "Scheduler", 59_900m, 2024, 7, 8, operations),
            // One leaver, so the report's "active only" filter has something to hide.
            Leaver("Ian", "Foster", "ian.foster@example.com", "Developer", 88_000m, 2019, 2, 18, engineering));

        await db.SaveChangesAsync();
    }

    private static Employee New(
        string first, string last, string email, string title,
        decimal salary, int year, int month, int day, Department department) => new()
    {
        FirstName = first,
        LastName = last,
        Email = email,
        JobTitle = title,
        AnnualSalary = salary,
        HireDate = new DateOnly(year, month, day),
        IsActive = true,
        Department = department
    };

    private static Employee Leaver(
        string first, string last, string email, string title,
        decimal salary, int year, int month, int day, Department department)
    {
        var employee = New(first, last, email, title, salary, year, month, day, department);
        employee.IsActive = false;
        return employee;
    }
}
