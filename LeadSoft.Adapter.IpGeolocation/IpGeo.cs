using LeadSoft.Adapter.IpGeolocation.DTOs;
using LeadSoft.Common.Library;
using LeadSoft.Common.Library.Exceptions;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using static LeadSoft.Common.Library.HttpCall;

namespace LeadSoft.Adapter.IpGeolocation;

/// <summary>
/// Provides functionality to find where an IP address is located, asking a main provider and, if it fails or
/// reaches its limit, a backup one.
/// </summary>
/// <remarks>This class sends HTTP requests to ipinfo.io and ipapi.co. A provider that failed rests for a while
/// (<see cref="IpGeoOptions.ProviderPause"/>), shared by the whole process. Private ranges are answered without
/// any request, so they never spend the limit of the services. The result is not cached here: cache it in the caller.</remarks>
public partial class IpGeo : IIpGeo
{
    private const string _IpInfoName = "ipinfo.io";
    private const string _IpApiName = "ipapi.co";
    private const string _IpV4MappedPrefix = "::ffff:";

    private static readonly ConcurrentDictionary<IpGeoProvider, DateTime> _PausedUntil = new();

    /// <summary>
    /// Asynchronously finds the location of the specified IP address.
    /// </summary>
    /// <remarks>The providers are asked in order, the main one first. The first one that answers wins.</remarks>
    /// <param name="aIp">The IP address (IPv4 or IPv6, with or without the IPv6 mapping prefix).</param>
    /// <param name="cancellationToken">Cancellation token, checked before each call.</param>
    /// <returns>A task representing the asynchronous operation. The task result contains a <see cref="DTOIpGeo"/>
    /// object with the location.</returns>
    /// <exception cref="BadRequestAppException">Thrown if <paramref name="aIp"/> is empty or is not an IP address.</exception>
    /// <exception cref="AppException">Thrown when no provider could answer (limit reached or failure): try again later.</exception>
    public async Task<DTOIpGeo> GetLocationAsync(string aIp, CancellationToken cancellationToken = default)
    {
        string ip = Normalize(aIp);

        if (!IPAddress.TryParse(ip, out IPAddress? address))
            throw new BadRequestAppException($"IP inválido: '{aIp}'");

        if (IsPrivate(address))
            return NewLocation(ip, IpGeoStatus.PrivateRange, null);

        IpGeoProvider[] chain = _Options.Provider == IpGeoProvider.IpApi
            ? [IpGeoProvider.IpApi, IpGeoProvider.IpInfo]
            : [IpGeoProvider.IpInfo, IpGeoProvider.IpApi];

        List<string> errors = [];

        foreach (IpGeoProvider provider in chain)
        {
            if (_PausedUntil.TryGetValue(provider, out DateTime until) && until > DateTime.UtcNow)
            {
                errors.Add($"{provider}: em pausa");
                continue;
            }

            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                return provider == IpGeoProvider.IpInfo ? await AskIpInfoAsync(ip) : await AskIpApiAsync(ip);
            }
            catch (HttpRequestException e)
            {
                DTOCallErrorResponse? dtoError = TryReadError(e);

                _PausedUntil[provider] = DateTime.UtcNow + _Options.ProviderPause;
                errors.Add($"{provider}: {dtoError?.StatusCode} {dtoError?.Reason}".Trim());
            }
            catch (ProviderLimitException e)
            {
                _PausedUntil[provider] = DateTime.UtcNow + _Options.ProviderPause;
                errors.Add($"{provider}: {e.Message}");
            }
        }

