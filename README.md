# Nexa - Modern E-Ticaret Platformu 🚀

Nexa, ASP.NET Core MVC mimarisi üzerine inşa edilmiş, modern tasarımlı ve tam kapsamlı bir e-ticaret çözümüdür. Kullanıcı dostu arayüzü ve güçlü yönetim paneli ile hem müşteriler hem de yöneticiler için uçtan uca bir alışveriş deneyimi sunar.

## ✨ Öne Çıkan Özellikler

### 🛍️ Müşteri Deneyimi
- **Dinamik Ana Sayfa:** Kategori bazlı gezinme ve carousel reklam alanları.
- **Gelişmiş Ürün Listeleme:** Kategorilere göre filtreleme ve detaylı ürün sayfaları.
- **Sepet Sistemi:** Oturum (Session) tabanlı anonim sepet ve kullanıcı bazlı sepet yönetimi.
- **Favoriler:** Beğenilen ürünleri kaydedebilme ve yönetme.
- **Güvenli Ödeme:** Simüle edilmiş güvenli ödeme ve sipariş oluşturma süreci.
- **Kullanıcı Paneli:** Sipariş geçmişi ve profil yönetimi.

### ⚙️ Yönetim Paneli (Admin Dashboard)
- **Tam CRUD Desteği:** Ürün, kategori ve marka yönetimi.
- **İstatistikler:** Satış ve stok durumlarının takibi.
- **Rol Yönetimi:** Admin ve Müşteri rolleri ile yetkilendirme.

## 🛠️ Kullanılan Teknolojiler

- **Backend:** .NET Core 8.0 (ASP.NET Core MVC)
- **ORM:** Entity Framework Core
- **Database:** Microsoft SQL Server
- **Frontend:** Vanilla JS, CSS3, HTML5 (Modern UI/UX Prensipleri)
- **Validation:** FluentValidation
- **Logging/Error Handling:** Global Exception Middleware

## 🚀 Kurulum ve Çalıştırma

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin:

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/yusufibrahimbasaran/E-Ticaret-Web-.git
   ```

2. **Veritabanını Hazırlayın:**
   `appsettings.json` dosyasındaki ConnectionString alanını kendi SQL Server bilgilerinizle güncelleyin. Ardından terminalde şu komutu çalıştırın:
   ```bash
   dotnet ef database update
   ```

3. **Projeyi Çalıştırın:**
   ```bash
   dotnet run
   ```

## 📸 Ekran Görüntüleri
*(Proje tamamlandığında buraya ekran görüntüleri eklenecektir)*

## 📄 Lisans
Bu proje [MIT](LICENSE) lisansı ile korunmaktadır.

---
**Geliştiren:** [Yusuf İbrahim Başaran](https://github.com/yusufibrahimbasaran)
