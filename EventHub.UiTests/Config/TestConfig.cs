using Microsoft.Extensions.Configuration;

namespace EventHub.UiTests.Config
{
    public class TestConfig
    {
        public string BaseUrl { get; init; } = "";
        public string ApiBaseUrl { get; init; } = "";
        public int TimeoutSeconds { get; init; } = 30;
        public BrowserConfig Browser { get; init; } = new();

          public static TestConfig Load()
        {
            var env = Environment.GetEnvironmentVariable("TEST_CONFIG");

            if (!string.IsNullOrEmpty(env) && !File.Exists(Path.Combine(AppContext.BaseDirectory, $"appsettings.{env}.json")))
            {
                throw new InvalidOperationException($"TEST_EVN is {env} but appsettings.{env}.json was not found, please make sure the file exists in the output directory.");
            }

            return new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddJsonFile($"appsettings.{env}.json", optional: true)
                .AddJsonFile($"appsettings.local.json", optional: true)
                .Build()
                .Get<TestConfig>() ?? throw new InvalidOperationException("Could not bind the configuration file to TestConfig. Please check that appsettings.json exissts and has values");

        }
    }
}