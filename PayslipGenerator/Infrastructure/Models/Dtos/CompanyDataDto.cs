namespace PayslipGenerator.Infrastructure.Models.Dtos;

public class CompanyDataDto
{
    public string Cvr { get; set; }
    
    public string Name { get; set; }
    public string Street { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    
    public string Logo { get; set; }
}