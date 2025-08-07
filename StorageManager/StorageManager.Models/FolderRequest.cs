namespace StorageManager.Models;

public class FolderRequest
{
    public required string FolderName { get; set; }

    public Guid? FolderId { get; set; }
}
