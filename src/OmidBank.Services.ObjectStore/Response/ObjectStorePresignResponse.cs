namespace OmidBank.Services.ObjectStore.Response;

public sealed class ObjectStorePresignResponse
{
    public string Bucket { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public DateTime ExpiresAtUtc { get; set; }

    public string HttpMethod { get; set; } = "GET";
}
