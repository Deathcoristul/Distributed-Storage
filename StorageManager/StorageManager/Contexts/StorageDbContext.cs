using Microsoft.EntityFrameworkCore;
using StorageManager.Models;

namespace StorageManager.Contexts;

public class StorageDbContext(DbContextOptions<StorageDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }

    public DbSet<Files> Files { get; set; }

    public DbSet<Folders> Folders { get; set; }

    public DbSet<SharedFileRights> SharedFileRights { get; set; }

    public DbSet<StarredFiles> StarredFiles { get; set; }

    public DbSet<SharedFolderRights> SharedFolderRights { get; set; }

    public DbSet<StarredFolders> StarredFolders { get; set; }

    public DbSet<StorageNode> StorageNodes { get; set; }
}
