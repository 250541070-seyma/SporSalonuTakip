using System;

namespace SporSalonuTakip.Core
{
    public class Odeme : BaseEntity
    {
        private decimal _tutar;

        public int UyeId { get; set; }
        public Uye? Uye { get; set; }

        public decimal Tutar
        {
            get => _tutar;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Ödeme tutarı 0'dan büyük olmalıdır.");
                _tutar = value;
            }
        }

        public DateTime OdemeTarihi { get; set; } = DateTime.Now;
        public OdemeYontemi Yontem { get; set; } = OdemeYontemi.KrediKarti;
        public string Aciklama { get; set; } = string.Empty;
    }
}
