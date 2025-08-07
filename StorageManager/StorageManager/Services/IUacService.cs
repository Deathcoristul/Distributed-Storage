using StorageManager.Models;
using StorageManager.Models.Helpers;

namespace StorageManager.Services;

public interface IUacService
{
    Response Login(LoginRequest request);
    Response Register(RegisterRequest request);
    Response Update(Guid userId, UpdateRequest request);
}
