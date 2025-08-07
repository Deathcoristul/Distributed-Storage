namespace StorageManager.Models;

public record UploadRequest
{
    public required string FileName { get; set; }

    public required long FileSize { get; set; }

    public Guid? FolderId { get; set; }
}
