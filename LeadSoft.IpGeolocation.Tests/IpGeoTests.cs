using LeadSoft.Adapter.IpGeolocation;
using LeadSoft.Adapter.IpGeolocation.DTOs;
using System.Net;
using System.Text;

[assembly: CollectionBehavior(CollectionBehavior.CollectionPerAssembly)]

namespace LeadSoft.IpGeolocation.Tests;

public class IpGeoTests
{
    private sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> aAnswer) : HttpMessageHandler
    {
        public List<string> Calls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage aRequest, CancellationToken aCancellationToken)
        {
            Calls.Add(aRequest.RequestUri!.Host);

            return Task.FromResult(aAnswer(aRequest));
        }
    }

    private static HttpResponseMessage Json(string aJson, HttpStatusCode aStatus = HttpStatusCode.OK)
        => new(aStatus) { Content = new StringContent(aJson, Encoding.UTF8, "application/json") };

    private static IpGeo New(FakeHandler aHandler, IpGeoOptions? aOptions = null)
        => new(new HttpClient(aHandler), aOptions ?? new IpGeoOptions { ProviderPause = TimeSpan.Zero });

    private const string IpInfoJson = """{ "ip": "8.8.4.4", "city": "Mountain View", "region": "California", "country": "US", "loc": "37.4056,-122.0775", "org": "AS15169 Google LLC", "postal": "94043", "timezone": "America/Los_Angeles" }""";

    [Theory]
    [InlineData("10.1.2.3")]
    [InlineData("::ffff:192.168.0.10")]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("fd00::1")]
    public async Task PrivateRangeIsAnsweredWithoutAskingAnyService(string aIp)
    {
        FakeHandler handler = new(_ => Json("{}"));

        DTOIpGeo location = await New(handler).GetLocationAsync(aIp);

        Assert.Equal(IpGeoStatus.PrivateRange, location.Status);
        Assert.Null(location.Provider);
        Assert.Empty(handler.Calls);
    }

    [Fact]
    public async Task MainProviderAnswersAndMappedIpv4IsNormalized()
    {
        FakeHandler handler = new(_ => Json(IpInfoJson));

        DTOIpGeo location = await New(handler).GetLocationAsync("::ffff:8.8.4.4");

        Assert.Equal("8.8.4.4", location.Ip);
        Assert.Equal(IpGeoStatus.Resolved, location.Status);
        Assert.Equal("US", location.CountryCode);
        Assert.Equal("Mountain View", location.City);
        Assert.Equal("Google LLC", location.Organization);
        Assert.Equal("AS15169 Google LLC", location.As);
        Assert.Equal(37.4056, location.Latitude);
        Assert.Equal("ipinfo.io", location.Provider);
        Assert.Equal(["ipinfo.io"], handler.Calls);
    }

    [Fact]
    public async Task BackupProviderAnswersWhenTheMainOneReachesItsLimit()
    {
        FakeHandler handler = new(r => r.RequestUri!.Host == "ipinfo.io"
            ? Json("{}", HttpStatusCode.TooManyRequests)
            : Json("""{ "ip": "8.8.4.4", "city": "Mountain View", "country_code": "US", "country_name": "United States", "latitude": 37.4, "longitude": -122.0, "asn": "AS15169", "org": "GOOGLE" }"""));

        DTOIpGeo location = await New(handler).GetLocationAsync("8.8.4.4");

        Assert.Equal("ipapi.co", location.Provider);
        Assert.Equal("AS15169 GOOGLE", location.As);
        Assert.Equal(["ipinfo.io", "ipapi.co"], handler.Calls);
    }

    [Fact]
    public async Task ThrowsWhenNoProviderCanAnswer()
    {
        FakeHandler handler = new(_ => Json("{}", HttpStatusCode.TooManyRequests));

        await Assert.ThrowsAnyAsync<Exception>(() => New(handler).GetLocationAsync("8.8.4.4"));
    }

    [Fact]
    public async Task ProviderThatFailedRestsForTheConfiguredTime()
    {
        FakeHandler handler = new(r => r.RequestUri!.Host == "ipinfo.io" ? Json("{}", HttpStatusCode.TooManyRequests) : Json("""{ "country_code": "BR" }"""));
        IpGeoOptions options = new() { ProviderPause = TimeSpan.FromMinutes(5), Provider = IpGeoProvider.IpInfo };

        using IpGeo location = New(handler, options);

        try
        {
            await location.GetLocationAsync("1.1.1.1");
            handler.Calls.Clear();
            await location.GetLocationAsync("1.0.0.1");

            Assert.Equal(["ipapi.co"], handler.Calls);
        }
        finally
        {
            // static pause is shared by the process: leave it clean for the other tests
            IpGeo.ResetPauses();
        }
    }

    [Fact]
    public async Task InvalidIpIsRefused()
        => await Assert.ThrowsAnyAsync<Exception>(() => New(new FakeHandler(_ => Json("{}"))).GetLocationAsync("not-an-ip"));

    [Fact]
    public async Task CancellationIsCheckedBeforeCallingAService()
    {
        FakeHandler handler = new(_ => Json(IpInfoJson));
        using CancellationTokenSource cancelled = new();

        await cancelled.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(() => New(handler).GetLocationAsync("8.8.4.4", cancelled.Token));
        Assert.Empty(handler.Calls);
    }
}
