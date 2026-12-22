using Microsoft.Extensions.Options;

namespace EmployeeManagement.Web.Payroll;


public class PayrollCalculator : IPayrollCalculator
{
    private readonly PayrollOptions _options;

    public PayrollCalculator(IOptions<PayrollOptions> options) => _options = options.Value;

    public decimal TaxRate => _options.TaxRate;

    public PayrollBreakdown Calculate(decimal annualGrossSalary)
    {
        if (annualGrossSalary < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(annualGrossSalary), annualGrossSalary, "Salary cannot be negative.");
        }

        var gross = Round(annualGrossSalary);
        var tax = Round(gross * _options.TaxRate);

        
        return new PayrollBreakdown(gross, tax, gross - tax);
    }

    private static decimal Round(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
