namespace OmidBank.Services.ObjectStore.Request;

public record PresignObjectStoreRequest : ObjectStoreRequestBase
{
    public string Key { get; set; } = string.Empty;

    public string? ContentType { get; set; }

    public int ExpiresInSeconds { get; set; } = 300;
}
