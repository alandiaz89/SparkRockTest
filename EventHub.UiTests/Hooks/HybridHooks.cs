using EventHub.UiTests.Builders;
using EventHub.UiTests.Helpers;
using EventHub.UiTests.Http;
using EventHub.UiTests.Services;
using EventHub.UiTests.Config;
using EventHub.UiTests.Models.Auth;
using EventHub.UiTests.Models.Events;
using RestSharp;

namespace EventHub.UiTests.Hooks;

public abstract class HybridHooks : PlaywrightHooks
{
    private ApiClient? _api;
    private readonly CleanupRegistry _cleanup = new();
    private AuthRequest? _owner;

    protected ServiceFixture Services { get; private set; } = null!;

    [SetUp]
    public void SetUpApi()
    {
        _api = new ApiClient(ApiConfig.From(Config));
        Services = new ServiceFixture(_api);
    }

    [TearDown]
    public async Task TearDownApi()
    {
        IReadOnlyList<Exception> failures;
        try
        {
            failures = await _cleanup.RunAsync();
        }
        finally
        {
            _api?.Dispose();
        }

        Assert.That(failures.Select(f => f.Message), Is.Empty, "API cleanup must succeed");
    }

    protected async Task<AuthRequest> RegisterUser(AuthRequest? user = null)
    {
        user ??= new AuthBuilder().Build();
        var response = await Services.Auth.Register(user);
        Assert.That((int)response.StatusCode, Is.EqualTo(201), "Precondition: registration must succeed");
        _owner = user;
        return user;
    }

    protected async Task LoginAs(AuthRequest user)
    {
        var response = await Services.Auth.Login(user);
        var token = response.Data?.Token;
        Assert.That(token, Is.Not.Null.And.Not.Empty, $"Precondition: login must succeed (returned {(int)response.StatusCode})");
        _api!.SetToken(token!);
    }

    /// <summary>Creates an event and tracks it, so teardown deletes it even if the test later fails.</summary>
    protected async Task<RestResponse<EventResponse>> CreateEvent(CreateEventRequest request)
    {
        var response = await Services.Events.CreateEvent(request);
        if (response.Data?.Data is { Id: > 0 } created)
        {
            RegisterEventCleanup(created.Id);
        }

        return response;
    }

    // Cleanup runs LIFO, so for each event the order is: log in, cancel bookings, delete the event.
    // Bookings go first because deleting an event with active bookings would otherwise cascade.
    // Repeating the first two steps per event is harmless: they are idempotent.
    private void RegisterEventCleanup(int eventId)
    {
        _cleanup.Add(async () =>
        {
            var response = await Services.Events.DeleteEvent(eventId);
            var status = (int)response.StatusCode;
            if (status is not (>= 200 and < 300) && status != 404)
            {
                throw new InvalidOperationException($"delete event {eventId}: DELETE returned {status}");
            }
        });

        _cleanup.Add(async () =>
        {
            var bookings = await Services.Bookings.GetBookings();
            foreach (var booking in bookings.Data?.Data ?? [])
            {
                var cancel = await Services.Bookings.CancelBooking(booking.Id);
                var status = (int)cancel.StatusCode;
                if (status is not (>= 200 and < 300) && status != 404)
                {
                    throw new InvalidOperationException($"cancel booking {booking.Id}: DELETE returned {status}");
                }
            }
        });

        _cleanup.Add(async () =>
        {
            var login = await Services.Auth.Login(_owner ?? throw new InvalidOperationException("no registered user"));
            var token = login.Data?.Token;
            if (string.IsNullOrEmpty(token))
            {
                throw new InvalidOperationException($"cleanup login returned {(int)login.StatusCode}");
            }

            _api!.SetToken(token);
        });
    }
}
