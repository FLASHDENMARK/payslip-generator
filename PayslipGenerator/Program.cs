using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PayslipGenerator;
using PayslipGenerator.Infrastructure;
using PdfGenerator;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices(services =>
    {
        services.AddScoped<IPdfGeneratorService, PdfGeneratorService>();
        services.AddSingleton<BlazorPdfGenerator>();
        services.AddSingleton<DataLoader>();
        services.AddTransient<App>();
    })
    .Build();

var app = host.Services.GetRequiredService<App>();
await app.Run();