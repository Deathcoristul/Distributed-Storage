using StorageNode.Models.Helpers;

namespace StorageNode.Services;

public interface IStorageService
{
    Task<Response> Upload(HttpRequest request);
    Response Download(string fileId);
    Task<Response> Replicate(string fileId, string targetIp, int targetPort, string token);
    Response Copy(string fileId, string originalFileId);
    Response Delete(string fileId);
}