        throw new AppException($"Serviço de localização de IP indisponível ou com limite atingido: {ip} | {string.Join(" | ", errors)}");
    }

    #region [ Providers ]

    private async Task<DTOIpGeo> AskIpInfoAsync(string aIp)
    {
        Dictionary<string, string>? headers = string.IsNullOrWhiteSpace(_Options.IpInfoToken)
            ? null
            : new() { ["Authorization"] = $"Bearer {_Options.IpInfoToken}" };

        DTOIpInfoResponse response = await _Client.SendAsync<DTOIpInfoResponse>(HttpMethod.Get, $"https://ipinfo.io/{Uri.EscapeDataString(aIp)}/json", headers);

        return ToLocation(aIp, response);
    }

    private async Task<DTOIpGeo> AskIpApiAsync(string aIp)
    {
        DTOIpApiResponse response = await _Client.SendAsync<DTOIpApiResponse>(HttpMethod.Get, $"https://ipapi.co/{Uri.EscapeDataString(aIp)}/json/");

        return ToLocation(aIp, response);
    }

    internal static DTOIpGeo ToLocation(string aIp, DTOIpInfoResponse aResponse)
    {
        if (aResponse.Bogon == true)
            return NewLocation(aIp, IpGeoStatus.PrivateRange, _IpInfoName);

        DTOIpGeo location = NewLocation(aIp, IpGeoStatus.Resolved, _IpInfoName);

        location.CountryCode = Clean(aResponse.Country);
        location.Country = CountryName(location.CountryCode);
        location.Region = Clean(aResponse.Region);
        location.City = Clean(aResponse.City);
        location.Zip = Clean(aResponse.Postal);
        location.TimeZone = Clean(aResponse.Timezone);
        location.As = Clean(aResponse.Org);
        location.Organization = location.As is not null && location.As.Contains(' ') ? location.As[(location.As.IndexOf(' ') + 1)..] : location.As;

        string[]? loc = aResponse.Loc?.Split(',');

        if (loc?.Length == 2 && double.TryParse(loc[0], CultureInfo.InvariantCulture, out double latitude) && double.TryParse(loc[1], CultureInfo.InvariantCulture, out double longitude))
        {
            location.Latitude = latitude;
            location.Longitude = longitude;
        }

        if (location.CountryCode is null)
            location.Status = IpGeoStatus.NotFound;

        return location;
    }

    internal static DTOIpGeo ToLocation(string aIp, DTOIpApiResponse aResponse)
    {
        if (aResponse.Reserved == true)
            return NewLocation(aIp, IpGeoStatus.PrivateRange, _IpApiName);

        if (aResponse.Error == true)
        {
            if (aResponse.Reason?.Contains("limit", StringComparison.OrdinalIgnoreCase) == true)
                throw new ProviderLimitException(aResponse.Reason);

            return NewLocation(aIp, IpGeoStatus.NotFound, _IpApiName);
        }

        DTOIpGeo location = NewLocation(aIp, IpGeoStatus.Resolved, _IpApiName);

        location.CountryCode = Clean(aResponse.CountryCode);
        location.Country = CountryName(location.CountryCode) ?? Clean(aResponse.CountryName);
        location.Region = Clean(aResponse.Region);
        location.City = Clean(aResponse.City);
        location.Zip = Clean(aResponse.Postal);
        location.TimeZone = Clean(aResponse.Timezone);
        location.Organization = Clean(aResponse.Org);
        location.As = string.Join(' ', new[] { Clean(aResponse.Asn), location.Organization }.Where(s => s is not null));
        location.Latitude = aResponse.Latitude;
        location.Longitude = aResponse.Longitude;

        if (location.CountryCode is null)
            location.Status = IpGeoStatus.NotFound;

        return location;
    }

    private sealed class ProviderLimitException(string aMessage) : Exception(aMessage);

    #endregion

    #region [ Helpers ]

    private static DTOCallErrorResponse? TryReadError(HttpRequestException aException)
    {
        try
        {
            return Newtonsoft.Json.JsonConvert.DeserializeObject<DTOCallErrorResponse>(aException.Message);
        }
        catch (Newtonsoft.Json.JsonException)
        {
            return null;
        }
    }

    private static DTOIpGeo NewLocation(string aIp, IpGeoStatus aStatus, string? aProvider)
        => new() { Ip = aIp, Status = aStatus, Provider = aProvider };

    private static string? Clean(string? aValue)
        => string.IsNullOrWhiteSpace(aValue) ? null : aValue.Trim();

    private static string? CountryName(string? aCode)
    {
        if (string.IsNullOrWhiteSpace(aCode))
            return null;

        try
        {
            return new RegionInfo(aCode).EnglishName;
        }
        catch (ArgumentException)
        {
            return aCode;
        }
    }

    /// <summary>
    /// IP address as it is compared and cached: trimmed, lower case, and IPv4 without the IPv6 mapping prefix.
    /// </summary>
    /// <summary>
    /// Forgets every provider pause (used by tests, since the pause is shared by the process).
    /// </summary>
    internal static void ResetPauses()
        => _PausedUntil.Clear();

    internal static string Normalize(string? aIp)
    {
        string ip = (aIp ?? string.Empty).Trim().ToLowerInvariant();

        return ip.StartsWith(_IpV4MappedPrefix, StringComparison.Ordinal) && ip.Count(c => c == '.') == 3 ? ip[_IpV4MappedPrefix.Length..] : ip;
    }

    /// <summary>
    /// Private, loopback, link local and reserved addresses have no location.
    /// </summary>
    internal static bool IsPrivate(IPAddress aAddress)
    {
        if (aAddress.AddressFamily == AddressFamily.InterNetwork)
        {
            byte[] b = aAddress.GetAddressBytes();

            return b[0] == 0 || b[0] == 10 || b[0] == 127 || (b[0] == 100 && b[1] >= 64 && b[1] <= 127) || (b[0] == 169 && b[1] == 254)
                   || (b[0] == 172 && b[1] >= 16 && b[1] <= 31) || (b[0] == 192 && b[1] == 168) || b[0] >= 224;
        }

        return IPAddress.IsLoopback(aAddress) || aAddress.Equals(IPAddress.IPv6None) || aAddress.IsIPv6LinkLocal || aAddress.IsIPv6SiteLocal || (aAddress.GetAddressBytes()[0] & 0xfe) == 0xfc;
    }

    #endregion
}
