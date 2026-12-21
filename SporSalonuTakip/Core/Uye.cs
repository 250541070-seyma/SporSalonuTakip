using System;
using System.Collections.Generic;

namespace SporSalonuTakip.Core
{
    public class Uye : Kisi
    {
        private double _boyCm;
        private double _kiloKg;

        public DateTime? DogumTarihi { get; set; }

        public double BoyCm
        {
            get => _boyCm;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Boy negatif olamaz.");
                _boyCm = value;
            }
        }

        public double KiloKg
        {
            get => _kiloKg;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Kilo negatif olamaz.");
                _kiloKg = value;
            }
        }

        public string Hedef { get; set; } = string.Empty;
        public DateTime KayitTarihi { get; set; } = DateTime.Today;
        public DateTime? BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public UyelikDurumu Durum { get; set; } = UyelikDurumu.Aktif;

        // İlişkiler (EF Core yabancı anahtarlar ve navigasyon özellikleri)
        public int? UyelikPaketiId { get; set; }
        public UyelikPaketi? UyelikPaketi { get; set; }

        public int? AntrenorId { get; set; }
        public Antrenor? Antrenor { get; set; }

        public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();
        public ICollection<GirisKaydi> GirisKayitlari { get; set; } = new List<GirisKaydi>();

        // Sadece okunabilir hesaplanan özellikler (EF Core veritabanında sütun açmaz)
        public int KalanGun => BitisTarihi.HasValue
            ? Math.Max(0, (BitisTarihi.Value.Date - DateTime.Today).Days)
            : 0;

        public double VucutKitleIndeksi => BoyCm > 0 && KiloKg > 0
            ? Math.Round(KiloKg / Math.Pow(BoyCm / 100.0, 2), 1)
            : 0;

        public override string RolAdi => "Üye";

        public void PaketTanimla(UyelikPaketi paket, DateTime baslangic)
        {
            ArgumentNullException.ThrowIfNull(paket);
            UyelikPaketiId = paket.Id;
            UyelikPaketi = paket;
            BaslangicTarihi = baslangic.Date;
            BitisTarihi = baslangic.Date.AddDays(paket.SureGun);
            Durum = BitisTarihi >= DateTime.Today ? UyelikDurumu.Aktif : UyelikDurumu.SuresiDolmus;
        }

        public override string OzetBilgiGetir()
        {
            var paketAdi = UyelikPaketi?.PaketAdi ?? "Paket Yok";
            return $"{base.OzetBilgiGetir()} | {paketAdi} | {Durum} | Kalan: {KalanGun} gün";
        }

        public override string ToString() => AdSoyad;
    }
}
