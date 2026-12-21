using System;

namespace SporSalonuTakip.Core
{
    public class GirisKaydi : BaseEntity
    {
        public int UyeId { get; set; }
        public Uye? Uye { get; set; }

        public DateTime GirisTarihi { get; set; } = DateTime.Now;
        public DateTime? CikisTarihi { get; set; }
        public string Notlar { get; set; } = string.Empty;
    }
}
