import React, { useState, useEffect, useCallback } from 'react';
import * as Api from '../api-library';
import { formatDate, validateEmail, convertBytes, GetIcon } from '../utils/utils'
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';

export default function MainView({ token, setToken }) {
  const navigate = useNavigate();

  const [files, setFiles] = useState([]);
  const [sortKey, setSortKey] = useState('');
  const [sortAsc, setSortAsc] = useState(true);

  const [openMenuFileId, setOpenMenuFileId] = useState(null);
  const [currentFolderId, setCurrentFolderId] = useState(null);
  const setPreviousFolders = useState([])[1];
  const [editingFileId, setEditingFileId] = useState(null);
  const [newFileName, setNewFileName] = useState('');

  const [shareOpen, setShareOpen] = useState(false);
  const [shareFileId, setShareFileId] = useState(null);
  const [shareFolder, setShareFolder] = useState(null);
  const [emails, setEmails] = useState([]);
  const [emailInput, setEmailInput] = useState('');
  const [canUpdate, setCanUpdate] = useState(false);

  const [moveOpen, setMoveOpen] = useState(false);
  const [copyOpen, setCopyOpen] = useState(false);
  const [moveFile, setMoveFile] = useState(null);
  const [folderTree, setFolderTree] = useState([]);
  const [moveStack, setMoveStack] = useState([]);
  const [selectedMoveFolder, setSelectedMoveFolder] = useState(null);

  const [newFolderOpen, setNewFolderOpen] = useState(false);
  const [newFolderName, setNewFolderName] = useState('');

  const loadFiles = useCallback(async () => {
    try {
      let data = await Api.getFiles(token, currentFolderId);
      if (sortKey) {
        data = sortFiles(data, sortKey, sortAsc);
      }
      setFiles(data);
    } catch (err) {
      if (err.status === 401) {
        setToken('');
        localStorage.removeItem('token');
        navigate('/login');

        return;
      }
      toast.error(err.response?.data || err.message);
    }
  }, [token, sortKey, sortAsc, currentFolderId, navigate, setToken]);

  useEffect(() => {
    if (token) {
      loadFiles();
    }
  }, [token, currentFolderId, loadFiles]);


  const sortFiles = (arr, key, asc) => {
    return [...arr].sort((a, b) => {
      let va = a[key], vb = b[key];
      if (key === 'lastUpdateDate') {
        va = new Date(va).getTime();
        vb = new Date(vb).getTime();
      }
      if (va < vb) return asc ? -1 : 1;
      if (va > vb) return asc ? 1 : -1;
      return 0;
    });
  };

  const handleFilesUpload = async (selectedFiles) => {
    for (let i = 0; i < selectedFiles.length; i++) {
      const file = selectedFiles[i];
      try {
        const initData = await Api.initiateUpload(token, file.name, file.size, currentFolderId);
        const { nodeIP, nodePort, fileId } = initData;
        await Api.uploadFileToNode(nodeIP, nodePort, file, fileId, token);
        toast.success(`"${file.name}" has been successfully uploaded!.`);
        loadFiles();
      } catch (err) {
        toast.error(err.response?.data || err.message);
      }
    }
  };

  const onFileInputChange = (e) => {
    if (e.target.files) {
      handleFilesUpload(e.target.files);
    }
  };

  const handleDragOver = (e) => {
    e.preventDefault();
    e.stopPropagation();
  };

  const handleDrop = (e) => {
    e.preventDefault();
    e.stopPropagation();
    if (e.dataTransfer.files && e.dataTransfer.files.length > 0) {
      handleFilesUpload(e.dataTransfer.files);
    }
  };

  const toggleMenu = (fileId) => {
    setOpenMenuFileId((prev) => (prev === fileId ? null : fileId));
  };

  const handleDownload = async (file) => {
    try {
      const dlInfo = await Api.initiateDownload(token, file.fileId);

      await Api.downloadFileFromNode({
        token: token,
        nodeIp: dlInfo.nodeIP,
        nodePort: dlInfo.nodePort,
        fileId: file.fileId,
        fileName: file.fileName,
      });
    } catch (err) {
      toast.error('Download error: ' + (err.response?.data || err.message));
    } finally {
      setOpenMenuFileId(null);
    }
  };

  const handleRename = (file) => {
    setEditingFileId(file.fileId);
    setNewFileName(file.fileName);
    setOpenMenuFileId(null);
  };

  const submitRename = async (file) => {
    try {
      if (file.isFolder) {
        await Api.renameFolder(token, file.fileId, newFileName);
      }
      else {
        await Api.rename(token, file.fileId, newFileName)
      }
      toast.success(`Renamed "${file.fileName}" to "${newFileName}"`);
      setEditingFileId(null);
      await loadFiles();
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const handleDelete = async (file) => {
    try {
      setEditingFileId(null);
      if (file.isFolder) {
        await Api.deleteFolder(token, file.fileId);
        toast.success(`Deleted folder "${file.fileName}"`);
      }
      else {
        await Api.deleteFile(token, file.fileId);
        toast.success(`Deleted file "${file.fileName}"`);
      }

      await loadFiles();
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };
  const handleFavorite = async (file) => {
    try {
      if (file.isFolder) {
        await Api.toggleFavoriteFolder(token, file.fileId);
      }
      else {
        await Api.toggleFavorite(token, file.fileId);
      }
      toast.success(`Favorite status changed for "${file.fileName}"`);
      await loadFiles();
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const handleShare = (file) => {
    setShareFolder(file.isFolder);
    setShareFileId(file.fileId);
    setEmails([]);
    setCanUpdate(false);
    setOpenMenuFileId(null);
    setShareOpen(true);
  };

  // Adaugă email în lista de share
  const addShareEmail = () => {
    const email = emailInput.trim();
    if (!validateEmail(email)) {
      toast.error("This email address has not a correct format!");
      setEmailInput('');
      return;
    }
    if (email && !emails.includes(email)) {
      setEmails((prev) => [...prev, email]);
    }
    setEmailInput('');
  };

  const removeShareEmail = (emailToRemove) => {
    setEmails((prev) => prev.filter(email => email !== emailToRemove));
  };


  const submitShare = async () => {
    try {
      if (shareFolder) {
        await Api.grantAccessFolder(token, shareFileId, emails, canUpdate);
      }
      else {
        await Api.grantAccess(token, shareFileId, emails, canUpdate);
      }

      toast.success("File shared successfully!");
      setShareOpen(false);
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const handleMove = async (file) => {
    try {
      let rootFolders = await Api.getFolders(token, null);
      setMoveFile(file);
      rootFolders = rootFolders.filter(f => f.fileId !== file.fileId)
      setFolderTree(rootFolders);
      setMoveStack([]);
      setOpenMenuFileId(null);
      setSelectedMoveFolder(null);
      setMoveOpen(true);
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const handleCopy = async (file) => {
    try {
      let rootFolders = await Api.getFolders(token, null);
      setMoveFile(file);
      rootFolders = rootFolders.filter(f => f.fileId !== file.fileId)
      setFolderTree(rootFolders);
      setMoveStack([]);
      setOpenMenuFileId(null);
      setSelectedMoveFolder(null);
      setCopyOpen(true);
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const navigateToFolder = async (folder) => {
    try {
      let children = await Api.getFolders(token, folder.fileId);
      children = children.filter(f => f.fileId !== moveFile.fileId)
      setMoveStack((prev) => [...prev, folder]);
      setFolderTree(children);
      setSelectedMoveFolder(folder);
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const navigateBack = async () => {
    const newStack = [...moveStack];
    newStack.pop();
    const parent = newStack[newStack.length - 1] || null;

    try {
      let folders = await Api.getFolders(token, parent?.fileId || null);
      folders = folders.filter(f => f.fileId !== moveFile.fileId)
      setFolderTree(folders);
      setMoveStack(newStack);
      setSelectedMoveFolder(parent);
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const confirmMove = async () => {
    try {
      let result;
      if (copyOpen) {
        let initData;

        if (moveFile.isFolder) {
          initData = await Api.copyFolderToFolder(token, moveFile.fileId, selectedMoveFolder?.fileId);
          for (let data of initData) {
            result = await Api.copyFileToNode(data.nodeIP, data.nodePort, data.fileId, data.originalFileId, token);
          }
          toast.success("Folder copied successfully!");
        } else {
          initData = await Api.copyFileToFolder(token, moveFile.fileId, selectedMoveFolder?.fileId);
          result = await Api.copyFileToNode(initData.nodeIP, initData.nodePort, initData.fileId, initData.originalFileId, token);
          toast.success(result.message);
        }
      }
      else if (moveOpen) {
        if (moveFile.isFolder) {
          result = await Api.moveFolderToFolder(token, moveFile.fileId, selectedMoveFolder?.fileId);
        } else {
          result = await Api.moveFileToFolder(token, moveFile.fileId, selectedMoveFolder?.fileId);
        }
        toast.success(result);
      }

      setMoveOpen(false);
      setCopyOpen(false);
      loadFiles();
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const Open = (file) => {
    if (file.isFolder) {
      OpenFolder(file);
    }
    else {
      handleDownload(file);
    }
  }

  const OpenFolder = (folder) => {
    setPreviousFolders(prevStack => {
      // clone then add
      const newStack = [...prevStack, currentFolderId];
      return newStack;
    });
    setCurrentFolderId(folder.fileId);
  };

  const GoBack = () => {
    setPreviousFolders(prevStack => {
      if (prevStack.length === 0) {
        setCurrentFolderId(null);
        return [];
      }
      const newStack = [...prevStack];
      const lastFolderId = newStack.pop();

      setCurrentFolderId(lastFolderId);
      return newStack;
    });
  }

  const handleNewFolder = () => {
    setNewFolderName('');
    setNewFolderOpen(true);
  };

  const submitNewFolder = async () => {
    if (!newFolderName.trim()) {
      toast.error('Folder name cannot be empty');
      return;
    }
    try {
      await Api.createFolder(token, newFolderName.trim(), currentFolderId);
      toast.success(`Folder "${newFolderName}" created.`);
      setNewFolderOpen(false);
      await loadFiles();
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  const cancelNewFolder = () => {
    setNewFolderOpen(false);
  };

  const onSort = (key) => {
    const isSameKey = sortKey === key;
    const newAsc = isSameKey ? !sortAsc : true;

    const sorted = sortFiles(files, sortKey, sortAsc);;

    setSortKey(key);
    setSortAsc(newAsc);
    setFiles(sorted);
  };

  return (
    <div className='filePage'>
      <h2>Your files</h2>

      <h3>Upload files</h3>
      <div style={{ marginBottom: 10 }}>
        <button onClick={() => document.getElementById('fileInput').click()}>
          Select files
        </button>
        <input
          id="fileInput"
          type="file"
          multiple
          style={{ display: 'none' }}
          onChange={onFileInputChange}
        />
      </div>

      <div
        onDragOver={handleDragOver}
        onDrop={handleDrop}
        className='uploadBox'
      >
        Drag files here for upload
      </div>

      <hr />
      <div style={{ marginBottom: 10, display: 'flex', gap: 10 }}>
        {currentFolderId && (
          <button onClick={GoBack}>Back</button>
        )}
        <button onClick={handleNewFolder}>New Folder</button>
      </div>

      <div className='header'>
        <div></div>
        <div className='headerColumn' onClick={() => onSort('fileName')}>
          Name {sortKey === 'fileName' ? (sortAsc ? '▲' : '▼') : ''}
        </div>
        <div></div>
        <div className='headerColumn' onClick={() => onSort('lastUpdateDate')}>
          Modified {sortKey === 'lastUpdateDate' ? (sortAsc ? '▲' : '▼') : ''}
        </div>
        <div className='headerColumn' onClick={() => onSort('fileSize')}>
          Size {sortKey === 'fileSize' ? (sortAsc ? '▲' : '▼') : ''}
        </div>
        <div></div>
      </div>

      {
        files.map((f) => (
          <div key={f.fileId}
            onDoubleClick={() => Open(f)}
            className='row'>
            <img
              width={30}
              height={30}
              src={GetIcon(f)}
              alt="" />
            <div style={{ 'overflowWrap': 'break-word' }}>
              {editingFileId === f.fileId ? (
                <input
                  type="text"
                  className='renameFile'
                  value={newFileName}
                  onChange={(e) => setNewFileName(e.target.value)}
                  onBlur={() => submitRename(f)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      submitRename(f);
                    } else if (e.key === 'Escape') {
                      setEditingFileId(null);
                    }
                  }}
                  autoFocus
                />
              ) : (
                <span>{f.fileName}</span>
              )}
            </div>

            <div className='starColumn' onClick={() => handleFavorite(f)}>
              {f.star ? '★' : '☆'}
            </div>

            <div>{formatDate(f.lastUpdateDate)}</div>

            <div>{convertBytes(f.fileSize)}</div>

            <div className='moreContent'>
              <button onClick={() => toggleMenu(f.fileId)}>
                More
              </button>

              {openMenuFileId === f.fileId && (
                <div className='fileMenu'>
                  <ul style={{ listStyle: 'none', margin: 0, padding: 0 }}>
                    {!f.isFolder && <li className='fileMenuItem'
                      onClick={() => handleDownload(f)}>
                      Download
                    </li>}
                    <li className='fileMenuItem'
                      onClick={() => handleRename(f)}>
                      Rename
                    </li>
                    <li className='fileMenuItem'
                      onClick={() => handleCopy(f)}>
                      Copy
                    </li>
                    <li className='fileMenuItem'
                      onClick={() => handleMove(f)}>
                      Move
                    </li>
                    <li className='fileMenuItem'
                      onClick={() => handleDelete(f)}>
                      Delete
                    </li>
                    <li className='fileMenuItem'
                      onClick={() => handleShare(f)}>
                      Share
                    </li>
                  </ul>
                </div>
              )}
            </div>
          </div>
        ))
      }
      {
        shareOpen && (
          <div className='behindPopup'>
            <div className='popup'>
              <h4>Share File</h4>
              <p>Enter email addresses to share with:</p>
              <div style={{ marginBottom: '10px' }}>
                <input
                  type="text"
                  placeholder="Enter email and press Enter"
                  value={emailInput}
                  onChange={(e) => setEmailInput(e.target.value)}
                  onKeyDown={(e) => {
                    if (e.key === 'Enter') {
                      e.preventDefault();
                      addShareEmail();
                    }
                  }}
                  style={{ width: '95%', padding: '8px' }}
                />
              </div>

              <div style={{ marginBottom: '10px', display: 'flex', flexWrap: 'wrap', gap: '5px' }}>
                {emails.map(email => (
                  <div key={email} style={{
                    background: '#007bff',
                    color: 'white',
                    padding: '4px 8px',
                    borderRadius: '4px',
                    display: 'flex',
                    alignItems: 'center'
                  }}>
                    {email}
                    <span style={{ marginLeft: '5px', cursor: 'pointer' }} onClick={() => removeShareEmail(email)}>x</span>
                  </div>
                ))}
              </div>
              <div style={{ marginBottom: '10px' }}>
                <label>
                  <input
                    type="checkbox"
                    checked={canUpdate}
                    onChange={(e) => setCanUpdate(e.target.checked)}
                  />
                  &nbsp;Can Update File
                </label>
              </div>
              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '10px' }}>
                <button onClick={() => setShareOpen(false)}>Cancel</button>
                <button onClick={submitShare}>Share</button>
              </div>
            </div>
          </div>
        )
      }
      {newFolderOpen && (
        <div className="behindPopup">
          <div className="popup" style={{ maxWidth: '200px' }}>
            <h4>Create New Folder</h4>
            <input
              type="text"
              style={{ width: '100%' }}
              value={newFolderName}
              onChange={(e) => setNewFolderName(e.target.value)}
              placeholder="Folder name"

            />
            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '10px', marginTop: '10px' }}>
              <button onClick={cancelNewFolder}>Cancel</button>
              <button onClick={submitNewFolder}>OK</button>
            </div>
          </div>
        </div>
      )}
      {
        (moveOpen || copyOpen) && (
          <div className='behindPopup'>
            <div className='popup'>
              <h4>Select Destination Folder</h4>
              <h5>
                {moveStack.length === 0
                  ? 'Root'
                  : moveStack.map((f, i) => (
                    <span key={f.fileId}>
                      {f.fileName}
                      {i < moveStack.length - 1 ? ' / ' : ''}
                    </span>
                  ))
                }
              </h5>
              {moveStack.length > 0 && (
                <button onClick={navigateBack}>Back</button>
              )}

              <ul style={{ listStyle: 'none', padding: 0 }}>
                {folderTree.map(folder => (
                  <li key={folder.fileId}
                    onClick={() => navigateToFolder(folder)}
                    className='popupFolder'
                  >
                    {folder.fileName}
                  </li>
                ))}
              </ul>

              <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '10px' }}>
                <button onClick={() => { setCopyOpen(false); setMoveOpen(false); }}>Cancel</button>
                <button onClick={confirmMove}>OK</button>
              </div>
            </div>
          </div>
        )
      }
    </div >
  );
}