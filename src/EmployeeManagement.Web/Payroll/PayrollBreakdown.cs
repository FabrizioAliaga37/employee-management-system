namespace EmployeeManagement.Web.Payroll;

/// <summary>Gross / tax / net for a single salary, already rounded to cents.</summary>
public readonly record struct PayrollBreakdown(decimal Gross, decimal Tax, decimal Net)
{
    public decimal MonthlyGross => Round(Gross / 12m);
    public decimal MonthlyTax => Round(Tax / 12m);
    public decimal MonthlyNet => Round(Net / 12m);

    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
