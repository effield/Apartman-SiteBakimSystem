import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import api from '../api/client';
import { createHubConnection } from '../services/signalr';

export default function RequestListPage({ user }) {
  const [pageData, setPageData] = useState(null);
  const [pageNumber, setPageNumber] = useState(1);
  const [status, setStatus] = useState('');
  const [category, setCategory] = useState('');
  const [loading, setLoading] = useState(true);
  const [liveNotice, setLiveNotice] = useState('');

  const fetchRequests = async () => {
    setLoading(true);
    try {
      const params = { pageNumber, pageSize: 5 };
      if (status) params.status = status;
      if (category) params.category = category;
      const { data } = await api.get('/maintenances', { params });
      setPageData(data);
    } catch (err) {
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchRequests();
  }, [pageNumber, status, category]);

  useEffect(() => {
    if (user?.role !== 'MANAGER') return;
    const connection = createHubConnection();

    connection.on('NewRequestCreated', (newReq) => {
      setLiveNotice(`Yeni arıza bildirimi geldi: #${newReq.id} - ${newReq.title}`);
      fetchRequests();
    });

    connection.start().catch((err) => console.error('SignalR bağlantı hatası:', err));
    return () => {
      connection.stop();
    };
  }, [user?.role]);

  return (
    <div>
      <div className="header-row">
        <h2>{user?.role === 'MANAGER' ? 'Tüm Site Arıza Kayıtları' : 'Arıza Kayıtlarım'}</h2>
        <Link to="/new" className="btn primary">+ Yeni Arıza Bildir</Link>
      </div>

      {liveNotice && <div className="alert success">{liveNotice}</div>}

      <div className="filters card">
        <select value={status} onChange={(e) => { setStatus(e.target.value); setPageNumber(1); }}>
          <option value="">Tüm Durumlar</option>
          <option value="Beklemede">Beklemede</option>
          <option value="Inceleniyor">İnceleniyor</option>
          <option value="Cozuldu">Çözüldü</option>
          <option value="IptalEdildi">İptal Edildi</option>
        </select>

        <select value={category} onChange={(e) => { setCategory(e.target.value); setPageNumber(1); }}>
          <option value="">Tüm Kategoriler</option>
          <option value="Elektrik">Elektrik</option>
          <option value="SuTesisati">Su Tesisatı</option>
          <option value="Asansor">Asansör</option>
          <option value="Isitma">Isıtma</option>
          <option value="Genel">Genel</option>
        </select>
      </div>

      {loading ? (
        <p>Yükleniyor...</p>
      ) : !pageData || pageData.items.length === 0 ? (
        <div className="card">Gösterilecek arıza kaydı bulunamadı.</div>
      ) : (
        <>
          <div className="list">
            {pageData.items.map((item) => (
              <Link to={`/requests/${item.id}`} key={item.id} className="card list-item">
                <div className="header-row">
                  <strong>#{item.id} — {item.title}</strong>
                  <span className={`badge status-${item.status}`}>{item.status}</span>
                </div>
                <p className="muted">
                  {item.blockName} {item.areaType === 'DaireIci' ? `Daire ${item.apartmentNo}` : '(Ortak Alan)'} •{' '}
                  {item.category} • Aciliyet: <b>{item.urgency}</b> • Bildiren: {item.createdByName}
                </p>
              </Link>
            ))}
          </div>

          <div className="pagination">
            <button className="btn" disabled={!pageData.hasPreviousPage} onClick={() => setPageNumber((p) => p - 1)}>
              ← Önceki
            </button>
            <span>
              Sayfa {pageData.pageNumber} / {pageData.totalPages || 1} (Toplam {pageData.totalCount} kayıt)
            </span>
            <button className="btn" disabled={!pageData.hasNextPage} onClick={() => setPageNumber((p) => p + 1)}>
              Sonraki →
            </button>
          </div>
        </>
      )}
    </div>
  );
}