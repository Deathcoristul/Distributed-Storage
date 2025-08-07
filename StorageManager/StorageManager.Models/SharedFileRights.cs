using Microsoft.EntityFrameworkCore;

namespace StorageManager.Models;

[PrimaryKey(nameof(UserId), nameof(FileId))]
public class SharedFileRights
{
    public Guid UserId { get; set; }

    public Guid FileId { get; set; }

    public bool CanUpdate { get; set; }
}
