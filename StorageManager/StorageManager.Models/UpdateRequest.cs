namespace StorageManager.Models;

public record UpdateRequest
{
    public required string Username { get; set; }

    public string? OldEmail { get; set; }

    public string? NewEmail { get; set; }

    public string? OldPassword { get; set; }

    public string? NewPassword { get; set; }
}
