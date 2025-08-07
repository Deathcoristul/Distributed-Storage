using Microsoft.EntityFrameworkCore;

namespace StorageManager.Models;

[PrimaryKey(nameof(UserId), nameof(FolderId))]
public class StarredFolders
{
    public Guid UserId { get; set; }

    public Guid FolderId { get; set; }
}
