# SporSalonuTakip

Spor salonları için üye, antrenör, paket, giriş-çıkış ve ödeme takip uygulaması.

YMH 219 Nesne Tabanlı Programlama dersi dönem projesi.

## Özellikler

- Üye ve antrenör ekleme, güncelleme, silme ve listeleme
- Süre ve ücret bilgili üyelik paketi tanımlama
- Günlük giriş-çıkış kayıtlarını takip etme
- Ödeme alma ve kalan borç hesaplama
- Ödeme listesini PDF olarak kaydetme
- Yapay zekâ asistanı ile uygulama içi soru-yanıt
- Hatalı işlemlerde anlaşılır uyarı mesajları

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
| :--- | :--- |
| C#, .NET 10, WinForms | Masaüstü uygulaması |
| DevExpress WinForms 26.2 | Arayüz bileşenleri ve PDF çıktısı |
| Entity Framework Core, SQLite | Yerel veritabanı (`sporsalonu.db`) |
| Google Gemini API | Yapay zekâ asistanı |

## Proje Yapısı

| Klasör | Görevi |
| :--- | :--- |
| `Core/` | Temel varlık sınıfları (`BaseEntity`, `Uye`, `Antrenor`, `UyelikPaketi`, `Odeme`, `GirisKaydi`) |
| `Data/` | Veritabanı bağlantısı, repository ve örnek veriler |
| `Services/` | İş kuralları, PDF raporlama ve AI bağlantısı |
| `Views/` | Uygulama ekranları |

## Nesne Tabanlı Programlama

- **Soyutlama ve kalıtım:** Varlık sınıfları `BaseEntity` sınıfından türer.
- **Generic yapı:** `GenericRepository<T>` ile ortak CRUD işlemleri tek sınıfta toplanır.
- **Kapsülleme:** API anahtarı `GeminiAiAsistanServisi` içinde gizli tutulur.
- **Hata yönetimi:** Veritabanı ve API işlemleri `try/catch` ile korunur.

## Çalıştırma

1. `SporSalonuTakip.slnx` dosyasını Visual Studio 2026 ile açın.
2. Projeyi derleyip çalıştırın (`F5`).
3. Veritabanı ve örnek kayıtlar ilk açılışta otomatik oluşur.

*Gereksinimler: .NET 10 Windows SDK ve DevExpress WinForms kurulu olmalıdır.*

## Yapay Zekâ Anahtarı

Gemini API anahtarı kodda ve bu depoda yer almaz; yerel ortam ayarlarından okunur. Anahtar girilmeden de diğer tüm modüller çalışır.

## Not

Proje yapay zekâ desteğiyle geliştirilmiş, tüm kodlar incelenip test edilmiştir.
