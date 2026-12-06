using Microsoft.Extensions.DependencyInjection;

namespace LeadSoft.Adapter.IpGeolocation;

/// <summary>
/// Adds the IP location service to the specified <see cref="IServiceCollection"/>.
/// </summary>
/// <remarks>This method registers the <see cref="IIpGeo"/> service implementation using the specified
/// lifetime. Use a singleton lifetime if the service should be shared across the entire application, or a scoped
/// lifetime if it should be unique per request.</remarks>
public static class Injection
{
    /// <summary>
    /// Adds the IP location service to the specified <see cref="IServiceCollection"/>.
    /// </summary>
    /// <remarks>This method registers the <see cref="IIpGeo"/> service implementation using the
    /// specified lifetime. A provider that fails rests for a while on the whole process, whatever the lifetime.</remarks>
    /// <param name="services">The <see cref="IServiceCollection"/> to which the service will be added.</param>
    /// <param name="useSingleton">A boolean value indicating whether the service should be registered as a singleton. <see langword="true"/>
    /// to register the service as a singleton; otherwise, <see langword="false"/> to register it with a scoped
    /// lifetime.</param>
    /// <param name="configure">Optional settings: main provider and ipinfo.io token.</param>
    public static void AddIpGeoApi(this IServiceCollection services, bool useSingleton = false, Action<IpGeoOptions>? configure = null)
    {
        IpGeoOptions options = new();

        configure?.Invoke(options);

        services.AddSingleton(options);

        if (useSingleton)
            services.AddSingleton<IIpGeo, IpGeo>();
        else
            services.AddScoped<IIpGeo, IpGeo>();
    }
}
