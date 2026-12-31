# SporSalonuTakip

Spor salonları için üye, antrenör, üyelik paketi, giriş-çıkış ve ödeme/borç süreçlerini tek masaüstü arayüzde yöneten uygulama.  
**Fırat Üniversitesi — YMH 219 Nesne Tabanlı Programlama Dönem Projesi (Şeyma Nur Katar — 250541070)**

## Özellikler

- **Özet Paneli (Dashboard):** Tek `AccordionTabbedShell` ana kabuğu üzerinden tüm modüllere erişim ve özet göstergeler
- **Üye ve Antrenör Yönetimi:** Ekleme, listeleme, güncelleme, silme, aktiflik durumu ve üye–antrenör / üye–paket ilişkilendirme
- **Üyelik Paketleri (`PaketlerView.cs`):** Süre (gün), ücret, açıklama ve aktiflik bilgili paket tanımlama
- **Giriş–Çıkış Kayıtları:** Üyelerin salon ziyaretlerinin tarih damgasıyla kaydı
- **Ödeme ve Borç Takibi:** Nakit, Kredi Kartı ve Havale/EFT tahsilatları; otomatik **Paket Tutarı** ve **Kalan Borç** hesabı
- **PDF Rapor Çıktısı:** Ödeme hareketlerinin tek tıkla PDF tablosu (`Odemeler_Raporu_*.pdf`) olarak dışa aktarılması
- **Yapay Zeka Asistanı:** Google Gemini REST API üzerinden yönetici sorularına uygulama içi yanıt desteği

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
| :--- | :--- |
| C# / .NET (`net10.0-windows`), WinForms | Masaüstü uygulama çatısı ve OOP altyapısı (Visual Studio 2026) |
| DevExpress WinForms (`v26.2.3.0`) | `AccordionTabbedShell`, `GridControl`, `XtraMessageBox` ve PDF dışa aktarım *(değerlendirme sürümü)* |
| SQLite (`sporsalonu.db`) + Entity Framework Core | Yerel ilişkisel veritabanı, `DbContext`, `.Include()` / `.ThenInclude()` sorguları |
| Google Gemini REST API | `GeminiAiAsistanServisi.cs` ile `x-goog-api-key` başlığı üzerinden HTTPS istekleri |

## Katmanlı Yapı ve OOP

| Klasör | İçerik |
| :--- | :--- |
| `Core/` | `BaseEntity` ve varlık sınıfları (`UyelikPaketi`, `Uye`, `Antrenor`, `Odeme`, `GirisKaydi`) |
| `Data/` | `SporSalonuDbContext.cs`, `GenericRepository.cs`, `SeedData.cs` |
| `Services/` | `UyeServisi.cs`, `OdemeServisi.cs`, `RaporServisi.cs`, `GeminiAiAsistanServisi.cs` |
| `Views/` | `AccordionTabbedShell` ana formu, `PaketlerView.cs` ve diğer modül görünümleri |

- **Soyutlama ve Kalıtım:** `UyelikPaketi`, `Uye`, `Antrenor`, `Odeme` ve `GirisKaydi` sınıfları soyut `BaseEntity` sınıfından türer (`Id`, `OlusturulmaTarihi`).
- **Generic Yapı ve Çok Biçimlilik:** `GenericRepository<T> where T : BaseEntity` tüm varlık türleri için ortak CRUD işlemlerini yeniden kullanılabilir şekilde yürütür.
- **Kapsülleme:** API anahtarı `GeminiAiAsistanServisi.cs` içinde `private readonly string?` alanında tutulur ve dışarıya yalnızca `YapilandirildiMi` özelliği açılır.
- **Hata Yönetimi:** Veritabanı kayıtları ve API istekleri `try/catch` bloklarıyla yakalanır, kullanıcıya `XtraMessageBox` ile bilgi verilir.

## Çalıştırma

1. `SporSalonuTakip.slnx` dosyasını **Visual Studio 2026** ile açın (.NET 10 Windows SDK ve DevExpress WinForms kurulu olmalıdır).
2. Projeyi **Release** veya **Debug** modunda derleyip başlatın (`F5`).
3. İlk açılışta `sporsalonu.db` veritabanı ve `SeedData.cs` örnek kayıtları otomatik oluşturulur.

> **PDF Çıktısı Notu:** PDF dışa aktarım DevExpress `v26.2.3.0` deneme sürümüyle üretildiğinden çıktılarda değerlendirme (evaluation) filigranı yer almaktadır.

## Güvenlik (API Anahtarı)

Gemini API anahtarı kaynak koda sabit olarak yazılmamış ve bu depoya yüklenmemiştir. Anahtar yerel ortam değişkeni / yapılandırma üzerinden okunur; anahtar tanımlanmadan da tüm salon yönetim modülleri çalışmaya devam eder.

## Yapay Zeka Kullanım Beyanı

Geliştirme ve hata ayıklama sürecinde üretken yapay zeka araçlarından destek alınmış; uygulama içinde ise Google Gemini API tabanlı asistan modülü entegre edilmiştir. Tüm nihai kod ve testler incelenip doğrulanarak teslim edilmiştir.
