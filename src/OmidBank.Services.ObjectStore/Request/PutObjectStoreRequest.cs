namespace OmidBank.Services.ObjectStore.Request;

public record PutObjectStoreRequest : ObjectStoreRequestBase
{
    public string Key { get; set; } = string.Empty;

    public string ContentBase64 { get; set; } = string.Empty;

    public string ContentType { get; set; } = "application/octet-stream";

    public IReadOnlyDictionary<string, string>? Metadata { get; set; }
}
