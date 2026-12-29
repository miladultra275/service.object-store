using OmidBank.Common.Models.Read.Results;
using OmidBank.Services.ObjectStore.Request;
using OmidBank.Services.ObjectStore.Response;

namespace OmidBank.Services.ObjectStore.Services;

public interface IObjectStoreService
{
    Task<Result<ObjectStorePutResponse>> Put(PutObjectStoreRequest request, CancellationToken ct);

    Task<Result<ObjectStoreGetResponse>> Get(GetObjectStoreRequest request, CancellationToken ct);

    Task<Result<bool>> Delete(DeleteObjectStoreRequest request, CancellationToken ct);

    Task<Result<ObjectStorePresignResponse>> PresignGet(PresignObjectStoreRequest request, CancellationToken ct);

    Task<Result<ObjectStorePresignResponse>> PresignPut(PresignObjectStoreRequest request, CancellationToken ct);
}
