using Microsoft.Extensions.Configuration;

namespace EventHub.UiTests.Config
{
    public class BrowserConfig
    {
        public string Engine { get; init; } = "chromium";
        public bool Headless { get; init; } = true;
        public string[] Args { get; init; } = [];
        public float SlowMo { get; init; }
        public bool IgnoreHTTPSErrors { get; init; } = true;
        public int TimeoutSeconds { get; init; }  = 30;
    }
}