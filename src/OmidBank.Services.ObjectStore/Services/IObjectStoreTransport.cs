using OmidBank.Services.ObjectStore.Options;

namespace OmidBank.Services.ObjectStore.Services;

public interface IObjectStoreTransport : IObjectStoreService
{
    EObjectStoreTransport Transport { get; }
}
