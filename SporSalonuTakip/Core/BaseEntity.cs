using System;

namespace SporSalonuTakip.Core
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
    }
}
