namespace EmployeeManagement.Web.Payroll;

public interface IPayrollCalculator
{
    decimal TaxRate { get; }

    /// <summary>Splits an annual gross salary into gross, tax and net.</summary>
    PayrollBreakdown Calculate(decimal annualGrossSalary);
}
