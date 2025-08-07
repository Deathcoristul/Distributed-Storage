using StorageManager.Contexts;
using StorageManager.Models;
using StorageManager.Models.Helpers;
using System.Net;
using System.Net.Http.Headers;

namespace StorageManager.Services;

public class FileService : IFileService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly StorageDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly ILogger<FileService> _logger;

    public FileService(IServiceScopeFactory scopeFactory, StorageDbContext context, ILogger<FileService> logger)
    {
        _scopeFactory = scopeFactory;
        _context = context;
        _logger = logger;
        _httpClient = new HttpClient();
    }

    public List<FileResponse> GetAllFiles(Guid? userId, Guid? folderId = null)
    {
        IEnumerable<FileResponse> files = _context.Files
        .Where(f => f.UserId == userId && f.FolderId == folderId)
        .AsEnumerable()
        .Select(f =>
        {
            StarredFiles? star = _context.StarredFiles.FirstOrDefault(sf => sf.FileId == f.FileId && sf.UserId == userId);
            return new FileResponse
            {
                Star = star != null,
                FileId = f.FileId,
                FileName = f.FileName,
                FileSize = f.FileSize,
                CanUpdate = true,
                UploadedDate = f.UploadedDate,
                LastUpdateDate = f.LastUpdateDate,
            };
        });

        IEnumerable<FileResponse> folders = _context.Folders
            .Where(f => f.UserId == userId && f.ParentFolderId == folderId)
            .AsEnumerable()
            .Select(f =>
            {
                StarredFolders? star = _context.StarredFolders.FirstOrDefault(sf => sf.FolderId == f.FolderId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FolderId,
                    FileName = f.FolderName,
                    FileSize = f.FolderSize,
                    CanUpdate = true,
                    UploadedDate = f.CreateDate,
                    LastUpdateDate = f.LastUpdateDate,
                    IsFolder = true
                };
            });

        return [.. files, .. folders];
    }

    public List<FileResponse> GetFolders(Guid userId, Guid? folderId)
    {
        return [.. _context.Folders
            .Where(f => f.UserId == userId && f.ParentFolderId == folderId)
            .AsEnumerable()
            .Select(f =>
            {
                StarredFolders? star = _context.StarredFolders.FirstOrDefault(sf => sf.FolderId == f.FolderId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FolderId,
                    FileName = f.FolderName,
                    FileSize = f.FolderSize,
                    CanUpdate = true,
                    UploadedDate = f.CreateDate,
                    LastUpdateDate = f.LastUpdateDate,
                    IsFolder = true
                };
            })];
    }

    public List<FileResponse> GetAllStarredFiles(Guid userId)
    {
        IEnumerable<FileResponse> files = _context.StarredFiles.Where(s => s.UserId == userId).AsEnumerable()
            .Select(f =>
            {
                Files file = _context.Files.First(innerF => innerF.FileId == f.FileId);
                SharedFileRights? shared = _context.SharedFileRights.FirstOrDefault(sf => sf.FileId == f.FileId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = true,
                    FileId = f.FileId,
                    FileName = file.FileName,
                    FileSize = file.FileSize,
                    CanUpdate = file.UserId == userId || (shared != null && shared.CanUpdate),
                    UploadedDate = file.UploadedDate,
                    LastUpdateDate = file.LastUpdateDate,
                };
            });

        IEnumerable<FileResponse> folders = _context.StarredFolders
            .Where(f => f.UserId == userId)
            .AsEnumerable()
            .Select(f =>
            {
                Folders folder = _context.Folders.First(innerF => innerF.FolderId == f.FolderId);
                SharedFolderRights? shared = _context.SharedFolderRights.FirstOrDefault(sf => sf.FolderId == f.FolderId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = true,
                    FileId = f.FolderId,
                    FileName = folder.FolderName,
                    FileSize = folder.FolderSize,
                    CanUpdate = folder.UserId == userId || (shared != null && shared.CanUpdate),
                    UploadedDate = folder.CreateDate,
                    LastUpdateDate = folder.LastUpdateDate,
                    IsFolder = true
                };
            });

        return [.. files, .. folders];
    }

    public List<FileResponse> GetAllSharedFiles(Guid userId)
    {
        IEnumerable<FileResponse> files = _context.SharedFileRights.Where(s => s.UserId == userId).AsEnumerable()
            .Select(f =>
            {
                Files file = _context.Files.First(innerF => innerF.FileId == f.FileId);
                StarredFiles? star = _context.StarredFiles.FirstOrDefault(sf => sf.FileId == f.FileId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FileId,
                    FileName = file.FileName,
                    FileSize = file.FileSize,
                    CanUpdate = f.CanUpdate,
                    UploadedDate = file.UploadedDate,
                    LastUpdateDate = file.LastUpdateDate,
                };
            });

        IEnumerable<FileResponse> folders = _context.SharedFolderRights
            .Where(f => f.UserId == userId)
            .AsEnumerable()
            .Select(f =>
            {
                Folders folder = _context.Folders.First(innerF => innerF.FolderId == f.FolderId);
                StarredFolders? star = _context.StarredFolders.FirstOrDefault(sf => sf.FolderId == f.FolderId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FolderId,
                    FileName = folder.FolderName,
                    FileSize = folder.FolderSize,
                    CanUpdate = f.CanUpdate,
                    UploadedDate = folder.CreateDate,
                    LastUpdateDate = folder.LastUpdateDate,
                    IsFolder = true
                };
            });

        return [.. files, .. folders];
    }

    public List<FileResponse> GetAllSharedFolderContent(Guid userId, Guid folderId)
    {
        bool canUpdate = CanUpdate(userId, folderId);

        IEnumerable<FileResponse> files = _context.Files.Where(f => f.FolderId == folderId).AsEnumerable()
            .Select(f =>
            {
                StarredFiles? star = _context.StarredFiles.FirstOrDefault(sf => sf.FileId == f.FileId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FileId,
                    FileName = f.FileName,
                    FileSize = f.FileSize,
                    CanUpdate = canUpdate,
                    UploadedDate = f.UploadedDate,
                    LastUpdateDate = f.LastUpdateDate,
                };
            });

        IEnumerable<FileResponse> folders = _context.Folders
            .Where(f => f.ParentFolderId == folderId)
            .AsEnumerable()
            .Select(f =>
            {
                StarredFolders? star = _context.StarredFolders.FirstOrDefault(sf => sf.FolderId == f.FolderId && sf.UserId == userId);
                return new FileResponse
                {
                    Star = star != null,
                    FileId = f.FolderId,
                    FileName = f.FolderName,
                    FileSize = f.FolderSize,
                    CanUpdate = canUpdate,
                    UploadedDate = f.CreateDate,
                    LastUpdateDate = f.LastUpdateDate,
                    IsFolder = true
                };
            });

        return [.. files, .. folders];
    }

    private bool CanUpdate(Guid userId, Guid folderId)
    {
        SharedFolderRights? right = _context.SharedFolderRights
            .FirstOrDefault(s => s.FolderId == folderId && s.UserId == userId);

        if (right == null)
        {
            Folders? folder = _context.Folders.FirstOrDefault(f => f.FolderId == folderId);
            if(folder != null && folder.ParentFolderId != null)
            {
                return CanUpdate(userId, (Guid)folder.ParentFolderId);
            }

            return false;
        }
        
        return right.CanUpdate;
    }

    public StorageNode? SelectNodeForUpload()
    {
        List<StorageNode> aliveNodes = [.. _context.StorageNodes.Where(n => n.IsAlive)];
        if (aliveNodes.Count == 0)
            return null;

        int index = new Random().Next(aliveNodes.Count);
        return aliveNodes[index];
    }

    public void RegisterFile(string fileId, string fileName, long fileSize, Guid? folderId, string nodeId, Guid userId, string token)
    {
        Files metadata = new Files
        {
            FileId = Guid.Parse(fileId),
            FileName = fileName,
            FileSize = fileSize,
            FolderId = folderId,
            UserId = userId,
            UploadedDate = DateTime.Now,
            LastUpdateDate = DateTime.Now,
            NodeIds = nodeId
        };
        _context.Files.Add(metadata);
        _context.SaveChanges();
        _context.Folders.ToList().ForEach(folder =>
        {
            RestoreFolderSize(folder.FolderId);
        });

        Task.Run(() => EnsureReplication(metadata, token));
    }

    // We assure file replication until REPLICATION_FACTOR 
    public async void EnsureReplication(Files fileMetadata, string token)
    {
        Thread.Sleep(5000);

        //we will use scope factory to create a scope to get the context, using _context in a Task will crash
        using IServiceScope scope = _scopeFactory.CreateScope();
        StorageDbContext context = scope.ServiceProvider.GetRequiredService<StorageDbContext>();

        if (fileMetadata.NodeIds == null)
        {
            return;
        }

        while (fileMetadata.NodeIds.Split(',').Length < Utils.REPLICATION_FACTOR)
        {
            StorageNode? candidate = context.StorageNodes
                .Where(n => n.IsAlive && !fileMetadata.NodeIds.Contains(n.NodeId))
                .FirstOrDefault();

            if (candidate == null)
                break;

            string sourceNodeId = fileMetadata.NodeIds.Split(',').First();
            StorageNode? sourceNode = context.StorageNodes.FirstOrDefault(n => n.NodeId == sourceNodeId);
            if (sourceNode == null)
            {
                break;
            }

            string replicateUrl = $"http://{sourceNode.IPAddress}:{sourceNode.Port}/storage/replicate" +
                               $"?fileId={fileMetadata.FileId}&targetIp={candidate.IPAddress}&targetPort={candidate.Port}";

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                HttpResponseMessage response = await _httpClient.PostAsync(replicateUrl, null);
                if (response.IsSuccessStatusCode)
                {
                    fileMetadata.NodeIds += ',' + candidate.NodeId;
                    context.Files.Update(fileMetadata);
                    _logger.LogInformation("Node {node} added {fileId} successfully.", candidate.NodeId, fileMetadata.FileId);
                    await context.SaveChangesAsync();
                }
            }
            catch
            {
                _logger.LogError("Replication problems in node {node}!", candidate.NodeId);
            }
        }
    }

    public Response InitiateDownload(Guid FileId)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == FileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        if (string.IsNullOrEmpty(fileMeta.NodeIds))
        {
            return new Response("No alive node has the file.", HttpStatusCode.ServiceUnavailable);
        }

        List<StorageNode> aliveNodes = [.. fileMeta.NodeIds.Split(',')
            .Select(GetNodeById)
            .Where(n => n != null && n.IsAlive)];

        if (aliveNodes.Count == 0)
        {
            return new Response("No alive node has the file.", HttpStatusCode.ServiceUnavailable);
        }

        StorageNode node = aliveNodes[0];

        NodeAssignmentResponse response = new NodeAssignmentResponse
        {
            NodeIP = node.IPAddress,
            NodePort = node.Port,
        };

        return new Response(response, HttpStatusCode.OK);
    }

    private StorageNode? GetNodeById(string nodeId)
    {
        return _context.StorageNodes.FirstOrDefault(n => n.NodeId == nodeId);
    }

    public Response InitiateUpload(UploadRequest uploadReq, Guid userId, string token)
    {
        StorageNode? node = SelectNodeForUpload();
        if (node == null)
        {
            return new Response("No storage nodes available.", HttpStatusCode.ServiceUnavailable);
        }

        string fileId = Guid.NewGuid().ToString();

        RegisterFile(fileId, uploadReq.FileName, uploadReq.FileSize, uploadReq.FolderId, node.NodeId, userId, token);

        NodeAssignmentResponse response = new NodeAssignmentResponse
        {
            NodeIP = node.IPAddress,
            NodePort = node.Port,
            FileId = fileId
        };

        return new Response(response, HttpStatusCode.OK);
    }

    public Response CreateFolder(Guid userId, FolderRequest req)
    {
        Folders? folders = _context.Folders
            .FirstOrDefault(f => f.UserId == userId && f.FolderName == req.FolderName);

        if (folders != null)
            req.FolderName += "_Copy";

        Folders metadata = new Folders
        {
            FolderId = Guid.NewGuid(),
            FolderName = req.FolderName,
            UserId = userId,
            ParentFolderId = req.FolderId,
            CreateDate = DateTime.Now,
            LastUpdateDate = DateTime.Now,
        };
        _context.Folders.Add(metadata);
        _context.SaveChanges();

        return new Response("The folder has been created!", HttpStatusCode.OK);
    }

    public Response Rename(Guid fileId, string fileName)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        fileMeta.FileName = fileName;
        fileMeta.LastUpdateDate = DateTime.UtcNow;
        _context.Files.Update(fileMeta);
        _context.SaveChanges();
        return new Response("The file has been renamed!", HttpStatusCode.OK);
    }

    public Response RenameFolder(Guid folderId, string folderName)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
            return new Response("Folder not found.", HttpStatusCode.NotFound);

        folderMeta.FolderName = folderName;
        folderMeta.LastUpdateDate = DateTime.UtcNow;
        _context.Folders.Update(folderMeta);
        _context.SaveChanges();
        return new Response("The folder has been renamed!", HttpStatusCode.OK);
    }

    public Response MoveFileToFolder(Guid fileId, Guid? folderId)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        string folderName = "root";

        if (folderId.HasValue)
        {
            Folders? folderMeta = _context.Folders
                .FirstOrDefault(f => f.FolderId == folderId);

            if (folderMeta == null)
                return new Response("Folder not found.", HttpStatusCode.NotFound);

            folderName = folderMeta.FolderName;
        }

        fileMeta.FolderId = folderId;
        _context.Files.Update(fileMeta);
        _context.SaveChanges();
        _context.Folders.ToList().ForEach(folder =>
        {
            RestoreFolderSize(folder.FolderId);
        });
        return new Response($"The file has been moved to folder {folderName}!", HttpStatusCode.OK);
    }

    public Response MoveFolderToFolder(Guid folderId, Guid? parentFolderId)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
            return new Response("Folder not found.", HttpStatusCode.NotFound);

        string folderName = "root";
        if (parentFolderId.HasValue)
        {
            Folders? parentFolderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == parentFolderId);

            if (parentFolderMeta == null)
                return new Response("Folder not found.", HttpStatusCode.NotFound);

            folderName = parentFolderMeta.FolderName;
        }

        folderMeta.ParentFolderId = parentFolderId;
        _context.Folders.Update(folderMeta);
        _context.SaveChanges();
        _context.Folders.ToList().ForEach(folder =>
        {
            RestoreFolderSize(folder.FolderId);
        });
        return new Response($"The folder has been moved to folder {folderName}!", HttpStatusCode.OK);
    }

    public Response CopyFileToFolder(Guid userId, Guid fileId, Guid? folderId, string token)
    {
        StorageNode? node = SelectNodeForUpload();
        if (node == null)
        {
            return new Response("No storage nodes available.", HttpStatusCode.ServiceUnavailable);
        }
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        if (folderId.HasValue)
        {
            Folders? folderMeta = _context.Folders
                .FirstOrDefault(f => f.FolderId == folderId);

            if (folderMeta == null)
                return new Response("Folder not found.", HttpStatusCode.NotFound);
        }

        string newFileId = Guid.NewGuid().ToString();
        string fileName = fileMeta.FileName;

        if (fileMeta.FolderId == folderId)
        {
            fileName = "Copy of " + fileName;
        }

        RegisterFile(newFileId, fileName, fileMeta.FileSize, folderId, node.NodeId, userId, token);

        NodeAssignmentResponse response = new NodeAssignmentResponse
        {
            NodeIP = node.IPAddress,
            NodePort = node.Port,
            FileId = newFileId,
            OriginalFileId = fileId.ToString(),
        };

        return new Response(response, HttpStatusCode.OK);
    }

    public Response CopyFolderToFolder(Guid userId, Guid folderId, Guid? parentFolderId, string token)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
            return new Response("Folder not found.", HttpStatusCode.NotFound);

        if (parentFolderId.HasValue)
        {
            Folders? parentFolderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == parentFolderId);

            if (parentFolderMeta == null)
                return new Response("Folder not found.", HttpStatusCode.NotFound);
        }

        Guid newFolderId = Guid.NewGuid();

        string folderName = folderMeta.FolderName;
        if (folderMeta.ParentFolderId == parentFolderId)
        {
            folderName += "_Copy";
        }
        Folders metadata = new Folders
        {
            FolderId = newFolderId,
            FolderName = folderName,
            UserId = userId,
            ParentFolderId = parentFolderId,
            CreateDate = DateTime.Now,
            LastUpdateDate = DateTime.Now,
        };
        _context.Folders.Add(metadata);
        _context.SaveChanges();

        List<object> responses = [.. _context.Files.Where(f => f.FolderId == folderId).ToList().Select(f =>
        {
            return CopyFileToFolder(userId, f.FileId, newFolderId, token).Data;
        })];

        foreach (Folders? folder in _context.Folders.Where(f => f.ParentFolderId == folderId).ToList())
        {
            Response result = CopyFolderToFolder(userId, folder.FolderId, newFolderId, token);
            if (result.Data is IEnumerable<object> list)
            {
                responses.AddRange(list);
            }
        }

        _context.Folders.ToList().ForEach(folder =>
        {
            RestoreFolderSize(folder.FolderId);
        });

        return new Response(responses, HttpStatusCode.OK);
    }

    public Response Delete(Guid fileId, string token)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        if (_context.SharedFileRights.Where(f => f.FileId == fileId).Any())
        {
            _context.SharedFileRights.RemoveRange(_context.SharedFileRights.Where(f => f.FileId == fileId));
            _context.SaveChanges();
        }

        if (_context.StarredFiles.Where(f => f.FileId == fileId).Any())
        {
            _context.StarredFiles.RemoveRange(_context.StarredFiles.Where(f => f.FileId == fileId));
            _context.SaveChanges();
        }
        string? nodes = fileMeta.NodeIds;
        _context.Files.Remove(fileMeta);
        _context.SaveChanges();

        if (!string.IsNullOrEmpty(nodes))
        {
            Task.Run(() => DeleteFileFromNodes(fileId, nodes, token));
        }

        _context.Folders.ToList().ForEach(folder =>
        {
            RestoreFolderSize(folder.FolderId);
        });
        return new Response("The file has been removed!", HttpStatusCode.OK);
    }

    private void DeleteFileFromNodes(Guid fileId, string? nodes, string token)
    {
        Thread.Sleep(5000);
        if (string.IsNullOrEmpty(nodes))
        {
            return;
        }

        using IServiceScope scope = _scopeFactory.CreateScope();
        StorageDbContext context = scope.ServiceProvider.GetRequiredService<StorageDbContext>();

        nodes.Split(',').ToList().ForEach(async node =>
        {
            StorageNode nodeEntity = context.StorageNodes.First(n => n.NodeId == node);

            if (nodeEntity == null)
            {
                return;
            }

            string deleteUrl = $"http://{nodeEntity.IPAddress}:{nodeEntity.Port}/storage/delete/" + fileId;

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                HttpResponseMessage response = await _httpClient.DeleteAsync(deleteUrl);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("Node {node} deleted {fileId} successfully.", node, fileId);
                }
                else
                {
                    _logger.LogError("There was a problem in deleting file from node {node}.", node);
                }
            }
            catch
            {
                _logger.LogError("There was a problem in deleting file from node {node}.", node);
            }
        });
    }

    public Response DeleteFolder(Guid folderId, string token)
    {
        Folders? folderMeta = _context.Folders
        .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
            return new Response("Folder not found.", HttpStatusCode.NotFound);

        List<Files> files = [.. _context.Files.Where(f => f.FolderId == folderId)];

        foreach (Files file in files)
        {
            Delete(file.FileId, token);
        }

        List<Folders> subfolders = [.. _context.Folders.Where(f => f.ParentFolderId == folderId)];

        foreach (Folders sub in subfolders)
        {
            DeleteFolder(sub.FolderId, token);
        }

        if (_context.SharedFolderRights.Where(f => f.FolderId == folderId).Any())
        {
            _context.SharedFolderRights.RemoveRange(_context.SharedFolderRights.Where(f => f.FolderId == folderId));
            _context.SaveChanges();
        }

        if (_context.StarredFolders.Where(f => f.FolderId == folderId).Any())
        {
            _context.StarredFolders.RemoveRange(_context.StarredFolders.Where(f => f.FolderId == folderId));
            _context.SaveChanges();
        }

        _context.Folders.Remove(folderMeta);
        _context.SaveChanges();

        List<Folders> allFolders = [.. _context.Folders];
        foreach (Folders f in allFolders)
            RestoreFolderSize(f.FolderId);

        return new Response("The folder has been removed!", HttpStatusCode.OK);
    }

    public Response GrantAccess(GrantAccessRequest grantReq, Guid userId)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == grantReq.FileId);

        if (fileMeta == null)
            return new Response("File not found.", HttpStatusCode.NotFound);

        grantReq.Emails.ForEach(email =>
        {
            User? existingUser = _context.Users
            .FirstOrDefault(u => u.Email == email && u.Id != userId);

            if (existingUser == null)
            {
                return;
            }
            SharedFileRights? sharred = _context.SharedFileRights.FirstOrDefault(f => f.FileId == grantReq.FileId && f.UserId == userId);
            if (sharred == null)
            {
                SharedFileRights sharedFile = new SharedFileRights()
                {
                    FileId = grantReq.FileId,
                    UserId = existingUser.Id,
                    CanUpdate = grantReq.CanEdit
                };

                _context.SharedFileRights.Add(sharedFile);
            }
            else
            {
                sharred.CanUpdate = grantReq.CanEdit;
                _context.SharedFileRights.Update(sharred);
            }
            _context.SaveChanges();
        });

        return new Response("", HttpStatusCode.OK);
    }

    public Response GrantAccessFolder(GrantAccessRequest grantReq, Guid userId)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == grantReq.FolderId);

        if (folderMeta == null)
            return new Response("Folder not found.", HttpStatusCode.NotFound);

        grantReq.Emails.ForEach(email =>
        {
            User? existingUser = _context.Users
            .FirstOrDefault(u => u.Email == email && u.Id != userId);

            if (existingUser == null)
            {
                return;
            }
            SharedFolderRights? shared = _context.SharedFolderRights.FirstOrDefault(f => f.FolderId == grantReq.FolderId && f.UserId == userId);
            if (shared == null)
            {
                SharedFolderRights sharedFile = new SharedFolderRights()
                {
                    FolderId = grantReq.FolderId,
                    UserId = existingUser.Id,
                    CanUpdate = grantReq.CanEdit
                };

                _context.SharedFolderRights.Add(sharedFile);
            }
            else
            {
                shared.CanUpdate = grantReq.CanEdit;
                _context.SharedFolderRights.Update(shared);
            }
            _context.SaveChanges();
        });

        return new Response("", HttpStatusCode.OK);
    }

    public Response StarFile(Guid fileId, Guid userId)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
        {
            return new Response("File not found.", HttpStatusCode.NotFound);
        }
        StarredFiles? starFile = _context.StarredFiles.FirstOrDefault(f => f.FileId == fileId && f.UserId == userId);

        if (starFile == null)
        {
            starFile = new StarredFiles
            {
                UserId = userId,
                FileId = fileId,
            };
            _context.StarredFiles.Add(starFile);
        }
        else
        {
            _context.StarredFiles.Remove(starFile);
        }
        _context.SaveChanges();
        return new Response("", HttpStatusCode.OK);
    }

    public Response StarFolder(Guid folderId, Guid userId)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
        {
            return new Response("Folder not found.", HttpStatusCode.NotFound);
        }
        StarredFolders? starFile = _context.StarredFolders.FirstOrDefault(f => f.FolderId == folderId && f.UserId == userId);

        if (starFile == null)
        {
            starFile = new StarredFolders
            {
                UserId = userId,
                FolderId = folderId,
            };
            _context.StarredFolders.Add(starFile);
        }
        else
        {
            _context.StarredFolders.Remove(starFile);
        }
        _context.SaveChanges();
        return new Response("", HttpStatusCode.OK);
    }

    public Response RemoveAccess(Guid userId, Guid fileId)
    {
        Files? fileMeta = _context.Files
            .FirstOrDefault(f => f.FileId == fileId);

        if (fileMeta == null)
        {
            return new Response("File not found.", HttpStatusCode.NotFound);
        }
        SharedFileRights? shared = _context.SharedFileRights.FirstOrDefault(f => f.FileId == fileId && f.UserId == userId);
        if (shared != null)
        {
            _context.SharedFileRights.Remove(shared);
            _context.SaveChanges();
        }
        return new Response("", HttpStatusCode.OK);
    }

    public Response RemoveAccessFolder(Guid userId, Guid folderId)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
        {
            return new Response("Folder not found.", HttpStatusCode.NotFound);
        }
        SharedFolderRights? shared = _context.SharedFolderRights.FirstOrDefault(f => f.FolderId == folderId && f.UserId == userId);
        if (shared != null)
        {
            _context.SharedFolderRights.Remove(shared);
            _context.SaveChanges();
        }
        return new Response("", HttpStatusCode.OK);
    }

    private void RestoreFolderSize(Guid? folderId)
    {
        Folders? folderMeta = _context.Folders
            .FirstOrDefault(f => f.FolderId == folderId);

        if (folderMeta == null)
        {
            return;
        }
        long fileSize = _context.Files
            .Where(f => f.FolderId == folderId).Sum(f => f.FileSize);

        List<Folders> subfolders = [.. _context.Folders.Where(f => f.ParentFolderId == folderId)];

        subfolders.ForEach(subfolder =>
        {
            RestoreFolderSize(subfolder.FolderId);
        });

        fileSize += _context.Folders
            .Where(f => f.ParentFolderId == folderId).Sum(f => f.FolderSize);

        folderMeta.FolderSize = fileSize;

        _context.SaveChanges();
    }
}