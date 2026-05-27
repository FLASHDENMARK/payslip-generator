namespace PayslipGenerator.Infrastructure.Models.Dtos;

public class PayslipDataDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public CompanyDataDto CompanyData { get; set; }
    public EmployeeDataDto EmployeeData { get; set; }
}