namespace LeadSoft.Adapter.IpGeolocation.DTOs;

/// <summary>
/// Result of the lookup of an IP address.
/// </summary>
public class DTOIpGeo
{
    /// <summary>
    /// IP address that was looked up, normalized (IPv4 without the IPv6 mapping prefix).
    /// </summary>
    public string Ip { get; set; } = string.Empty;

    /// <summary>
    /// Result of the lookup.
    /// </summary>
    public IpGeoStatus Status { get; set; }

    /// <summary>
    /// Country name.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code.
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Region (state).
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// City.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Postal code.
    /// </summary>
    public string? Zip { get; set; }

    /// <summary>
    /// IANA time zone.
    /// </summary>
    public string? TimeZone { get; set; }

    /// <summary>
    /// Approximate latitude.
    /// </summary>
    public double? Latitude { get; set; }

    /// <summary>
    /// Approximate longitude.
    /// </summary>
    public double? Longitude { get; set; }

    /// <summary>
    /// Organization that owns the address.
    /// </summary>
    public string? Organization { get; set; }

    /// <summary>
    /// Autonomous system (provider network), like "AS15169 Google LLC".
    /// </summary>
    public string? As { get; set; }

    /// <summary>
    /// Service that answered the lookup. Null for private ranges, which are never sent to a service.
    /// </summary>
    public string? Provider { get; set; }
}

/// <summary>
/// Result of the lookup of an IP address.
/// </summary>
public enum IpGeoStatus
{
    /// <summary>
    /// Location found.
    /// </summary>
    Resolved = 1,

    /// <summary>
    /// Private, loopback, link local or reserved range: it has no location, and no service was asked.
    /// </summary>
    PrivateRange = 2,

    /// <summary>
    /// The service does not know this IP.
    /// </summary>
    NotFound = 3
}
