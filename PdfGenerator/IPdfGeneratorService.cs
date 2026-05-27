using Microsoft.AspNetCore.Components;

namespace PdfGenerator;

public interface IPdfGeneratorService
{
    public Task<byte[]> GeneratePdfAsync<TComponent>(IDictionary<string, object?> parameters)
        where TComponent : IComponent;
}
