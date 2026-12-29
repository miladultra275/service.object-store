using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OmidBank.Services.ObjectStore.Options;
using OmidBank.Services.ObjectStore.Services;

namespace OmidBank.Services.ObjectStore;

public static class DependencyInjectionExtension
{
    public static IServiceCollection AddObjectStoreServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddOptions<ObjectStoreOptions>()
            .Bind(config.GetSection(ObjectStoreOptions.SectionName))
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ServiceName),
                "ObjectStoreClient:ServiceName is required.")
            .ValidateOnStart();

        services.AddScoped<IObjectStoreTransport, ObjectStoreHttpService>();
        services.AddScoped<IObjectStoreFactory, ObjectStoreFactory>();
        services.AddScoped<IObjectStoreService>(sp => sp.GetRequiredService<IObjectStoreFactory>().Create());
        return services;
    }
}
