namespace OmidBank.Services.ObjectStore.Request;

public record GetObjectStoreRequest : ObjectStoreRequestBase
{
    public string Key { get; set; } = string.Empty;
}
