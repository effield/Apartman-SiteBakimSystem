import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../api/client';

export default function AuthPage({ onLogin }) {
  const [isRegister, setIsRegister] = useState(false);
  const [fullName, setFullName] = useState('');
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [blockName, setBlockName] = useState('A Blok');
  const [apartmentNo, setApartmentNo] = useState(1);
  const [error, setError] = useState('');
  const [info, setInfo] = useState('');
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setInfo('');

    try {
      if (isRegister) {
        await api.post('/auth/register', {
          fullName,
          email,
          password,
          blockName,
          apartmentNo: Number(apartmentNo),
        });
        setInfo('Kayıt başarılı! Şimdi e-posta ve parolanızla giriş yapabilirsiniz.');
        setIsRegister(false);
        setPassword('');
      } else {
        const { data } = await api.post('/auth/login', { email, password });
        localStorage.setItem('token', data.token);
        localStorage.setItem('user', JSON.stringify(data));
        onLogin(data);
        navigate('/');
      }
    } catch (err) {
      setError(err.response?.data?.message || err.response?.data?.detail || 'İşlem sırasında hata oluştu.');
    }
  };

  return (
    <div className="card auth-card">
      <h2>{isRegister ? 'Site Sakini Kayıt' : 'Sisteme Giriş'}</h2>
      {error && <div className="alert error">{error}</div>}
      {info && <div className="alert success">{info}</div>}

      <form onSubmit={handleSubmit} className="form">
        {isRegister && (
          <>
            <label>
              Ad Soyad
              <input value={fullName} onChange={(e) => setFullName(e.target.value)} required />
            </label>
            <div className="row">
              <label>
                Blok
                <input value={blockName} onChange={(e) => setBlockName(e.target.value)} required />
              </label>
              <label>
                Daire No
                <input type="number" min="1" max="200" value={apartmentNo} onChange={(e) => setApartmentNo(e.target.value)} required />
              </label>
            </div>
          </>
        )}

        <label>
          E-posta
          <input type="email" value={email} onChange={(e) => setEmail(e.target.value)} required />
        </label>

        <label>
          Parola
          <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} required minLength={6} />
        </label>

        <button type="submit" className="btn primary">
          {isRegister ? 'Kayıt Ol' : 'Giriş Yap'}
        </button>
      </form>

      <p className="muted center">
        {isRegister ? 'Zaten hesabınız var mı?' : 'Site sakini hesabınız yok mu?'}{' '}
        <button type="button" className="link-btn" onClick={() => { setIsRegister(!isRegister); setError(''); }}>
          {isRegister ? 'Giriş Yap' : 'Kayıt Ol'}
        </button>
      </p>
    </div>
  );
}