using Microsoft.EntityFrameworkCore;

namespace StorageManager.Models;

[PrimaryKey(nameof(UserId), nameof(FolderId))]
public class SharedFolderRights
{
    public Guid UserId { get; set; }

    public Guid FolderId { get; set; }

    public bool CanUpdate { get; set; }
}
