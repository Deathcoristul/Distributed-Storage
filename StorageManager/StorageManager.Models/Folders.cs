using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StorageManager.Models
{
    public class Folders
    {
        [Key]
        public Guid FolderId { get; set; }

        public required string FolderName { get; set; }

        public Guid UserId { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime LastUpdateDate { get; set; }

        public Guid? ParentFolderId { get; set; }

        public long FolderSize { get; set; }
    }
}
