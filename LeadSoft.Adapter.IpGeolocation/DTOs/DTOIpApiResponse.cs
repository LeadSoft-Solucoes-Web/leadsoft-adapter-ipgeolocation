using Newtonsoft.Json;

namespace LeadSoft.Adapter.IpGeolocation.DTOs;

/// <summary>
/// Raw answer of ipapi.co.
/// </summary>
public class DTOIpApiResponse
{
    /// <summary>
    /// IP address that was asked.
    /// </summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>
    /// True when the service refused to answer (see <see cref="Reason"/>).
    /// </summary>
    [JsonProperty("error")]
    public bool? Error { get; set; }

    /// <summary>
    /// Why the service refused to answer (for example, rate limit reached).
    /// </summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    /// <summary>
    /// True for private and reserved ranges, which have no location.
    /// </summary>
    [JsonProperty("reserved")]
    public bool? Reserved { get; set; }

    /// <summary>
    /// City name.
    /// </summary>
    [JsonProperty("city")]
    public string? City { get; set; }

    /// <summary>
    /// Region (state) name.
    /// </summary>
    [JsonProperty("region")]
    public string? Region { get; set; }

    /// <summary>
    /// Country code (ISO 3166-1 alpha-2).
    /// </summary>
    [JsonProperty("country_code")]
    public string? CountryCode { get; set; }

    /// <summary>
    /// Country name.
    /// </summary>
    [JsonProperty("country_name")]
    public string? CountryName { get; set; }

    /// <summary>
    /// Postal code.
    /// </summary>
    [JsonProperty("postal")]
    public string? Postal { get; set; }

    /// <summary>
    /// Latitude.
    /// </summary>
    [JsonProperty("latitude")]
    public double? Latitude { get; set; }

    /// <summary>
    /// Longitude.
    /// </summary>
    [JsonProperty("longitude")]
    public double? Longitude { get; set; }

    /// <summary>
    /// Time zone (IANA name).
    /// </summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>
    /// Autonomous system number, like "AS15169".
    /// </summary>
    [JsonProperty("asn")]
    public string? Asn { get; set; }

    /// <summary>
    /// Organization that owns the network.
    /// </summary>
    [JsonProperty("org")]
    public string? Org { get; set; }
}
