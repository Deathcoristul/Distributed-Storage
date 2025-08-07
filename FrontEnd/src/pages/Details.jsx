import React, { useState } from 'react';
import { toast } from 'react-toastify';
import { useNavigate } from 'react-router-dom';
import { updateUser } from '../api-library';

export default function Details({ token, username, setUsername }) {
    const [newUsername, setNewUsername] = useState(username);
    const [oldEmail, setOldEmail] = useState('');
    const [newEmail, setNewEmail] = useState('');
    const [oldPassword, setOldPassword] = useState('');
    const [newPassword, setNewPassword] = useState('');
    const navigate = useNavigate();
    const handleUpdate = async () => {
        try {
            if(newUsername.length === 0){
                toast.error("The username can't be empty!");
                return;
            }
            if(oldPassword && !newPassword){
                toast.error("Set a new password if you want to change it!");
                return;
            }
            if(oldEmail && !newEmail){
                toast.error("Set a new email if you want to change it!");
                return;
            }
            let resp = await updateUser(token, newUsername, oldEmail, newEmail, oldPassword, newPassword);
            if(resp.status === 200){
                toast.success(resp.data);
                setUsername(newUsername);
                localStorage.setItem('username', newUsername);
                navigate('/');
            }
            else{
                toast.error(resp.data);
            }
        } catch (err) {
            toast.error(err.response?.data || err.message);
        }
    };
    return (
        <div className='filePage'>
            <h2 style={{ textAlign:'center'}}>My Profile</h2>

            <div style={{ marginBottom: '1rem' }}>
                <label style={{ display: 'block', marginBottom: '0.5rem' }}>Username:</label>
                <input
                    type="text"
                    value={newUsername}
                    onChange={(e) => setNewUsername(e.target.value)}
                    style={{ width: '100%' }}
                />
            </div>

            <div style={{ marginBottom: '1rem' }}>
                <label style={{ display: 'block', marginBottom: '0.5rem' }}>Old Email:</label>
                <input
                    type="email"
                    value={oldEmail}
                    onChange={(e) => setOldEmail(e.target.value)}
                    style={{ width: '100%' }}
                    placeholder="Enter your old email address if you want to change it"
                />
            </div>

            <div style={{ marginBottom: '1rem' }}>
                <label style={{ display: 'block', marginBottom: '0.5rem' }}>New Email:</label>
                <input
                    type="email"
                    value={newEmail}
                    onChange={(e) => setNewEmail(e.target.value)}
                    style={{ width: '100%' }}
                />
            </div>

            <div style={{ marginBottom: '1rem' }}>
                <label style={{ display: 'block', marginBottom: '0.5rem' }}>Old Password:</label>
                <input
                    type="password"
                    value={oldPassword}
                    onChange={(e) => setOldPassword(e.target.value)}
                    style={{ width: '100%' }}
                    placeholder="Enter your old email address if you want to change it"
                />
            </div>

            <div style={{ marginBottom: '1rem' }}>
                <label style={{ display: 'block', marginBottom: '0.5rem' }}>New Password:</label>
                <input
                    type="password"
                    value={newPassword}
                    onChange={(e) => setNewPassword(e.target.value)}
                    style={{ width: '100%' }}
                    placeholder="Enter new password"
                />
            </div>

            <button onClick={handleUpdate} style={{ padding: '0.5rem 1rem' }}>
                Update Profile
            </button>
        </div>
    );
}