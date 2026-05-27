using System.Diagnostics;
using PayslipGenerator.Extensions;
using PayslipGenerator.Infrastructure;
using PayslipGenerator.Infrastructure.Models.Dtos;
using PayslipPdf;
using PdfGenerator;

namespace PayslipGenerator;

public class App(IPdfGeneratorService pdfGeneratorService, DataLoader dataLoader)
{
    public async Task Run()
    {
        PayslipDataDto? loadedData = dataLoader.Load<PayslipDataDto>();
        
        if (loadedData is null)
            throw new Exception("Could not load Payslip data.");

        var payslipDetails = DetailGenerator.Generate(loadedData, Language.Danish);

        var payslipData = loadedData.ToPayslipData();
        
        IDictionary<string, object?> dependencies = new Dictionary<string, object?>
        {
            { nameof(Payslip.PayslipData), payslipData },
            { nameof(Payslip.PayslipDetails), payslipDetails },
        };
        
        var bytes = await pdfGeneratorService.GeneratePdfAsync<Payslip>(dependencies);
        
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string filePath = Path.Combine(desktopPath, "Payslip", "Payslip.pdf");

        await File.WriteAllBytesAsync(filePath, bytes);
        
        Process.Start(new ProcessStartInfo
        {
            FileName = filePath,
            UseShellExecute = true
        });
    }
}