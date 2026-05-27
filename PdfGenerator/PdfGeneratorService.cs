using Microsoft.AspNetCore.Components;

namespace PdfGenerator;

public class PdfGeneratorService : IPdfGeneratorService
{
    private readonly BlazorPdfGenerator _blazorPdfGenerator;
    private readonly ILogger<PdfGeneratorService> _logger;

    public PdfGeneratorService(
        BlazorPdfGenerator blazorPdfGenerator,
        ILogger<PdfGeneratorService> logger)
    {
        _blazorPdfGenerator = blazorPdfGenerator;
        _logger = logger;
    }
    
    public async Task<byte[]> GeneratePdfAsync<TComponent>(IDictionary<string, object?> parameters) where TComponent : IComponent
    {
        _logger.LogInformation("Generating PDF pf {ComponentType}", typeof(TComponent).Name);
        string html = await _blazorPdfGenerator.ToHtmlAsync<TComponent>(parameters);
        
        return await _blazorPdfGenerator.ToPdfAsync(html);
    }
}
