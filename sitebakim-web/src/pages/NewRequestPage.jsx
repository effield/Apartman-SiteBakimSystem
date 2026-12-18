import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../api/client';

export default function NewRequestPage({ user }) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [blockName, setBlockName] = useState(user?.blockName && user.blockName !== 'Yönetim' ? user.blockName : 'A Blok');
  const [areaType, setAreaType] = useState('DaireIci');
  const [apartmentNo, setApartmentNo] = useState(user?.apartmentNo || 1);
  const [category, setCategory] = useState('Genel');
  const [urgency, setUrgency] = useState('Normal');
  const [errors, setErrors] = useState([]);
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setErrors([]);

    try {
      const { data } = await api.post('/maintenances', {
        title,
        description,
        blockName,
        areaType,
        apartmentNo: areaType === 'OrtakAlan' ? 0 : Number(apartmentNo),
        category,
        urgency,
      });
      navigate(`/requests/${data.id}`);
    } catch (err) {
      const apiErrors = err.response?.data?.errors;
      if (apiErrors) {
        setErrors(Object.values(apiErrors).flat());
      } else {
        setErrors([err.response?.data?.detail || err.response?.data?.message || 'Kayıt oluşturulamadı.']);
      }
    }
  };

  return (
    <div className="card">
      <h2>Yeni Arıza Bildirimi Oluştur</h2>
      {errors.length > 0 && (
        <div className="alert error">
          {errors.map((err, i) => <div key={i}>• {err}</div>)}
        </div>
      )}

      <form onSubmit={handleSubmit} className="form">
        <label>
          Arıza Başlığı (en az 5 karakter)
          <input value={title} onChange={(e) => setTitle(e.target.value)} required />
        </label>

        <label>
          Detaylı Açıklama (en az 10 karakter)
          <textarea rows={4} value={description} onChange={(e) => setDescription(e.target.value)} required />
        </label>

        <div className="row">
          <label>
            Blok Adı
            <input value={blockName} onChange={(e) => setBlockName(e.target.value)} required />
          </label>

          <label>
            Alan Türü
            <select value={areaType} onChange={(e) => setAreaType(e.target.value)}>
              <option value="DaireIci">Daire İçi</option>
              <option value="OrtakAlan">Ortak Alan</option>
            </select>
          </label>

          {areaType === 'DaireIci' && (
            <label>
              Daire No (1-200)
              <input type="number" min="1" max="200" value={apartmentNo} onChange={(e) => setApartmentNo(e.target.value)} required />
            </label>
          )}
        </div>

        <div className="row">
          <label>
            Kategori
            <select value={category} onChange={(e) => setCategory(e.target.value)}>
              <option value="Elektrik">Elektrik</option>
              <option value="SuTesisati">Su Tesisatı</option>
              <option value="Asansor">Asansör</option>
              <option value="Isitma">Isıtma</option>
              <option value="Genel">Genel</option>
            </select>
          </label>

          <label>
            Aciliyet
            <select value={urgency} onChange={(e) => setUrgency(e.target.value)}>
              <option value="Normal">Normal</option>
              <option value="Acil">Acil</option>
            </select>
          </label>
        </div>

        <div className="row">
          <button type="submit" className="btn primary">Arızayı Gönder</button>
          <button type="button" className="btn" onClick={() => navigate('/')}>İptal</button>
        </div>
      </form>
    </div>
  );
}