namespace StorageManager.Models;

public record RenameRequest
{
    public required string FileName { get; set; }
}
