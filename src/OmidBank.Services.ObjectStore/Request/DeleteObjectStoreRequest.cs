namespace OmidBank.Services.ObjectStore.Request;

public record DeleteObjectStoreRequest : ObjectStoreRequestBase
{
    public string Key { get; set; } = string.Empty;
}
