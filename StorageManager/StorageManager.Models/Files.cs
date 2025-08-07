using System.ComponentModel.DataAnnotations;

namespace StorageManager.Models;

public class Files
{
    [Key]
    public Guid FileId { get; set; }

    public required string FileName { get; set; }

    public Guid UserId { get; set; }

    public DateTime UploadedDate { get; set; }

    public DateTime LastUpdateDate { get; set; }

    public string? NodeIds { get; set; }

    public long FileSize { get; set; }

    public Guid? FolderId { get; set; }
}
