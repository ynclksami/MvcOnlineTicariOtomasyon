# 🛒 MVC Online Ticari Otomasyon

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET-MVC-512BD4?style=for-the-badge)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-Code_First-6C3483?style=for-the-badge)
![AdminLTE](https://img.shields.io/badge/AdminLTE-3.0.4-007BFF?style=for-the-badge)

## 📌 Proje Hakkında

Bu projeyi, Murat Yücedağ’ın Udemy’de yayımladığı **ASP.NET MVC5 ile Online Ticari Otomasyon** eğitimi kapsamında, dersteki örnekleri uygulayarak geliştirdim.

MVC Online Ticari Otomasyon, bir işletmenin ürün, cari, personel, satış, fatura ve kargo kayıtlarını tek bir web uygulaması üzerinden yönetmek için geliştirdiğim bir projedir. Uygulamada yönetim ekranlarının yanı sıra cariler için ayrı bir panel bulunur.

Bu projede ASP.NET MVC ile farklı iş süreçlerini aynı uygulamada bir araya getirdim. Veritabanı modelini C# sınıflarıyla oluşturdum ve veritabanı şemasındaki değişiklikleri Entity Framework migration’larıyla yönettim. Yönetim arayüzünde AdminLTE temasını kullandım.

## ✨ Proje Modülleri

| Modül | Açıklama |
| --- | --- |
| 📦 Ürün ve Kategori | Ürün ve kategori kayıtlarının yönetimi, ürün detaylarının görüntülenmesi |
| 👥 Cari Yönetimi | Cari kayıtlarının yönetimi ve ayrı cari paneli |
| 🏢 Personel ve Departman | Personel ve departman kayıtlarının yönetimi |
| 🛒 Satış ve Fatura | Satış hareketlerinin ve fatura kayıtlarının takibi |
| 🚚 Kargo | Kargo kayıtları ve takip ekranları |
| 📊 Grafik ve İstatistik | Uygulama verilerinin grafik ve istatistik ekranlarında sunulması |
| 🔐 Giriş ve Roller | Kullanıcı girişi ve rol yapısı |
| 💬 Mesaj ve Yardımcı Ekranlar | Mesajlar, yapılacaklar listesi, galeri, uyarılar ve QR kod modülü |

## 🛠️ Kullanılan Teknolojiler

- **C# ve ASP.NET MVC** ile web uygulaması
- **Entity Framework Code First** ile veri modeli ve migration yönetimi
- **Razor (`.cshtml`)** ile MVC görünümleri
- **AdminLTE 3.0.4** ile yönetim paneli arayüzü
- **HTML, CSS ve JavaScript** ile ekran tasarımı ve etkileşimler

## 🚀 Yerelde Çalıştırma

1. Repoyu klonlayın.

   ```bash
   git clone https://github.com/ynclksami/MvcOnlineTicariOtomasyon.git
   ```

2. `MvcOnlineTicariOtomasyon.sln` dosyasını Visual Studio’da açın.
3. NuGet paketlerini geri yükleyin.
4. `Web.config` dosyasındaki bağlantı dizesini kendi veritabanı ortamınıza göre düzenleyin.
5. **Package Manager Console** üzerinden `Update-Database` komutunu çalıştırın.
6. Projeyi `Ctrl + F5` ile başlatın.
