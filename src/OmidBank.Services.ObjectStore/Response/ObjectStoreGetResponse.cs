namespace OmidBank.Services.ObjectStore.Response;

public sealed class ObjectStoreGetResponse
{
    public string Bucket { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public string ContentBase64 { get; set; } = string.Empty;

    public string ContentType { get; set; } = "application/octet-stream";

    public long SizeBytes { get; set; }

    public string? ETag { get; set; }
}
