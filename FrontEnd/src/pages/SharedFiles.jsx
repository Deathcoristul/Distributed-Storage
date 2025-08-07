import React, { useState, useEffect, useCallback } from 'react';
import * as Api from '../api-library';
import { formatDate, convertBytes, GetIcon } from '../utils/utils'
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';

export default function SharedFiles({ token, setToken }) {
    const navigate = useNavigate();

    const [files, setFiles] = useState([]);
    const [sortKey, setSortKey] = useState('');
    const [sortAsc, setSortAsc] = useState(true);

    const [currentFolderId, setCurrentFolderId] = useState(null);
    const setPreviousFolders = useState([])[1];
    const [openMenuFileId, setOpenMenuFileId] = useState(null);
    const [editingFileId, setEditingFileId] = useState(null);
    const [newFileName, setNewFileName] = useState('');

    const loadFiles = useCallback(async () => {
        try {
            let data = await Api.getSharedFiles(token);
            if (currentFolderId) {
                data = await Api.getSharedFolderContent(token, currentFolderId)
            }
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
            if (file.isFolder) {
                await Api.removeFolder(token, file.fileId);
                toast.success(`Deleted folder "${file.fileName}"`);
            }
            else {
                await Api.removeFile(token, file.fileId);
                toast.success(`Deleted file "${file.fileName}"`);
            }

            setEditingFileId(null);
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
            <h2>Shared files</h2>
            {currentFolderId && (
                <button onClick={GoBack}>Back</button>
            )}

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

            {files.map((f) => (
                <div key={f.fileId}
                    onDoubleClick={() => Open(f)}
                    className='row'>
                    <img
                        width={30}
                        height={30}
                        src={GetIcon(f)}
                        alt="" />
                    <div>
                        {editingFileId === f.fileId ? (
                            <input
                                type="text"
                                value={newFileName}
                                className='renameFile'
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
                                    {f.canUpdate && (<li className='fileMenuItem'
                                        onClick={() => handleRename(f)}>
                                        Rename
                                    </li>)}
                                    <li className='fileMenuItem'
                                        onClick={() => handleDelete(f)}>
                                        Delete
                                    </li>
                                </ul>
                            </div>
                        )}
                    </div>
                </div>
            ))}

        </div>
    );
}