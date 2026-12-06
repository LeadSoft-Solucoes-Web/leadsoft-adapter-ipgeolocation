using LeadSoft.Adapter.IpGeolocation.DTOs;

namespace LeadSoft.Adapter.IpGeolocation;

/// <summary>
/// Provides an interface for finding where an IP address is located.
/// </summary>
/// <remarks>Implementations of this interface are expected to ask a geolocation service, with a main and a backup
/// provider. The lookup services limit how many IPs can be asked, so the caller is expected to cache the result.
/// The interface extends <see cref="IDisposable"/>, indicating that resources may need to be released after use.</remarks>
public interface IIpGeo : IDisposable
{
    /// <summary>
    /// Asynchronously finds the location of the specified IP address.
    /// </summary>
    /// <param name="aIp">The IP address (IPv4 or IPv6, with or without the IPv6 mapping prefix). Cannot be null or empty.</param>
    /// <param name="cancellationToken">Cancellation token. The services are called through a library that does not accept it, so it is checked before each call.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains a <see cref="DTOIpGeo"/>
    /// object with the location. Private and reserved ranges are answered without asking any service.</returns>
    Task<DTOIpGeo> GetLocationAsync(string aIp, CancellationToken cancellationToken = default);
}
