using Microsoft.Extensions.Options;
using OmidBank.Services.ObjectStore.Options;

namespace OmidBank.Services.ObjectStore.Services;

public class ObjectStoreFactory(
    IEnumerable<IObjectStoreTransport> transports,
    IOptions<ObjectStoreOptions> options) : IObjectStoreFactory
{
    private readonly IReadOnlyDictionary<EObjectStoreTransport, IObjectStoreTransport> _transports =
        transports.ToDictionary(transport => transport.Transport);

    public IObjectStoreService Create() => Create(options.Value.Transport);

    public IObjectStoreService Create(EObjectStoreTransport transport)
    {
        if (_transports.TryGetValue(transport, out var service))
            return service;

        throw new InvalidOperationException($"No object-store transport registered for {transport}.");
    }
}
