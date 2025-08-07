using Microsoft.EntityFrameworkCore;

namespace StorageManager.Models;

[PrimaryKey(nameof(UserId), nameof(FileId))]
public class StarredFiles
{
    public Guid UserId { get; set; }

    public Guid FileId { get; set; }
}
