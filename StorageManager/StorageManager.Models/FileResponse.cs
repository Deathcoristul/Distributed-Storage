namespace StorageManager.Models;

public record FileResponse
{
    public Guid FileId { get; set; }

    public required string FileName { get; set; }

    public Guid UserId { get; set; }

    public DateTime UploadedDate { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public bool CanUpdate { get; set; }

    public bool Star { get; set; }
    public long FileSize { get; set; }

    public bool IsFolder { get; set; } = false;
}
