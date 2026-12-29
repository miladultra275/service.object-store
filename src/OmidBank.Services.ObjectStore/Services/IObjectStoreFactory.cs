using OmidBank.Services.ObjectStore.Options;

namespace OmidBank.Services.ObjectStore.Services;

public interface IObjectStoreFactory
{
    IObjectStoreService Create();

    IObjectStoreService Create(EObjectStoreTransport transport);
}
