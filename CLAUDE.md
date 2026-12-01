# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

C# / .NET 10 test automation for the EventHub app (UI at `https://eventhub.rahulshettyacademy.com/`, API at `https://api.eventhub.rahulshettyacademy.com/api`). One project, [EventHub.UiTests](EventHub.UiTests), in `EventHub.TestAutomation.sln`. It combines Playwright (UI) and RestSharp (API) under NUnit, with Allure reporting. The framework scaffolding exists, but there are no test classes or NUnit base fixtures yet.

## Commands

Run from the repo root:

```
dotnet build
dotnet test                                              # all tests
dotnet test --filter "FullyQualifiedName~SomeTestName"   # single test (or Name=..., TestCategory=...)
TEST_CONFIG=staging dotnet test                          # layer appsettings.staging.json over the base config
pwsh EventHub.UiTests/bin/Debug/net10.0/playwright.ps1 install chrome   # one-time Playwright browser install after build
```

## Architecture

Layers, from lowest to highest:

- **Config/**: `TestConfig.Load()` merges `appsettings.json`, then `appsettings.{TEST_CONFIG}.json`, then `appsettings.local.json`, in that order (later files win). It throws if `TEST_CONFIG` is set but the matching file is missing from the output directory. The `appsettings*.json` files are copied to the output directory by the csproj. `ApiConfig.From(TestConfig)` validates that `ApiBaseUrl` is absolute. `BrowserConfig.Engine` accepts chromium, chrome, edge, firefox and webkit. The `chrome` and `edge` values use the Playwright `Channel` option on Chromium.
- **Driver/BrowserFactory**: builds the `IBrowser` and `IBrowserContext` from `BrowserConfig`. The context uses `ViewportSize.NoViewport`, so `--start-maximized` takes effect.
- **Http/**: `ApiClient` wraps RestSharp. It adds a bearer token after `SetToken`, and it records every request as an `ApiCall` in a thread-safe list, which tests can use for failure diagnostics. `ApiCall.From` omits request bodies for `auth*` endpoints and omits response bodies for successful `auth*` calls, so credentials and tokens stay out of logs. It also truncates bodies to 2000 characters. `RestResponseExtensions` and `Helpers/ApiAssert` hold response helpers and assertions.
- **Services/**: one thin class per API area (`AuthService`, `EventsService`, `BookingsService`), each taking the shared `ApiClient`. `ServiceFixture` bundles them, so one `ApiClient` (one auth token) backs all services in a test.
- **Models/**: request and response DTOs, grouped by area (Auth, Events, Bookings).
- **Builders/ and TestData/**: fluent builders (`EventBuilder`, `BookingBuilder`, `AuthBuilder`) create request payloads with random defaults from `TestData/EventData` and `HelperMethods.RandomId`. Override only the fields a test cares about.
- **Helpers/CleanupRegistry**: collects async cleanup actions, such as deleting events or bookings created through the API. `RunAsync()` runs them in reverse (LIFO) order and returns the exceptions instead of throwing, so one failed cleanup doesn't stop the rest. Callers, such as a teardown, must check the returned failures.

## Known quirks

- `appsettings.json` has the key `IngoreHTTPSErrors`, which doesn't match `BrowserConfig.IgnoreHTTPSErrors`. It never binds, so the property default (`true`) applies. Fix the key if you change this setting.
- `appsettings.json` has `Browser.Headless: false` and `Engine: chrome`, which needs an installed Chrome. For CI or headless runs, override these in `appsettings.local.json` or an env-specific file.
