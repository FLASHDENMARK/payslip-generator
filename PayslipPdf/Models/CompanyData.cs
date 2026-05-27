namespace PayslipPdf.Models;

public class CompanyData
{
    public string Name { get; }
    public string Cvr { get; set; }
    
    public string Street { get; }
    public string City { get; }
    public string PostalCode { get; }
    
    public string Logo { get; }

    public CompanyData(string name, string cvr, string street, string city, string postalCode, string logo)
    {
        Name = name;
        Cvr = cvr;
        Street = street;
        City = city;
        PostalCode = postalCode;
        Logo = logo;
    }
}