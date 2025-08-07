
namespace StorageManager.Models;

public record NodeAssignmentResponse
{
    public required string NodeIP { get; set; }
    public required int NodePort { get; set; }
    public string? FileId { get; set; }
    public string? OriginalFileId { get; set; }
}
