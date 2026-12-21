using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;
using SporSalonuTakip.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SporSalonuTakip.Services
{
    public class OzetIstatistik
    {
        public int ToplamUyeSayisi { get; set; }
        public int AktifUyeSayisi { get; set; }
        public int YakindaBitecekUyeSayisi { get; set; }
        public int SuresiDolmusUyeSayisi { get; set; }
        public int DondurulmusUyeSayisi { get; set; }
        public int BugunkuGirisSayisi { get; set; }
        public int AktifAntrenorSayisi { get; set; }
        public decimal BuAykiGelir { get; set; }
        public decimal ToplamGelir { get; set; }
    }

    public class GrafikNoktasi
    {
        public string Etiket { get; set; } = string.Empty;
        public decimal Deger { get; set; }
    }

    public class RaporServisi
    {
        private readonly SporSalonuDbContext _context;
        private static readonly CultureInfo TrKultur = new("tr-TR");

        public RaporServisi(SporSalonuDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public OzetIstatistik OzetGetir()
        {
            var bugun = DateTime.Today;
            var yarin = bugun.AddDays(1);
            var yediGunSonra = bugun.AddDays(7);
            var ayBaslangic = new DateTime(bugun.Year, bugun.Month, 1);

            var uyeler = _context.Uyeler.AsNoTracking().ToList();
            var odemeler = _context.Odemeler.AsNoTracking().ToList();
            var bugunkuGirisSayisi = _context.GirisKayitlari
                .AsNoTracking()
                .Count(g => g.GirisTarihi >= bugun && g.GirisTarihi < yarin);
            var aktifAntrenorSayisi = _context.Antrenorler
                .AsNoTracking()
                .Count(a => a.AktifMi);

            return new OzetIstatistik
            {
                ToplamUyeSayisi = uyeler.Count,
                AktifUyeSayisi = uyeler.Count(u => u.Durum == UyelikDurumu.Aktif),
                YakindaBitecekUyeSayisi = uyeler.Count(u =>
                    u.Durum == UyelikDurumu.Aktif &&
                    u.BitisTarihi.HasValue &&
                    u.BitisTarihi.Value.Date >= bugun &&
                    u.BitisTarihi.Value.Date <= yediGunSonra),
                SuresiDolmusUyeSayisi = uyeler.Count(u => u.Durum == UyelikDurumu.SuresiDolmus),
                DondurulmusUyeSayisi = uyeler.Count(u => u.Durum == UyelikDurumu.Dondurulmus),
                BugunkuGirisSayisi = bugunkuGirisSayisi,
                AktifAntrenorSayisi = aktifAntrenorSayisi,
                BuAykiGelir = odemeler
                    .Where(o => o.OdemeTarihi >= ayBaslangic && o.OdemeTarihi < yarin)
                    .Sum(o => o.Tutar),
                ToplamGelir = odemeler.Sum(o => o.Tutar)
            };
        }

        public List<GrafikNoktasi> PaketDagilimiGetir()
        {
            var uyeler = _context.Uyeler
                .AsNoTracking()
                .Include(u => u.UyelikPaketi)
                .ToList();

            return uyeler
                .GroupBy(u => u.UyelikPaketi?.PaketAdi ?? "Paketsiz")
                .Select(g => new GrafikNoktasi
                {
                    Etiket = g.Key,
                    Deger = g.Count()
                })
                .OrderByDescending(x => x.Deger)
                .ToList();
        }

        public List<GrafikNoktasi> SonAltiAyGelirGetir()
        {
            var odemeler = _context.Odemeler.AsNoTracking().ToList();
            var buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var sonuc = new List<GrafikNoktasi>();

            for (int i = 5; i >= 0; i--)
            {
                var ay = buAy.AddMonths(-i);
                var sonrakiAy = ay.AddMonths(1);
                var toplam = odemeler
                    .Where(o => o.OdemeTarihi >= ay && o.OdemeTarihi < sonrakiAy)
                    .Sum(o => o.Tutar);

                sonuc.Add(new GrafikNoktasi
                {
                    Etiket = ay.ToString("MMM yyyy", TrKultur),
                    Deger = toplam
                });
            }

            return sonuc;
        }

        public List<GrafikNoktasi> OdemeYontemiDagilimiGetir()
        {
            var odemeler = _context.Odemeler.AsNoTracking().ToList();

            return odemeler
                .GroupBy(o => o.Yontem)
                .Select(g => new GrafikNoktasi
                {
                    Etiket = g.Key switch
                    {
                        OdemeYontemi.Nakit => "Nakit",
                        OdemeYontemi.KrediKarti => "Kredi Kartı",
                        OdemeYontemi.HavaleEft => "Havale / EFT",
                        _ => g.Key.ToString()
                    },
                    Deger = g.Sum(o => o.Tutar)
                })
                .OrderByDescending(x => x.Deger)
                .ToList();
        }
    }
}
