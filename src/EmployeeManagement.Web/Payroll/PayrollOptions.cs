using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Web.Payroll;

public class PayrollOptions
{
    public const string SectionName = "Payroll";

    /// <summary>Flat tax rate applied to gross salary. 0.10 == 10%.</summary>
    [Range(0d, 1d, ErrorMessage = "Payroll:TaxRate must be a fraction between 0 and 1.")]
    public decimal TaxRate { get; set; } = 0.10m;

    /// <summary>Currency code used for display only; no FX conversion is performed.</summary>
    [Required]
    public string CurrencyCode { get; set; } = "CAD";
}
