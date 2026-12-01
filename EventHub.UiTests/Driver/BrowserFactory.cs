using EventHub.UiTests.Config;
using Microsoft.Playwright;

namespace EventHub.UiTests.Driver
{
    public class BrowserFactory(BrowserConfig config)
    {
        public Task<IBrowser> LaunchAsync(IPlaywright playwright)
        {
            var options = new BrowserTypeLaunchOptions
            {
                Headless = config.Headless,
                Args = config.Args,
                SlowMo = config.SlowMo,
                Timeout = config.TimeoutSeconds * 1000
            };

            switch (config.Engine.ToLowerInvariant())
            {
                case "chromium":
                    return playwright.Chromium.LaunchAsync(options);
                case "firefox":
                    return playwright.Firefox.LaunchAsync(options);
                case "edge":
                    options.Channel = "msedge";
                    return playwright.Chromium.LaunchAsync(options);
                case "chrome":
                    options.Channel = "chrome";
                    return playwright.Chromium.LaunchAsync(options);
                case "webkit":
                    return playwright.Webkit.LaunchAsync(options);
                default:
                    throw new NotSupportedException($"Browser engine {config.Engine} is not supported");
            }
        }

        public async Task<IBrowserContext> CreateContextAsync(IBrowser browser)
        {
            var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = config.IgnoreHTTPSErrors,
                ViewportSize = ViewportSize.NoViewport
            });

            context.SetDefaultTimeout(config.TimeoutSeconds * 1000);

            return context;
        }
    } 
}