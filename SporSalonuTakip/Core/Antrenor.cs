using System;
using System.Collections.Generic;

namespace SporSalonuTakip.Core
{
    public class Antrenor : Kisi
    {
        private int _deneyimYili;
        private decimal _saatlikUcret;

        public string UzmanlikAlani { get; set; } = string.Empty;

        public int DeneyimYili
        {
            get => _deneyimYili;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Deneyim yılı negatif olamaz.");
                _deneyimYili = value;
            }
        }

        public decimal SaatlikUcret
        {
            get => _saatlikUcret;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Saatlik ücret negatif olamaz.");
                _saatlikUcret = value;
            }
        }

        public bool AktifMi { get; set; } = true;

        public ICollection<Uye> Uyeler { get; set; } = new List<Uye>();

        public override string RolAdi => "Antrenör";

        public override string OzetBilgiGetir()
        {
            return $"{base.OzetBilgiGetir()} | Uzmanlık: {UzmanlikAlani} ({DeneyimYili} yıl)";
        }

        public override string ToString() => AdSoyad;
    }
}
