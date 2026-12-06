namespace LeadSoft.Adapter.IpGeolocation;

/// <summary>
/// IP location providers.
/// </summary>
public enum IpGeoProvider
{
    /// <summary>
    /// ipinfo.io
    /// </summary>
    IpInfo = 1,

    /// <summary>
    /// ipapi.co
    /// </summary>
    IpApi = 2
}

/// <summary>
/// IP location settings.
/// </summary>
public class IpGeoOptions
{
    /// <summary>
    /// Main provider. The other one is the backup. Default: ipinfo.io.
    /// </summary>
    public IpGeoProvider Provider { get; set; } = IpGeoProvider.IpInfo;

    /// <summary>
    /// ipinfo.io token. Optional: without it, the limit of the service is lower.
    /// </summary>
    public string? IpInfoToken { get; set; }

    /// <summary>
    /// How long a provider that failed or reached its limit is left aside. Default: 2 minutes.
    /// </summary>
    public TimeSpan ProviderPause { get; set; } = TimeSpan.FromMinutes(2);
}
