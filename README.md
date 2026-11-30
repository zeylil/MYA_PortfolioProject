# MYA_PortfolioProject
ASP.NET Core MVC (.NET 9), Entity Framework Core ve SQL Server ile geliştirdiğim kişisel portfolyo sitesi. Yönetim panelinden projelerimi, profil bilgilerimi ve iletişim formundan gelen mesajları yönetebiliyorum.
# Kişisel Portfolyo ve Yönetim Paneli

Bu proje, eğitimimi, deneyimlerimi, yeteneklerimi ve çalışmalarımı sergilemek
için geliştirdiğim bir kişisel portfolyo uygulamasıdır. Portfolyo içeriğini
kodda değişiklik yapmadan güncelleyebilmek için bir yönetim paneli de geliştirdim.

## Ziyaretçi Tarafı

- Hakkımda, eğitim, deneyim, yetenek ve sertifika bölümleri
- Kategoriye göre filtrelenebilen proje kartları
- CV indirme ve sosyal medya bağlantıları
- Mesajları veritabanına kaydeden iletişim formu

## Yönetim Paneli

- Proje ve mesaj istatistiklerini özetleyen gösterge paneli
- Projeleri, kategorileri, eğitimleri, deneyimleri, yetenekleri ve sertifikaları yönetme
- Proje kapak görsellerini yükleme
- Gelen mesajları arama, filtreleme ve okundu durumuna göre takip etme
- İletişim bilgilerini, sosyal medya bağlantılarını ve site ayarlarını güncelleme
- Profil fotoğrafını ve CV dosyasını yönetme

## Teknik Yapı

Ziyaretçi sayfasındaki bölümleri View Component'lerle oluşturdum.
Yönetim panelini ASP.NET Core MVC'nin Areas yapısıyla ayrı bir alanda
düzenledim. SQL Server veritabanını Entity Framework Core ile bağladım;
veritabanı şemasını Code First ve migration'larla yönettim.

Bu projede ilişkisel veri modelleme, form doğrulama, dosya yükleme
ve yönetici girişi konularını uygulamalı olarak çalıştım.

## Kullandığım Teknolojiler

- C# ve ASP.NET Core MVC (.NET 9)
- Entity Framework Core 9, LINQ ve SQL Server
- Razor, HTML, CSS, Bootstrap ve JavaScript
