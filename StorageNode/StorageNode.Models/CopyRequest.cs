namespace StorageNode.Models
{
    public class CopyRequest
    {
        public required string FileId { get; set; }
        public required string OriginalFileId { get; set; }
    }
}
