using System.ComponentModel.DataAnnotations;

namespace StorageManager.Models;

public class StorageNode
{
    [Key]
    public required string NodeId { get; set; } 
    public required string IPAddress { get; set; }
    public int Port { get; set; }
    public bool IsAlive { get; set; } = true;
}
