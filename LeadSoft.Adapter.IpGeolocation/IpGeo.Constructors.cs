using System.Reflection;

namespace LeadSoft.Adapter.IpGeolocation;

/// <summary>
/// IP location integration
/// </summary>
public partial class IpGeo
{
    private readonly HttpClient _Client;
    private readonly IpGeoOptions _Options;

    /// <summary>
    /// Constructor
    /// </summary>
    public IpGeo() : this(new IpGeoOptions())
    {
    }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="aOptions">Settings</param>
    public IpGeo(IpGeoOptions aOptions) : this(new HttpClient(), aOptions)
    {
    }

    /// <summary>
    /// Constructor with the client given, to be used in tests or with a preconfigured <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="aClient">Http client. It is disposed with this object.</param>
    /// <param name="aOptions">Settings</param>
    public IpGeo(HttpClient aClient, IpGeoOptions aOptions)
    {
        _Client = aClient;
        _Options = aOptions;
        _Client.DefaultRequestHeaders.UserAgent.ParseAdd($"LeadSoft.Adapter.IpGeolocation/{Assembly.GetExecutingAssembly().GetName().Version} (+https://www.nuget.org/packages/LeadSoft.Adapter.IpGeolocation)");
    }

    /// <summary>
    /// Dispose Method
    /// </summary>
    public void Dispose()
    {
        _Client.Dispose();
        GC.SuppressFinalize(this);
    }
}
