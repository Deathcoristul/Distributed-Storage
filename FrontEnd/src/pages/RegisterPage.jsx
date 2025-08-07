import React, { useState } from 'react';
import { toast } from 'react-toastify';
import { useNavigate } from 'react-router-dom';
import { registerUser } from '../api-library';

export default function RegisterPage() {
  const [username, setUsername] = useState('');
  const [email, setEmail]       = useState('');
  const [password, setPassword] = useState('');
  const navigate = useNavigate();

  const handleRegister = async (e) => {
    e.preventDefault(); // preventing default form submit 
    try {
      const resp = await registerUser(username, email, password);
      toast.success(`${resp.data}: ${username}`);
      navigate('/login');
    } catch (err) {
      toast.error(err.response?.data || err.message);
    }
  };

  return (
    <div className='LoginRegisterPage'>
      <h2 style={{ textAlign:'center'}}>Register</h2>
      <form onSubmit={handleRegister}>
        <div>
          <label>Username:</label>
          <input 
            value={username} 
            onChange={e => setUsername(e.target.value)} 
          />
        </div>
        <div>
          <label>Email:</label>
          <input 
            value={email} 
            onChange={e => setEmail(e.target.value)} 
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
        <button type="submit" style={{ marginTop:'10px' }}>Register</button>
      </form>
    </div>
  );
}