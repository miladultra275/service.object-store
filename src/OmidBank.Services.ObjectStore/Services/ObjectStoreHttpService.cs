using Microsoft.Extensions.Options;
using OmidBank.Common.Helper.Http;
using OmidBank.Common.Models.Read.Results;
using OmidBank.Services.ObjectStore.Options;
using OmidBank.Services.ObjectStore.Request;
using OmidBank.Services.ObjectStore.Response;

namespace OmidBank.Services.ObjectStore.Services;

public class ObjectStoreHttpService(IHttpHelper httpHelper, IOptions<ObjectStoreOptions> options)
    : IObjectStoreTransport
{
    private readonly ObjectStoreOptions _options = options.Value;

    public EObjectStoreTransport Transport => EObjectStoreTransport.Http;

    public Task<Result<ObjectStorePutResponse>> Put(PutObjectStoreRequest request, CancellationToken ct)
    {
        Stamp(request);
        return PostAsync<PutObjectStoreRequest, ObjectStorePutResponse>(_options.PutPath, request, ct);
    }

    public Task<Result<ObjectStoreGetResponse>> Get(GetObjectStoreRequest request, CancellationToken ct)
    {
        Stamp(request);
        return PostAsync<GetObjectStoreRequest, ObjectStoreGetResponse>($"{_options.GetPath.TrimEnd('/')}/get", request, ct);
    }

    public Task<Result<bool>> Delete(DeleteObjectStoreRequest request, CancellationToken ct)
    {
        Stamp(request);
        return PostAsync<DeleteObjectStoreRequest, bool>($"{_options.DeletePath.TrimEnd('/')}/delete", request, ct);
    }

    public Task<Result<ObjectStorePresignResponse>> PresignGet(PresignObjectStoreRequest request, CancellationToken ct)
    {
        Stamp(request);
        return PostAsync<PresignObjectStoreRequest, ObjectStorePresignResponse>(_options.PresignGetPath, request, ct);
    }

    public Task<Result<ObjectStorePresignResponse>> PresignPut(PresignObjectStoreRequest request, CancellationToken ct)
    {
        Stamp(request);
        return PostAsync<PresignObjectStoreRequest, ObjectStorePresignResponse>(_options.PresignPutPath, request, ct);
    }

    private void Stamp(ObjectStoreRequestBase request)
    {
        if (string.IsNullOrWhiteSpace(_options.ServiceName))
            throw new InvalidOperationException("ObjectStoreClient:ServiceName is required.");

        request.ServiceName = _options.ServiceName.Trim();
    }

    private async Task<Result<TResponse>> PostAsync<TRequest, TResponse>(
        string path,
        TRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return await httpHelper.PostExternalAsync<TRequest, Result<TResponse>>(
                BuildUrl(path), null, request, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return Result<TResponse>.Failure(
                EErrorCategory.ExternalService,
                "ObjectStore-Unavailable",
                "خطا در فراخوانی سرویس ذخیره‌سازی");
        }
    }

    private string BuildUrl(string path)
    {
        var baseUrl = (_options.BaseUrl ?? string.Empty).TrimEnd('/');
        var relative = string.IsNullOrWhiteSpace(path)
            ? string.Empty
            : path.StartsWith('/') ? path : "/" + path;
        return baseUrl + relative;
    }
}
