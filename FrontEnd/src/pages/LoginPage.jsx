import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { toast } from 'react-toastify';
import { loginUser } from '../api-library';

export default function LoginPage({ setToken }) {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      const data = await loginUser(username, password);
      setToken(data.token, username);
      navigate('/');
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  return (
    <div className='LoginRegisterPage'>
      <h2 style={{ textAlign:'center'}}>Login</h2>
      <form onSubmit={handleLogin}>
        <div>
          <label>Username:</label>
          <input 
            value={username} 
            onChange={e => setUsername(e.target.value)}
          />
        </div>
        <div>
          <label>Password:</label>
          <input 
            type="password"
            value={password} 
            onChange={e => setPassword(e.target.value)}
          />
        </div>
        <button type="submit" style={{ marginTop:'10px' }}>Login</button>
      </form>
    </div>
  );
}