using PayslipGenerator.Infrastructure.Models.Dtos;
using PayslipPdf.Models;

namespace PayslipGenerator;

public class DetailGenerator
{
    // TODO "Lines" is such a generic name haha
    public static PayslipDetails Generate(PayslipDataDto dataDto, Language danish)
    {
        var details = GetDetails(dataDto).ToList();

        return new  PayslipDetails(details);
    }

    private static IEnumerable<PayslipDetail> GetDetails(PayslipDataDto dataDto)
    {
        yield return new PayslipDetail(1000, "Månedsløn").WithBeløb(dataDto.EmployeeData.Pay);
        yield return new PayslipDetail(3061, "Værdi af sundhedsforsikring").WithSomething(109.56m);
        yield return new PayslipDetail(3152, "Tandforsikring").WithBeløb(-130.92m);
        yield return new PayslipDetail(4911, "Ferie XXXX").WithSomething(1);
        yield return new PayslipDetail(6021, "Pension egen obligatorisk %").WithGrundlag(dataDto.EmployeeData.Pay).WithSats(3).WithBeløb(dataDto.EmployeeData.Pay * -0.03m);
        yield return new PayslipDetail(6201, "Pension egen frivillig %").WithGrundlag(dataDto.EmployeeData.Pay).WithSats(10).WithBeløb(dataDto.EmployeeData.Pay * -0.1m);
    }
}