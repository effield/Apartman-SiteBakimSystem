# SiteBakım — Apartman ve Site Arıza & Bakım Takip Sistemi

Site sakinlerinin daire içi veya ortak alanlardaki arızaları bildirdiği, site yönetiminin süreci takip edip güncellediği ve tarafların SignalR üzerinden anlık haberleştiği Full-Stack Web API projesidir.

---

## Sistem Tasarımı ve Analiz

### 1. Entity (Varlıklar ve 1-N İlişki)
* **Ana Kayıt (1) — `MaintenanceRequest` (`maintenance_requests`):**
  * `Id`, `Title` (Başlık), `Description` (Açıklama), `BlockName` (Blok adı, ör. A Blok), `ApartmentNo` (Daire numarası), `AreaType` (`DaireIci` / `OrtakAlan`), `Category` (`Elektrik`, `SuTesisati`, `Asansor`, `Isitma`, `Genel`), `Urgency` (`Normal` / `Acil`), `Status`, `CreatedByUserId`, `CreatedAt`.
* **Alt Kayıt (N) — `MaintenanceNote` (`maintenance_notes`):**
  * `Id`, `MaintenanceRequestId` (FK), `SenderUserId` (FK), `Message`, `CreatedAt`. Bir arıza kaydının altında zamanla biriken sakin–yönetim yazışmalarını ve işlem notlarını tutar (`1-N` ilişki, `Cascade` silme).
* **Kimlik Varlıkları — `User` & `Role`:**
  * Kullanıcı bilgileri, BCrypt parola özeti (`PasswordHash`), blok/daire bilgisi ve rol ilişkisi (`Restrict` silme).

### 2. Role (Roller ve Veri Sahipliği)
* **`RESIDENT` (Site Sakini):** Sisteme kayıt olur ve yeni arıza talebi oluşturur. `ClaimTypes.NameIdentifier` üzerinden uygulanan veri sahipliği (IDOR) korumasıyla yalnızca **kendi açtığı** arızaları listeleyebilir, detayına erişebilir ve mesaj yazabilir. Başka bir sakinin kaydına erişim denemesinde `404 Not Found` döner.
* **`MANAGER` (Site Yöneticisi):** Sitedeki tüm arızaları sayfalı ve filtreli (`status`, `category`) olarak görüntüler, tüm arızaların durumunu `PATCH /api/maintenances/{id}/status` ucuyla güncelleyebilir (`[Authorize(Roles = "MANAGER")]`) ve her kayda işlem notu ekleyebilir.

### 3. State (Durum Akışı)
* Bir arıza kaydı açıldığında varsayılan olarak **`Beklemede`** durumunda başlar.
* Durum akışı: `Beklemede` → `Inceleniyor` → `Cozuldu` veya `IptalEdildi`.
* Yönetici `Beklemede` durumundaki bir kayda ilk kez mesaj/not yazdığında durum otomatik olarak `Inceleniyor` aşamasına geçer.
* **Engellenen geçiş:** `Cozuldu` veya `IptalEdildi` olarak kapanmış bir kaydın durumu tekrar değiştirilemez.

### 4. Validation ve Business Rules (Doğrulama ve İş Kuralları)
* **Girdi Doğrulama (FluentValidation):**
  1. `Title` boş olamaz ve 5–150 karakter, `Description` 10–1500 karakter arasında olmalıdır.
  2. `BlockName` boş olamaz ve en fazla 20 karakter olmalıdır.
  3. `AreaType` yalnızca `DaireIci` veya `OrtakAlan`; `Category` yalnızca `Elektrik`, `SuTesisati`, `Asansor`, `Isitma`, `Genel`; `Urgency` yalnızca `Normal` veya `Acil` olabilir.
  4. Koşullu kural: `AreaType == "DaireIci"` seçildiyse `ApartmentNo` 1 ile 200 arasında olmak zorundadır (`OrtakAlan` ise 0 atanır).
* **Servis Katmanı İş Kuralları (`400 BadRequest` — `BusinessRuleException`):**
  1. Kapanmış (`Cozuldu` veya `IptalEdildi`) bir arıza kaydının durumu değiştirilmek istenirse işlem reddedilir ve `400 BadRequest` (`ProblemDetails`) döner.
  2. Kapanmış bir arıza kaydına yeni mesaj/not eklenmeye çalışılırsa işlem reddedilir ve `400 BadRequest` döner.

### 5. Event (SignalR Gerçek Zamanlı Olaylar)
* **Hub Adresi:** `/hubs/maintenances` (JWT token `?access_token=` parametresiyle doğrulanır).
* **Oda (Group) Mantığı:**
  * `MANAGER` rolündeki kullanıcılar bağlandığında otomatik olarak `managers` odasına alınır.
  * Kullanıcı bir arıza detay sayfasına girdiğinde `JoinRequestGroup(requestId)` çağırarak `request-{id}` odasına katılır (sakinler için sahiplik/IDOR denetimi yapılır).
* **Canlı Olaylar:**
  * `NewRequestCreated`: Yeni arıza açıldığında `managers` odasına yayınlanır.
  * `ReceiveNote`: Yeni mesaj eklendiğinde `request-{id}` odasına yayınlanır.
  * `StatusChanged`: Arıza durumu değiştiğinde `request-{id}` odasına yayınlanır.

---

## Teknoloji Yığını
* **Backend:** .NET 10 Web API, EF Core (Npgsql), PostgreSQL 16, Scalar (`/scalar`), FluentValidation, Serilog, BCrypt, JWT Bearer, SignalR, Özel Middleware (`GlobalExceptionMiddleware`, `RequestTimingMiddleware`).
* **Frontend:** React + Vite, React Router, Axios (JWT Interceptor), `@microsoft/signalr`, Nginx.
* **Dağıtım:** Docker & Docker Compose.

---

## Docker Compose ile Çalıştırma

Proje kök dizininde tek komutla PostgreSQL, API ve React (Nginx) servislerinin tamamı ayağa kalkar:

```bash
docker compose up --build
```

Servisler başladığında:
* **Web Arayüzü (React / Nginx):** `http://localhost:3000`
* **API & Scalar Dokümantasyonu:** `http://localhost:5000/scalar`

### Hazır Test Hesabı (Seed Data)
* **Yönetici E-posta:** `yonetici@sitebakim.com`
* **Parola:** `Yonetici123!`
* *(Site sakini hesapları arayüzdeki "Kayıt Ol" ekranından oluşturulabilir.)*
