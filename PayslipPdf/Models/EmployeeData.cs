namespace PayslipPdf.Models;

public class EmployeeData
{
   public string Cpr { get; set; }

   public string Name { get; }
   public string Street { get; }
   public string City { get; }
   public string PostalCode { get; }
   
   public decimal Pay { get; } 
   public int Taxes { get; } 
   public int ObPension { get; } 
   public int VuPension { get; }
   public DateOnly HireDate { get; set; }

   public EmployeeData(string cpr, string name, string street, string city, string postalCode, decimal pay, int taxes,
      int obPension, int vuPension, DateOnly hireDate)
   {
      Cpr = cpr;
      Name = name;
      Street = street;
      City = city;
      PostalCode = postalCode;
      Pay = pay;
      Taxes = taxes;
      ObPension = obPension;
      VuPension = vuPension;
      HireDate = hireDate;
   }
}