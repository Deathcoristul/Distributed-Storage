namespace StorageManager.Models;

public record GrantAccessRequest
{
    public required List<string> Emails { get; set; }
    public Guid FileId { get; set; }
    public bool CanEdit { get; set; }
    public Guid FolderId { get; set; }
}
