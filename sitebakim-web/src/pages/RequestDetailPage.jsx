import { useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import api from '../api/client';
import { createHubConnection } from '../services/signalr';

export default function RequestDetailPage({ user }) {
  const { id } = useParams();
  const [detail, setDetail] = useState(null);
  const [message, setMessage] = useState('');
  const [newStatus, setNewStatus] = useState('');
  const [error, setError] = useState('');
  const [connected, setConnected] = useState(false);

  useEffect(() => {
    api.get(`/maintenances/${id}`)
      .then(({ data }) => {
        setDetail(data);
        setNewStatus(data.status);
      })
      .catch((err) => setError(err.response?.data?.message || 'Kayıt yüklenemedi veya erişim yetkiniz yok.'));
  }, [id]);

  useEffect(() => {
    const connection = createHubConnection();

    connection.on('ReceiveNote', (note) => {
      setDetail((prev) => {
        if (!prev || prev.notes.some((n) => n.id === note.id)) return prev;
        return { ...prev, notes: [...prev.notes, note] };
      });
    });

    connection.on('StatusChanged', (payload) => {
      setDetail((prev) => (prev ? { ...prev, status: payload.newStatus } : prev));
      setNewStatus(payload.newStatus);
    });

    connection
      .start()
      .then(() => connection.invoke('JoinRequestGroup', Number(id)))
      .then(() => setConnected(true))
      .catch((err) => console.error('SignalR hatası:', err));

    return () => {
      connection.invoke('LeaveRequestGroup', Number(id)).catch(() => {});
      connection.stop();
    };
  }, [id]);

  const handleStatusUpdate = async () => {
    setError('');
    try {
      await api.patch(`/maintenances/${id}/status`, { status: newStatus });
    } catch (err) {
      setError(err.response?.data?.detail || err.response?.data?.message || 'Durum güncellenemedi.');
    }
  };

  const handleSendNote = async (e) => {
    e.preventDefault();
    if (!message.trim()) return;
    setError('');

    try {
      const { data } = await api.post(`/maintenances/${id}/notes`, { message });
      setDetail((prev) => {
        if (!prev || prev.notes.some((n) => n.id === data.id)) return prev;
        return { ...prev, notes: [...prev.notes, data] };
      });
      setMessage('');
    } catch (err) {
      setError(err.response?.data?.detail || err.response?.data?.message || 'Mesaj gönderilemedi.');
    }
  };

  if (!detail && !error) return <p>Yükleniyor...</p>;
  if (!detail) return <div className="alert error">{error} <Link to="/">Listeye dön</Link></div>;

  const isClosed = detail.status === 'Cozuldu' || detail.status === 'IptalEdildi';

  return (
    <div>
      <Link to="/" className="muted">← Arıza Listesine Dön</Link>

      <div className="card" style={{ marginTop: 12 }}>
        <div className="header-row">
          <h2>#{detail.id} — {detail.title}</h2>
          <span className={`badge status-${detail.status}`}>{detail.status}</span>
        </div>

        <p>{detail.description}</p>
        <p className="muted">
          Konum: {detail.blockName} {detail.areaType === 'DaireIci' ? `Daire ${detail.apartmentNo}` : '(Ortak Alan)'} •
          Kategori: {detail.category} • Aciliyet: {detail.urgency} • Bildiren: {detail.createdByName}
        </p>
        <p className="muted">
          Canlı Bağlantı (SignalR): <b>{connected ? 'Bağlı ●' : 'Bağlanıyor...'}</b>
        </p>

        {user?.role === 'MANAGER' && (
          <div className="row" style={{ marginTop: 12 }}>
            <select value={newStatus} onChange={(e) => setNewStatus(e.target.value)} disabled={isClosed}>
              <option value="Beklemede">Beklemede</option>
              <option value="Inceleniyor">İnceleniyor</option>
              <option value="Cozuldu">Çözüldü</option>
              <option value="IptalEdildi">İptal Edildi</option>
            </select>
            <button type="button" className="btn primary" onClick={handleStatusUpdate} disabled={isClosed}>
              Durumu Güncelle
            </button>
          </div>
        )}
      </div>

      {error && <div className="alert error">{error}</div>}

      <div className="card">
        <h3>Canlı Yazışma & İşlem Notları ({detail.notes.length})</h3>
        <div className="notes-box">
          {detail.notes.length === 0 ? (
            <p className="muted">Henüz mesaj yok.</p>
          ) : (
            detail.notes.map((n) => (
              <div key={n.id} className="note-item">
                <div className="note-header">
                  <strong>{n.senderName}</strong>
                  <span className="muted">{new Date(n.createdAt).toLocaleString('tr-TR')}</span>
                </div>
                <p>{n.message}</p>
              </div>
            ))
          )}
        </div>

        {isClosed ? (
          <p className="muted">Bu arıza kaydı kapandığı için yeni mesaj eklenemez.</p>
        ) : (
          <form onSubmit={handleSendNote} className="row" style={{ marginTop: 12 }}>
            <input
              style={{ flex: 1 }}
              placeholder="Mesajınızı veya işlem notunuzu yazın..."
              value={message}
              onChange={(e) => setMessage(e.target.value)}
              required
            />
            <button type="submit" className="btn primary">Gönder</button>
          </form>
        )}
      </div>
    </div>
  );
}