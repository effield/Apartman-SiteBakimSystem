import { useState } from 'react';
import { BrowserRouter, Link, Navigate, Route, Routes } from 'react-router-dom';
import AuthPage from './pages/AuthPage';
import RequestListPage from './pages/RequestListPage';
import NewRequestPage from './pages/NewRequestPage';
import RequestDetailPage from './pages/RequestDetailPage';

export default function App() {
  const [user, setUser] = useState(() => {
    const saved = localStorage.getItem('user');
    return saved ? JSON.parse(saved) : null;
  });

  const handleLogout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    setUser(null);
  };

  return (
    <BrowserRouter>
      <header className="navbar">
        <div className="container nav-inner">
          <Link to="/" className="brand">SiteBakım Arıza Takip</Link>
          {user && (
            <div className="nav-user">
              <span>{user.fullName} ({user.role})</span>
              <button className="btn" onClick={handleLogout}>Çıkış</button>
            </div>
          )}
        </div>
      </header>

      <main className="container">
        <Routes>
          <Route path="/login" element={user ? <Navigate to="/" /> : <AuthPage onLogin={setUser} />} />
          <Route path="/" element={user ? <RequestListPage user={user} /> : <Navigate to="/login" />} />
          <Route path="/new" element={user ? <NewRequestPage user={user} /> : <Navigate to="/login" />} />
          <Route path="/requests/:id" element={user ? <RequestDetailPage user={user} /> : <Navigate to="/login" />} />
          <Route path="*" element={<Navigate to="/" />} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}