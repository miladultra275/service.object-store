namespace OmidBank.Services.ObjectStore.Response;

public sealed class ObjectStorePutResponse
{
    public string Bucket { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public string? ETag { get; set; }

    public long SizeBytes { get; set; }
}
