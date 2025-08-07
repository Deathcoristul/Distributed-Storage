using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StorageNode.Models;
using StorageNode.Models.Helpers;
using StorageNode.Services;
using System.Net;

namespace StorageNode.Controllers;
[ApiController]
[Route("[controller]")]
public class StorageController : ControllerBase
{
    private readonly IStorageService _service;

    public StorageController(IStorageService service)
    {
        _service = service;
    }

    [HttpGet("heartbeat")]
    public IActionResult Heartbeat()
    {
        return Ok("I'm alive!");
    }

    [Authorize]
    [HttpPost("upload")]
    public async Task<IActionResult> Upload()
    {
        try
        {
            Response response = await _service.Upload(Request);
            return StatusCode((int)response.StatusCode, response.Data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [Authorize]
    [HttpPost("copy")]
    public IActionResult Copy(CopyRequest request)
    {
        try
        {
            Response response = _service.Copy(request.FileId, request.OriginalFileId);
            return StatusCode((int)response.StatusCode, response.Data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [Authorize]
    [HttpGet("download/{fileId}")]
    public IActionResult Download(string fileId)
    {
        Response response = _service.Download(fileId);
        if (response.StatusCode != HttpStatusCode.OK)
        {
            return StatusCode((int)response.StatusCode, response.Data);
        }

        return File((byte[])response.Data, "application/octet-stream", fileId);
    }

    [Authorize]
    [HttpDelete("delete/{fileId}")]
    public IActionResult Delete(string fileId)
    {
        try
        {
            Response response = _service.Delete(fileId);
            return StatusCode((int)response.StatusCode, response.Data);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [Authorize]
    [HttpPost("replicate")]
    public async Task<IActionResult> Replicate(string fileId, string targetIp, int targetPort = 8080)
    {
        Response response = await _service.Replicate(fileId, targetIp, targetPort, Request.Headers.Authorization.ToString().Replace("Bearer ", ""));

        return StatusCode((int)response.StatusCode, response.Data);
    }
}