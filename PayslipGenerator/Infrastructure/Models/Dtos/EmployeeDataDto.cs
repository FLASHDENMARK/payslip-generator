namespace PayslipGenerator.Infrastructure.Models.Dtos;

public class EmployeeDataDto
{
    public string Cpr { get; set; }
    public string Name { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    public DateOnly HireDate { get; set; }
    
    public decimal Pay { get; set; }
    public int Taxes { get; set; }
    public int ObligatoryPension { get; set; }
    public int VoluntaryPension { get; set; }
}