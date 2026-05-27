using System.Diagnostics;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.Web.HtmlRendering;
using PuppeteerSharp;
using PuppeteerSharp.Media;

namespace PdfGenerator;

public class BlazorPdfGenerator(ILoggerFactory loggerFactory) : IAsyncDisposable
{
    private static readonly LaunchOptions Options = CreateUnsandboxedBrowserOptions();
    private static readonly PdfOptions PdfOptions = CreatePdfOptionsWithBackgroundGraphics();

    private readonly ILogger<BlazorPdfGenerator> _logger = loggerFactory.CreateLogger<BlazorPdfGenerator>();
    private readonly SemaphoreSlim _browserLock = new(1, 1);
    private IBrowser? _browser;

    public async Task<string> ToHtmlAsync<T>(IDictionary<string, object?> dependencies) where T : IComponent
    {
        Stopwatch htmlStopwatch = Stopwatch.StartNew();

        string html = await Component2Html<T>(dependencies);

        htmlStopwatch.Stop();

        _logger.LogInformation("HTML Generation completed. Elapsed time: {elapsed}ms", htmlStopwatch.ElapsedMilliseconds);

        return html;
    }

    public async Task<byte[]> ToPdfAsync(string html)
    {
        Stopwatch pdfStopwatch = Stopwatch.StartNew();

        byte[] pdfBytes = await Html2PdfAsync(html);

        pdfStopwatch.Stop();

        _logger.LogInformation("PDF Generation completed. Elapsed time: {elapsed}ms", pdfStopwatch.ElapsedMilliseconds);

        return pdfBytes;
    }

    public async ValueTask DisposeAsync()
    {
        if (_browser != null)
        {
            _logger.LogInformation("Disposing browser instance");
            await _browser.DisposeAsync();
            _browser = null;
        }

        _browserLock.Dispose();
    }

    private async Task<string> Component2Html<T>(IDictionary<string, object?> dependencies) where T : IComponent
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder([]);
        builder.Services.AddLogging();

        ServiceProvider serviceProvider = builder.Services.BuildServiceProvider();

        await using HtmlRenderer renderer = new HtmlRenderer(serviceProvider, loggerFactory);
        return await renderer.Dispatcher.InvokeAsync(async () =>
        {
            ParameterView parameterView = ParameterView.FromDictionary(dependencies);
            HtmlRootComponent output = await renderer.RenderComponentAsync<T>(parameterView);

            return output.ToHtmlString();
        });
    }

    private async Task<byte[]> Html2PdfAsync(string html)
    {
        IBrowser browser = await GetOrCreateBrowserAsync();

        await using IPage page = await browser.NewPageAsync();
        await page.SetContentAsync(html);

        return await page.PdfDataAsync(PdfOptions);
    }

    private async Task<IBrowser> GetOrCreateBrowserAsync()
    {
        IBrowser? existingBrowser = GetExistingBrowserIfInitialized();
        if (existingBrowser is not null)
        {
            return existingBrowser;
        }

        await _browserLock.WaitAsync();
        try
        {
            existingBrowser = GetExistingBrowserIfInitialized();
            if (existingBrowser is not null)
            {
                return existingBrowser;
            }

            _logger.LogInformation("Initializing browser instance");

            await DownloadChromiumIfNotUsingSystemInstalled();

            _browser = await Puppeteer.LaunchAsync(Options);
            _logger.LogInformation("Browser instance initialized successfully");

            return _browser;
        }
        finally
        {
            _browserLock.Release();
        }
    }

    private IBrowser? GetExistingBrowserIfInitialized() =>
        _browser is not null && _browser.IsConnected ? _browser : null;

    private static async Task DownloadChromiumIfNotUsingSystemInstalled()
    {
        try
        {
            if (IsUsingSystemInstalledChromium())
            {
                return;
            }

            await new BrowserFetcher().DownloadAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private static bool IsUsingSystemInstalledChromium() =>
        !string.IsNullOrEmpty(GetSystemInstalledChromiumPathOrNull());

    private static string? GetSystemInstalledChromiumPathOrNull() =>
        Environment.GetEnvironmentVariable("PUPPETEER_EXECUTABLE_PATH");

    private static LaunchOptions CreateUnsandboxedBrowserOptions() => new()
    {
        Headless = true,
        Args = ["--no-sandbox"],
        ExecutablePath = GetSystemInstalledChromiumPathOrNull()
    };

    private static PdfOptions CreatePdfOptionsWithBackgroundGraphics() => new()
    {
        Format = PaperFormat.A4,
        MarginOptions = new MarginOptions
        {
            Top = 17,
            Bottom = 17,
            Left = 19,
            Right = 19,
        },
        PrintBackground = true
    };
}