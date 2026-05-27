using System.Text.Json;

namespace PayslipGenerator.Infrastructure;

public class DataLoader
{
    public T? Load<T>()
    {
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string filePath = Path.Combine(desktopPath, "Payslip", "Data.json");

        string data = File.ReadAllText(filePath);
        
        var teest = JsonSerializer.Deserialize<T>(data);
        
        return teest;
    }
}