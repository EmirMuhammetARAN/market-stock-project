# 🛒 Product Management - Inventory & Stock Management System

Product Management, küçük ve orta ölçekli işletmeler için tasarlanmış profesyonel bir stok yönetim çözümüdür. Stok seviyelerini, maliyetleri, son kullanma tarihlerini ve ürün görsellerini gerçek zamanlı olarak takip etmenizi sağlar.

## 🚀 Öne Çıkan Özellikler
* **Dinamik Dashboard:** Toplam stok durumu, kritik seviyedeki ürünler ve son kullanma tarihi yaklaşan (15 gün uyarısı) ürünler için gerçek zamanlı özet ekranı.
* **Gelişmiş Filtreleme:** Güçlü arama motoru ile ürünleri isme, markaya veya kategoriye göre kolayca listeleyin.
* **Rol Bazlı Erişim Kontrolü (RBAC):**
  * **ADMIN:** Ürün ekleme, güncelleme ve silme (CRUD) işlemlerine tam erişim.
  * **USER:** Yalnızca stok takibi ve filtreleme için salt okunur (read-only) erişim.
* **Görsel Yönetimi:** Ürün görsellerinin yüksek performansla saklanması ve işlenmesi.
* **Akıllı Uyarı Sistemi:** Düşük stok veya yaklaşan son kullanma tarihleri (GG-AA-YYYY formatında) için otomatik görsel uyarılar.
* **Modern Kullanıcı Arayüzü:** Razor Pages ve Bootstrap ile geliştirilmiş, temiz, duyarlı (responsive) ve kurumsal kimliğe uygun tasarım.

## 🛠️ Teknoloji Yığını (Tech Stack)
* **Backend:** C#, .NET 10, ASP.NET Core, Entity Framework Core (EF Core)
* **Frontend:** ASP.NET Core Razor Pages, Bootstrap 5, Bootstrap Icons
* **Veritabanı:** Microsoft SQL Server (veya LocalDB)
* **Kimlik Doğrulama:** ASP.NET Core Identity (Role-Based Authorization)
* **Paket Yöneticisi:** NuGet

## 📦 Kurulum ve Çalıştırma

**1. Projeyi Klonlayın:**
```sh
git clone https://github.com/KULLANICI_ADINIZ/ProductManagement.git
cd ProductManagement
```

**2. Veritabanı Yapılandırması:**
Projenin kök dizinindeki veya ana proje klasöründeki `appsettings.json` dosyasını açın ve `ConnectionStrings` ayarını kendi yerel veritabanınıza (örneğin SQL Server LocalDB) göre düzenleyin:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ProductManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

**3. Veritabanını (Migration) Oluşturun:**
Visual Studio'da "Package Manager Console" (PMC) üzerinden veya terminalden aşağıdaki komutları çalıştırarak veritabanı tablolarını oluşturun:
```sh
dotnet ef database update
```
*(Eğer PMC kullanıyorsanız sadece `Update-Database` yazmanız yeterlidir.)*

**4. Uygulamayı Başlatın:**
Uygulamayı Visual Studio üzerinden `F5` (veya `Ctrl+F5`) ile çalıştırabilir ya da terminalden aşağıdaki komutu kullanabilirsiniz:
```sh
dotnet run
```

## 🔐 Varsayılan Kullanıcı Bilgileri
*(Eğer projenizde seed data (başlangıç verisi) olarak eklediyseniz)*
* **Admin:** admin@localhost.com / Admin123!
* **Kullanıcı:** user@localhost.com / User123!
