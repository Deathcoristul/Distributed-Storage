import React, { useState } from 'react';
import { BrowserRouter as Router, Routes, Route, Link, Outlet, Navigate, } from 'react-router-dom';
import { ToastContainer } from 'react-toastify';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import MainView from './pages/MainView';
import Details from './pages/Details';
import SharedFiles from './pages/SharedFiles';
import StarredFiles from './pages/StarredFiles';

function App() {
  const [token, setToken] = useState(localStorage.getItem('token') || '');
  const [username, setUsername] = useState(localStorage.getItem('username') || '');

  const handleSetToken = (newToken, newUsername) => {
    setToken(newToken);
    setUsername(newUsername);
    localStorage.setItem('token', newToken);
    localStorage.setItem('username', newUsername);
  };

  const handleLogout = () => {
    setToken('');
    localStorage.removeItem('token');
  };

  return (
    <Router>
      <nav>
        {token ? (<div className='navSection'>
          <Link to="/">My files</Link> <Link to="/starred">Favorite files</Link> <Link to="/shared">Shared files</Link>
        </div>) : (<div/>)}

        {token ? (
          <div className='navSection'>
            <Link to="/details">{username}</Link>
            <button onClick={handleLogout}>Logout</button>
          </div>
        ) : (
          <div className='navSection'>
            <Link to="/login">Login</Link>
            <Link to="/register">Register</Link>
          </div>
        )}
      </nav>
      <div>
        <ToastContainer />
      </div>
      <Routes>
        {/* protected routes */}
        <Route element={token ? <Outlet /> : <Navigate to="/login" />}>
          <Route path="/" element={<MainView token={token} setToken={setToken} />} />
          <Route path="/shared" element={<SharedFiles token={token} setToken={setToken} />} />
          <Route path="/starred" element={<StarredFiles token={token} setToken={setToken} />} />
          <Route path="/details" element={<Details token={token} username={username} setUsername={setUsername} />} />
        </Route>
        {/* public routes */}
        <Route path="/login" element={<LoginPage setToken={handleSetToken} />} />
        <Route path="/register" element={<RegisterPage />} />
        {/* redirects another route to login*/}
        <Route path="*" element={<Navigate to="/login" />} />
      </Routes>
    </Router>
  );
}

export default App;