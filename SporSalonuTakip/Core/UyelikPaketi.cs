using System;
using System.Collections.Generic;

namespace SporSalonuTakip.Core
{
    public class UyelikPaketi : BaseEntity
    {
        private string _paketAdi = string.Empty;
        private int _sureGun = 30;
        private decimal _ucret;

        public string PaketAdi
        {
            get => _paketAdi;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Paket adı boş bırakılamaz.");
                _paketAdi = value.Trim();
            }
        }

        public int SureGun
        {
            get => _sureGun;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Paket süresi 0'dan büyük olmalıdır.");
                _sureGun = value;
            }
        }

        public decimal Ucret
        {
            get => _ucret;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Paket ücreti negatif olamaz.");
                _ucret = value;
            }
        }

        public string Aciklama { get; set; } = string.Empty;
        public bool AktifMi { get; set; } = true;

        public ICollection<Uye> Uyeler { get; set; } = new List<Uye>();

        public override string ToString() => $"{PaketAdi} ({SureGun} gün - {Ucret:C0})";
    }
}
