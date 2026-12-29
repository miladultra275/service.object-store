using OmidBank.Common.Requests;

namespace OmidBank.Services.ObjectStore.Request;

public abstract record ObjectStoreRequestBase : BaseRequest
{
    /// <summary>
    /// Calling product service id. Client package overwrites this from ObjectStoreClient:ServiceName on every call.
    /// ACL builds the bucket from this value.
    /// </summary>
    public string ServiceName { get; set; } = string.Empty;
}
