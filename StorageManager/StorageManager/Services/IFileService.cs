using StorageManager.Models;
using StorageManager.Models.Helpers;

namespace StorageManager.Services;

public interface IFileService
{
    List<FileResponse> GetAllFiles(Guid? userId, Guid? folderId = null);
    List<FileResponse> GetAllSharedFiles(Guid userId);
    List<FileResponse> GetAllStarredFiles(Guid userId);
    List<FileResponse> GetFolders(Guid userId, Guid? folderId);
    Response InitiateDownload(Guid FileId);
    Response InitiateUpload(UploadRequest uploadReq, Guid userId, string token);
    Response Rename(Guid fileId, string fileName);
    Response Delete(Guid fileId, string token);
    Response GrantAccess(GrantAccessRequest grantReq, Guid userId);   
    Response StarFile(Guid fileId, Guid userId);
    Response RemoveAccess(Guid userId, Guid fileId);
    Response RenameFolder(Guid folderId, string folderName);
    Response RemoveAccessFolder(Guid userId, Guid folderId);
    Response StarFolder(Guid folderId, Guid userId);
    Response GrantAccessFolder(GrantAccessRequest grantReq, Guid userId);
    Response CreateFolder(Guid userId, FolderRequest req);
    Response DeleteFolder(Guid folderId, string token);
    Response MoveFileToFolder(Guid fileId, Guid? folderId);
    Response MoveFolderToFolder(Guid folderId, Guid? parentFolderId);
    Response CopyFileToFolder(Guid userId, Guid fileId, Guid? folderId, string token);
    Response CopyFolderToFolder(Guid userId, Guid folderId, Guid? parentFolderId, string token);
    List<FileResponse> GetAllSharedFolderContent(Guid userId, Guid folderId);
}
