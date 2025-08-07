import axios from 'axios';

const MANAGER_BASE_URL = process.env.REACT_APP_MANAGER_BASE_URL;

export async function registerUser(username, email, password) {
  const response = await axios.post(`${MANAGER_BASE_URL}/api/Uac/register`, {
    username, email, password
  });
  return response;
}

export async function updateUser(token, username, oldEmail, newEmail, oldPassword, newPassword) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/Uac/profile`, {
    username, oldEmail, newEmail, oldPassword, newPassword
  }, { headers: { Authorization: `Bearer ${token}` } });
  return response;
}

export async function loginUser(username, password) {
  // POST /uac/login
  const response = await axios.post(`${MANAGER_BASE_URL}/api/Uac/login`, {
    username, password
  });
  return response.data;
}

export async function getFiles(token, folderId = null) {
  let url = `${MANAGER_BASE_URL}/api/File/files`;
  if (folderId) {
    url += `?FolderId=${folderId}`
  }
  const response = await axios.get(url, {
    headers: { Authorization: `Bearer ${token}` }
  });
  return response.data;
}

export async function getFolders(token, folderId = null) {
  let url = `${MANAGER_BASE_URL}/api/File/folders`;
  if (folderId) {
    url += `?FolderId=${folderId}`
  }
  const response = await axios.get(url, {
    headers: { Authorization: `Bearer ${token}` }
  });
  return response.data;
}

export async function getSharedFiles(token) {
  const response = await axios.get(`${MANAGER_BASE_URL}/api/File/shared`, {
    headers: { Authorization: `Bearer ${token}` }
  });
  return response.data;
}

export async function getSharedFolderContent(token, folderId) {
  const response = await axios.get(`${MANAGER_BASE_URL}/api/File/sharedFolder/${folderId}`, {
    headers: { Authorization: `Bearer ${token}` }
  });
  return response.data;
}

export async function getStarredFiles(token) {
  const response = await axios.get(`${MANAGER_BASE_URL}/api/File/starred`, {
    headers: { Authorization: `Bearer ${token}` }
  });
  return response.data;
}

export async function initiateUpload(token, fileName, fileSize, folderId = null) {
  const response = await axios.post(`${MANAGER_BASE_URL}/api/File/initiate-upload`,
    { fileName, fileSize, folderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );
  return response.data;
}

export async function createFolder(token, folderName, folderId = null) {
  const response = await axios.post(`${MANAGER_BASE_URL}/api/File/create-folder`,
    { folderName, folderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );
  return response.data;
}

export async function uploadFileToNode(nodeIP, nodePort, file, fileId, token) {
  const uploadUrl = `http://${nodeIP}:${nodePort}/Storage/upload`;
  const formData = new FormData();
  formData.append('file', file);
  formData.append("fileId", fileId);
  const response = await axios.post(uploadUrl, formData, {
    headers: {
      Authorization: `Bearer ${token}`,
      'Content-Type': 'multipart/form-data'
    }
  });
  return response.data;
}

export async function initiateDownload(token, fileId) {
  const response = await axios.get(`${MANAGER_BASE_URL}/api/File/initiate-download/${fileId}`,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function downloadFileFromNode({ token, nodeIp, nodePort, fileId, fileName }) {
  const url = `http://${nodeIp}:${nodePort}/storage/download/${fileId}`;
  const response = await axios.get(url,
    { headers: { Authorization: `Bearer ${token}` }, responseType: 'blob' }
  );

  const urlBlob = window.URL.createObjectURL(new Blob([response.data]));
  const link = document.createElement('a');
  link.href = urlBlob;
  link.setAttribute('download', fileName);
  document.body.appendChild(link);
  link.click();
  link.remove();
}

export async function rename(token, fileId, fileName) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/rename/${fileId}`,
    { fileName },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function renameFolder(token, folderId, folderName) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/rename-folder/${folderId}`,
    { folderName },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function deleteFile(token, fileId) {
  const response = await axios.delete(`${MANAGER_BASE_URL}/api/File/${fileId}`,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function deleteFolder(token, folderId) {
  const response = await axios.delete(`${MANAGER_BASE_URL}/api/File/folder/${folderId}`,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function removeFile(token, fileId) {
  const response = await axios.delete(`${MANAGER_BASE_URL}/api/File/remove-access/${fileId}`,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function removeFolder(token, folderId) {
  const response = await axios.delete(`${MANAGER_BASE_URL}/api/File/remove-access-folder/${folderId}`,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function toggleFavorite(token, fileId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/star/${fileId}`,
    null,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function toggleFavoriteFolder(token, folderId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/starFolder/${folderId}`,
    null,
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function grantAccess(token, fileId, emails, canEdit) {
  const response = await axios.post(`${MANAGER_BASE_URL}/api/File/grant-access`,
    { emails, fileId, canEdit },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function grantAccessFolder(token, folderId, emails, canEdit) {
  const response = await axios.post(`${MANAGER_BASE_URL}/api/File/grant-access-folder`,
    { emails, folderId, canEdit },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function moveFileToFolder(token, fileId, folderId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/move-file/${fileId}`,
    { folderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function moveFolderToFolder(token, folderId, parentFolderId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/move-folder/${folderId}`,
    { FolderId: parentFolderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function copyFileToFolder(token, fileId, folderId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/copy-file/${fileId}`,
    { folderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function copyFolderToFolder(token, folderId, parentFolderId) {
  const response = await axios.put(`${MANAGER_BASE_URL}/api/File/copy-folder/${folderId}`,
    { FolderId: parentFolderId },
    { headers: { Authorization: `Bearer ${token}` } }
  );

  return response.data;
}

export async function copyFileToNode(nodeIP, nodePort, fileId, originalFileId, token) {
  const uploadUrl = `http://${nodeIP}:${nodePort}/Storage/copy`;
  const response = await axios.post(uploadUrl, { FileId: fileId, OriginalFileId: originalFileId }, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  });
  return response.data;
}