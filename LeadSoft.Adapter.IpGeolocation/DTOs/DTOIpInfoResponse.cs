using Newtonsoft.Json;

namespace LeadSoft.Adapter.IpGeolocation.DTOs;

/// <summary>
/// Raw answer of ipinfo.io.
/// </summary>
public class DTOIpInfoResponse
{
    /// <summary>
    /// IP address that was asked.
    /// </summary>
    [JsonProperty("ip")]
    public string? Ip { get; set; }

    /// <summary>
    /// True for private and reserved ranges, which have no location.
    /// </summary>
    [JsonProperty("bogon")]
    public bool? Bogon { get; set; }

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
    /// Country code.
    /// </summary>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>
    /// "latitude,longitude".
    /// </summary>
    [JsonProperty("loc")]
    public string? Loc { get; set; }

    /// <summary>
    /// "AS15169 Google LLC".
    /// </summary>
    [JsonProperty("org")]
    public string? Org { get; set; }

    /// <summary>
    /// Postal code.
    /// </summary>
    [JsonProperty("postal")]
    public string? Postal { get; set; }

    /// <summary>
    /// Time zone (IANA name).
    /// </summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }
}
