namespace OmidBank.Services.ObjectStore.Options;

public class ObjectStoreOptions
{
    public const string SectionName = "ObjectStoreClient";

    public EObjectStoreTransport Transport { get; set; } = EObjectStoreTransport.Http;

    public string BaseUrl { get; set; } = string.Empty;

    public string GrpcAddress { get; set; } = string.Empty;

    /// <summary>
    /// Required. Stamped on every request. ACL derives the bucket from this value.
    /// </summary>
    public string ServiceName { get; set; } = string.Empty;

    public string PutPath { get; set; } = "/v1/objects";

    public string GetPath { get; set; } = "/v1/objects";

    public string DeletePath { get; set; } = "/v1/objects";

    public string PresignGetPath { get; set; } = "/v1/objects/presign/get";

    public string PresignPutPath { get; set; } = "/v1/objects/presign/put";
}
