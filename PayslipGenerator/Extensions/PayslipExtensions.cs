using PayslipGenerator.Infrastructure.Models.Dtos;
using PayslipGenerator.Models;
using PayslipPdf.Models;

namespace PayslipGenerator.Extensions;

public static class PayslipExtensions
{
    public static PayslipData ToPayslipData(this PayslipDataDto data)
    {
        Month month = (Month)data.Month;
        
        var monthInt = (int)month;
        var from = new DateOnly(data.Year, monthInt, 1);
        var to = from.AddDays(DateTime.DaysInMonth(data.Year, monthInt) - 1);

        var companyData = new CompanyData(data.CompanyData.Name, data.CompanyData.Cvr,
            data.CompanyData.Street, data.CompanyData.City, data.CompanyData.PostalCode, data.CompanyData.Logo);

        var employeeData = new EmployeeData(data.EmployeeData.Cpr, data.EmployeeData.Name, data.EmployeeData.Street,
            data.EmployeeData.City, data.EmployeeData.PostalCode, data.EmployeeData.Pay, data.EmployeeData.Taxes,
            data.EmployeeData.ObligatoryPension, data.EmployeeData.VoluntaryPension, data.EmployeeData.HireDate);
        
        return new PayslipData(from, to, companyData, employeeData);
    }
}