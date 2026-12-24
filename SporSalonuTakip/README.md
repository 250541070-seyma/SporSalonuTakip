# SporSalonuTakip

C# (.NET 10), WinForms ve DevExpress kullanılarak geliştirilmiş masaüstü spor salonu yönetim ve takip otomasyonudur. Yerel SQLite veritabanı ve **Google Gemini API** entegrasyonu ile üye, antrenör, paket, ödeme, giriş-çıkış takibi ve yapay zekâ destekli antrenman/beslenme önerileri sunar.

## Özellikler (7 Modül)
- **Özet Paneli (Dashboard):** Toplam üye, aktif paket, aylık gelir ve salon istatistiklerinin grafiklerle gösterimi.
- **Üyeler:** Üye ekleme, güncelleme, silme ve listeleme (CRUD).
- **Antrenörler:** Antrenör uzmanlık alanları ve iletişim bilgilerinin yönetimi.
- **Üyelik Paketleri:** Paket süreleri ve fiyat tanımlarının yönetimi.
- **Ödemeler:** Nakit, Kredi Kartı ve Havale/EFT tahsilat takibi + tek tıkla **PDF İndir** (`ExportToPdf`).
- **Giriş Kayıtları:** Üye salon giriş tarih ve saatlerinin kaydı.
- **AI Asistan (Gemini):** Seçilen üyenin boy, kilo ve hedef bilgilerine göre kişiselleştirilmiş antrenman programı, beslenme önerisi ve serbest soru-cevap.

## Kullanılan Teknolojiler
- **Dil / Platform:** C# / .NET 10 (Windows Forms)
- **Arayüz:** DevExpress WinForms (`WXI` teması, `AccordionControl`, `GridControl`, `ChartControl`)
- **Veritabanı / ORM:** SQLite & Entity Framework Core
- **Yapay Zekâ:** Google Gemini API (`gemini-3.5-flash-lite`)
- **Sürüm Kontrolü:** Git & GitHub

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   ```bash
   git clone [https://github.com/250541070-seyma/SporSalonuTakip.git](https://github.com/250541070-seyma/SporSalonuTakip.git)
