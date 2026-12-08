using Microsoft.Extensions.DependencyInjection;
using OpenLibrary.Core.Client;
using OpenLibrary.Core.Lookup;

namespace OpenLibrary.Core;

public static class DependencyInjection
{
    private static readonly Uri OpenLibraryBaseAddress = new("https://openlibrary.org/");

    public static IServiceCollection AddOpenLibrary(this IServiceCollection services, Action<BookLookupOptions>? configure = null)
    {
        services.AddMemoryCache();
        services.AddOptions<BookLookupOptions>().Configure(options => configure?.Invoke(options));

        services
            .AddHttpClient<IOpenLibraryClient, OpenLibraryClient>(client =>
            {
                client.BaseAddress = OpenLibraryBaseAddress;

                // Open Library asks API consumers to identify themselves.
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "OpenLibraryIsbnLookup/1.0 (+https://github.com/JoseVidal-2295/OpenLibrary)");
            })
            .AddStandardResilienceHandler();

        services.AddTransient<BookLookupService>();

        return services;
    }
}
