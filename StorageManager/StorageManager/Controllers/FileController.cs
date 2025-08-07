using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorageManager.Models;
using StorageManager.Models.Helpers;
using StorageManager.Services;
using System.Security.Claims;

namespace StorageManager.Controllers;

[Route("api/[controller]")]
[ApiController]
public class FileController : ControllerBase
{
    private readonly IFileService _service;
    public FileController(IFileService service)
    {
        _service = service;
    }

    [Authorize]
    [HttpGet("files")]
    public IActionResult GetFiles(Guid? FolderId = null)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        List<FileResponse> files = _service.GetAllFiles(userId, FolderId);
        return Ok(files);
    }

    [Authorize]
    [HttpGet("folders")]
    public IActionResult GetFolders(Guid? FolderId = null)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        List<FileResponse> files = _service.GetFolders(userId, FolderId);
        return Ok(files);
    }

    [Authorize]
    [HttpGet("shared")]
    public IActionResult GetSharedFiles()
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        List<FileResponse> files = _service.GetAllSharedFiles(userId);
        return Ok(files);
    }

    [Authorize]
    [HttpGet("sharedFolder/{FolderId}")]
    public IActionResult GetSharedFolderContent(Guid FolderId)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        List<FileResponse> files = _service.GetAllSharedFolderContent(userId, FolderId);
        return Ok(files);
    }

    [Authorize]
    [HttpGet("starred")]
    public IActionResult GetStarredFiles()
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        List<FileResponse> files = _service.GetAllStarredFiles(userId);
        return Ok(files);
    }

    [Authorize]
    [HttpPut("move-file/{FileId}")]
    public IActionResult MoveFile(Guid FileId, [FromBody] TargetFolder folder)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.MoveFileToFolder(FileId, folder.FolderId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("move-folder/{FolderId}")]
    public IActionResult MoveFolder(Guid FolderId, [FromBody] TargetFolder folder)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.MoveFolderToFolder(FolderId, folder.FolderId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("copy-file/{FileId}")]
    public IActionResult CopyFile(Guid FileId, [FromBody] TargetFolder folder)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.CopyFileToFolder(userId, FileId, folder.FolderId, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("copy-folder/{FolderId}")]
    public IActionResult CopyFolder(Guid FolderId, [FromBody] TargetFolder folder)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.CopyFolderToFolder(userId, FolderId, folder.FolderId, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPost("grant-access")]
    public IActionResult GrantAccess([FromBody] GrantAccessRequest grantReq)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.GrantAccess(grantReq, userId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPost("grant-access-folder")]
    public IActionResult GrantAccessFolder([FromBody] GrantAccessRequest grantReq)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.GrantAccessFolder(grantReq, userId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpDelete("remove-access/{FileId}")]
    public IActionResult RemoveAccess(Guid FileId)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.RemoveAccess(userId, FileId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpDelete("remove-access-folder/{FolderId}")]
    public IActionResult RemoveAccessFolder(Guid FolderId)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.RemoveAccessFolder(userId, FolderId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("star/{FileId}")]
    public IActionResult Star(Guid FileId)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.StarFile(FileId, userId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("starFolder/{FolderId}")]
    public IActionResult StarFolder(Guid FolderId)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.StarFolder(FolderId, userId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPost("initiate-upload")]
    public IActionResult InitiateUpload([FromBody] UploadRequest uploadReq)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.InitiateUpload(uploadReq, userId, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPost("create-folder")]
    public IActionResult CreateFolder([FromBody] FolderRequest request)
    {
        Claim? userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim == null)
        {
            return Unauthorized("Missing userId claim");
        }

        Guid userId = Guid.Parse(userIdClaim.Value);
        Response response = _service.CreateFolder(userId, request);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpGet("initiate-download/{FileId}")]
    public IActionResult InitiateDownload(Guid FileId)
    {
        Response response = _service.InitiateDownload(FileId);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("rename/{FileId}")]
    public IActionResult Rename(Guid FileId, [FromBody] RenameRequest req)
    {
        Response response = _service.Rename(FileId, req.FileName);

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpPut("rename-folder/{FolderId}")]
    public IActionResult RenameFolder(Guid FolderId, [FromBody] FolderRequest req)
    {
        Response response = _service.RenameFolder(FolderId, req.FolderName);

        return StatusCode((int)response.StatusCode, response.Data);
    }


    [Authorize]
    [HttpDelete("{FileId}")]
    public IActionResult Delete(Guid FileId)
    {
        Response response = _service.Delete(FileId, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }

    [Authorize]
    [HttpDelete("folder/{FolderId}")]
    public IActionResult DeleteFolder(Guid FolderId)
    {
        Response response = _service.DeleteFolder(FolderId, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }
}

