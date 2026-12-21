using System;

namespace SporSalonuTakip.Core
{
    public class UyeIslemEventArgs : EventArgs
    {
        public Uye Uye { get; }
        public string Mesaj { get; }
        public DateTime Zaman { get; } = DateTime.Now;

        public UyeIslemEventArgs(Uye uye, string mesaj)
        {
            Uye = uye ?? throw new ArgumentNullException(nameof(uye));
            Mesaj = mesaj;
        }
    }

    public class OdemeAlindiEventArgs : EventArgs
    {
        public Odeme Odeme { get; }
        public string Mesaj { get; }
        public DateTime Zaman { get; } = DateTime.Now;

        public OdemeAlindiEventArgs(Odeme odeme, string mesaj)
        {
            Odeme = odeme ?? throw new ArgumentNullException(nameof(odeme));
            Mesaj = mesaj;
        }
    }

    public delegate void UyeIslemEventHandler(object? sender, UyeIslemEventArgs e);
    public delegate void OdemeAlindiEventHandler(object? sender, OdemeAlindiEventArgs e);
}
