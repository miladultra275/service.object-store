using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OmidBank.Services.ObjectStore.Services;
using Xunit;

namespace OmidBank.Services.ObjectStore.UnitTest;

public class DependencyInjectionExtensionTests
{
    [Fact]
    public void AddObjectStoreServices_registers_http_transport_factory_and_default_service()
    {
        var services = new ServiceCollection();
        services.AddObjectStoreServices(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ObjectStoreClient:BaseUrl"] = "http://localhost:9100",
                ["ObjectStoreClient:ServiceName"] = "nahal"
            })
            .Build());

        services.Should().Contain(d => d.ServiceType == typeof(IObjectStoreFactory));
        services.Should().Contain(d => d.ServiceType == typeof(IObjectStoreService));
        services.Should().Contain(d => d.ServiceType == typeof(IObjectStoreTransport));
    }
}
