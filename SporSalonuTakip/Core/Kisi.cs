using System;

namespace SporSalonuTakip.Core
{
    public abstract class Kisi : BaseEntity
    {
        private string _ad = string.Empty;
        private string _soyad = string.Empty;
        private string _telefon = string.Empty;

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad boş bırakılamaz.");
                _ad = value.Trim();
            }
        }

        public string Soyad
        {
            get => _soyad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Soyad boş bırakılamaz.");
                _soyad = value.Trim();
            }
        }

        public string Telefon
        {
            get => _telefon;
            set => _telefon = value?.Trim() ?? string.Empty;
        }

        public string Email { get; set; } = string.Empty;
        public Cinsiyet Cinsiyet { get; set; } = Cinsiyet.Belirtilmedi;
        public string AdSoyad => $"{Ad} {Soyad}".Trim();

        // Polimorfizm: Uye ve Antrenor sınıfları bunları kendilerine göre uygulayacak
        public abstract string RolAdi { get; }

        public virtual string OzetBilgiGetir()
        {
            return $"{AdSoyad} ({RolAdi}) - {Telefon}";
        }
    }
}
