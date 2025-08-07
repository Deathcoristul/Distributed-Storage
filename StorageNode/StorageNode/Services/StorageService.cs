using StorageNode.Models.Helpers;
using System.Net;
using System.Net.Http.Headers;

namespace StorageNode.Services;

public class StorageService : IStorageService
{
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;
    private readonly string _storageRoot;

    public StorageService(IConfiguration config)
    {
        _config = config;
        _httpClient = new HttpClient();
        _storageRoot = _config["Storage:RootFolder"] ?? "Files";
    }

    public Response Copy(string fileId, string originalFileId)
    {
        if (string.IsNullOrEmpty(fileId))
        {
            return new Response("The file is required.", HttpStatusCode.BadRequest);
        }

        if (string.IsNullOrEmpty(originalFileId))
        {
            return new Response("The original file is required.", HttpStatusCode.BadRequest);
        }

        string filePath = Path.Combine(_storageRoot, originalFileId);
        if (!File.Exists(filePath))
        {
            return new Response("File not found.", HttpStatusCode.NotFound);
        }

        byte[] fileBytes = File.ReadAllBytes(filePath);

        string newFilePath = Path.Combine(_storageRoot, fileId);

        File.WriteAllBytes(newFilePath, fileBytes);

        return new Response(new { FileId = fileId, Message = "File copied successfully." }, HttpStatusCode.OK);
    }

    public Response Delete(string fileId)
    {
        if (string.IsNullOrEmpty(fileId))
        {
            return new Response("The file is required.", HttpStatusCode.BadRequest);
        }

        string filePath = Path.Combine(_storageRoot, fileId);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        return new Response(new { FileId = fileId, Message = "File deleted successfully." }, HttpStatusCode.OK);
    }

    public Response Download(string fileId)
    {
        if (string.IsNullOrEmpty(fileId))
        {
            return new Response("fileId is required.", HttpStatusCode.BadRequest);
        }

        string filePath = Path.Combine(_storageRoot, fileId);
        if (!File.Exists(filePath))
        {
            return new Response("File not found.", HttpStatusCode.NotFound);
        }

        byte[] fileBytes = File.ReadAllBytes(filePath);
        return new Response(fileBytes, HttpStatusCode.OK);
    }

    public async Task<Response> Replicate(string fileId, string targetIp, int targetPort, string token)
    {
        if (string.IsNullOrEmpty(fileId) || string.IsNullOrEmpty(targetIp))
        {
            return new Response("fileId and targetIp are required.", HttpStatusCode.BadRequest);
        }

        string filePath = Path.Combine(_storageRoot, fileId);
        if (!File.Exists(filePath))
        {
            return new Response("Source file not found on this node.", HttpStatusCode.NotFound);
        }

        try
        {
            byte[] fileBytes = await File.ReadAllBytesAsync(filePath);
            string url = $"http://{targetIp}:{targetPort}/storage/upload";

            using MultipartFormDataContent content = new MultipartFormDataContent();
            ByteArrayContent fileContent = new ByteArrayContent(fileBytes);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            content.Add(fileContent, "file", fileId);
            content.Add(new StringContent(fileId), "fileId");

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            HttpResponseMessage response = await _httpClient.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                return new Response($"File {fileId} replicated successfully.", HttpStatusCode.OK);
            }
            else
            {
                string respContent = await response.Content.ReadAsStringAsync();
                return new Response(respContent, response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            return new Response($"Replication failed: {ex.Message}", HttpStatusCode.InternalServerError);
        }
    }

    public async Task<Response> Upload(HttpRequest request)
    {
        IFormCollection form = await request.ReadFormAsync();
        string fileId = form["fileId"].ToString();
        if (string.IsNullOrEmpty(fileId))
        {
            return new Response("Missing fileId.", HttpStatusCode.BadRequest);
        }

        IFormFile? file = form.Files["file"];
        if (file == null || file.Length == 0)
        {
            return new Response("No file uploaded.", HttpStatusCode.BadRequest);
        }

        string filePath = Path.Combine(_storageRoot, fileId);
        using (FileStream stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return new Response(new { FileId = fileId, Message = "File uploaded successfully." }, HttpStatusCode.OK);
    }
}
