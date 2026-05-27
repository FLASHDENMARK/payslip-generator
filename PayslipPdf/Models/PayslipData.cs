using System.Globalization;

namespace PayslipPdf.Models;

public class PayslipData
{
    public string PeriodFrom { get; private set; }
    public string PeriodTo { get; private set; }
    public int PeriodYear { get; private set; }
    public string PayTransferDay { get; private set; }
    public string PayTransferAmount { get; private set; }
    public CompanyData CompanyData { get; private set; }
    public EmployeeData EmployeeData { get; private set; }

    public PayslipData(DateOnly periodFrom, DateOnly periodTo, CompanyData companyData, EmployeeData employeeData)
    {
        PeriodFrom = periodFrom.ToString("d. MMMM", new CultureInfo("da-DK"));
        PeriodTo = periodTo.ToString("d. MMMM", new CultureInfo("da-DK"));
        PeriodYear = periodFrom.Year;

        PayTransferDay = GetPreviousWeekday(periodTo).ToString("dd-MM-yyyy", new CultureInfo("da-DK"));
        // TODO Fix hardcoded 50000
        PayTransferAmount = 50000m.ToString("N2", new CultureInfo("da-DK"));
        
        CompanyData = companyData;
        EmployeeData = employeeData;
    }
    
    // TODO Doesn't care about holidays
    private static DateOnly GetPreviousWeekday(DateOnly date)
    {
        return date.DayOfWeek switch
        {
            DayOfWeek.Saturday => date.AddDays(-1),
            DayOfWeek.Sunday => date.AddDays(-2),
            _ => date
        };
    }
}