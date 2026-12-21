using SporSalonuTakip.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SporSalonuTakip.Data
{
    public static class SeedData
    {
        public static void Baslat(SporSalonuDbContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            context.Database.EnsureCreated();

            if (context.UyelikPaketleri.Any())
                return;

            var aylik = new UyelikPaketi
            {
                PaketAdi = "Aylık Standart",
                SureGun = 30,
                Ucret = 1500m,
                Aciklama = "Tüm salon ekipmanlarına sınırsız giriş."
            };
            var ucAylik = new UyelikPaketi
            {
                PaketAdi = "3 Aylık Avantaj",
                SureGun = 90,
                Ucret = 4000m,
                Aciklama = "Ölçüm takibi ve başlangıç programı dahil."
            };
            var altiAylik = new UyelikPaketi
            {
                PaketAdi = "6 Aylık Form",
                SureGun = 180,
                Ucret = 7200m,
                Aciklama = "Aylık vücut analizi ve grup dersleri dahil."
            };
            var yillik = new UyelikPaketi
            {
                PaketAdi = "Yıllık VIP",
                SureGun = 365,
                Ucret = 12500m,
                Aciklama = "Özel dolap, ölçüm ve birebir program desteği."
            };

            context.UyelikPaketleri.AddRange(aylik, ucAylik, altiAylik, yillik);
            context.SaveChanges();

            var emre = new Antrenor
            {
                Ad = "Emre",
                Soyad = "Kaya",
                Telefon = "0532 101 2030",
                Email = "emre.kaya@sporstudio.local",
                Cinsiyet = Cinsiyet.Erkek,
                UzmanlikAlani = "Güç ve Fonksiyonel Antrenman",
                DeneyimYili = 7,
                SaatlikUcret = 650m
            };
            var selin = new Antrenor
            {
                Ad = "Selin",
                Soyad = "Demir",
                Telefon = "0533 204 5060",
                Email = "selin.demir@sporstudio.local",
                Cinsiyet = Cinsiyet.Kadin,
                UzmanlikAlani = "Pilates ve Esneklik",
                DeneyimYili = 5,
                SaatlikUcret = 600m
            };
            var murat = new Antrenor
            {
                Ad = "Murat",
                Soyad = "Çelik",
                Telefon = "0535 308 7090",
                Email = "murat.celik@sporstudio.local",
                Cinsiyet = Cinsiyet.Erkek,
                UzmanlikAlani = "Hipertrofi ve Kondisyon",
                DeneyimYili = 9,
                SaatlikUcret = 750m
            };

            context.Antrenorler.AddRange(emre, selin, murat);
            context.SaveChanges();

            var bugun = DateTime.Today;

            var ayse = new Uye
            {
                Ad = "Ayşe",
                Soyad = "Yılmaz",
                Telefon = "0541 111 2233",
                Email = "ayse.yilmaz@example.com",
                Cinsiyet = Cinsiyet.Kadin,
                DogumTarihi = new DateTime(2002, 5, 14),
                BoyCm = 165,
                KiloKg = 58,
                Hedef = "Sıkılaşma ve kondisyon",
                KayitTarihi = bugun.AddDays(-12),
                AntrenorId = selin.Id
            };
            ayse.PaketTanimla(ucAylik, bugun.AddDays(-12));

            var can = new Uye
            {
                Ad = "Can",
                Soyad = "Öztürk",
                Telefon = "0542 222 3344",
                Email = "can.ozturk@example.com",
                Cinsiyet = Cinsiyet.Erkek,
                DogumTarihi = new DateTime(1998, 11, 3),
                BoyCm = 182,
                KiloKg = 84,
                Hedef = "Kas kütlesi artışı",
                KayitTarihi = bugun.AddDays(-40),
                AntrenorId = murat.Id
            };
            can.PaketTanimla(altiAylik, bugun.AddDays(-40));

            var zeynep = new Uye
            {
                Ad = "Zeynep",
                Soyad = "Arslan",
                Telefon = "0543 333 4455",
                Email = "zeynep.arslan@example.com",
                Cinsiyet = Cinsiyet.Kadin,
                DogumTarihi = new DateTime(2000, 2, 22),
                BoyCm = 168,
                KiloKg = 64,
                Hedef = "Kilo kontrolü ve esneklik",
                KayitTarihi = bugun.AddDays(-25),
                AntrenorId = selin.Id
            };
            zeynep.PaketTanimla(aylik, bugun.AddDays(-25));

            var burak = new Uye
            {
                Ad = "Burak",
                Soyad = "Şahin",
                Telefon = "0544 444 5566",
                Email = "burak.sahin@example.com",
                Cinsiyet = Cinsiyet.Erkek,
                DogumTarihi = new DateTime(1995, 8, 19),
                BoyCm = 178,
                KiloKg = 79,
                Hedef = "Dayanıklılık ve kuvvet",
                KayitTarihi = bugun.AddDays(-45),
                AntrenorId = emre.Id
            };
            burak.PaketTanimla(aylik, bugun.AddDays(-45));

            var elif = new Uye
            {
                Ad = "Elif",
                Soyad = "Koç",
                Telefon = "0545 555 6677",
                Email = "elif.koc@example.com",
                Cinsiyet = Cinsiyet.Kadin,
                DogumTarihi = new DateTime(2001, 9, 8),
                BoyCm = 162,
                KiloKg = 52,
                Hedef = "Sağlıklı kilo alma",
                KayitTarihi = bugun.AddDays(-60),
                AntrenorId = emre.Id
            };
            elif.PaketTanimla(yillik, bugun.AddDays(-60));

            var mert = new Uye
            {
                Ad = "Mert",
                Soyad = "Aydın",
                Telefon = "0546 666 7788",
                Email = "mert.aydin@example.com",
                Cinsiyet = Cinsiyet.Erkek,
                DogumTarihi = new DateTime(1999, 4, 27),
                BoyCm = 176,
                KiloKg = 74,
                Hedef = "Genel fitness",
                KayitTarihi = bugun.AddDays(-20),
                AntrenorId = murat.Id
            };
            mert.PaketTanimla(ucAylik, bugun.AddDays(-20));
            mert.Durum = UyelikDurumu.Dondurulmus;

            context.Uyeler.AddRange(ayse, can, zeynep, burak, elif, mert);
            context.SaveChanges();

            var odemeler = new List<Odeme>
            {
                new() { UyeId = ayse.Id, Tutar = ucAylik.Ucret, OdemeTarihi = bugun.AddDays(-12), Yontem = OdemeYontemi.KrediKarti, Aciklama = "3 Aylık Avantaj paketi" },
                new() { UyeId = can.Id, Tutar = altiAylik.Ucret, OdemeTarihi = bugun.AddDays(-40), Yontem = OdemeYontemi.HavaleEft, Aciklama = "6 Aylık Form paketi" },
                new() { UyeId = zeynep.Id, Tutar = aylik.Ucret, OdemeTarihi = bugun.AddDays(-25), Yontem = OdemeYontemi.Nakit, Aciklama = "Aylık Standart paketi" },
                new() { UyeId = burak.Id, Tutar = aylik.Ucret, OdemeTarihi = bugun.AddDays(-45), Yontem = OdemeYontemi.KrediKarti, Aciklama = "Aylık Standart paketi" },
                new() { UyeId = elif.Id, Tutar = yillik.Ucret, OdemeTarihi = bugun.AddDays(-60), Yontem = OdemeYontemi.HavaleEft, Aciklama = "Yıllık VIP paketi" },
                new() { UyeId = mert.Id, Tutar = ucAylik.Ucret, OdemeTarihi = bugun.AddDays(-20), Yontem = OdemeYontemi.KrediKarti, Aciklama = "3 Aylık Avantaj paketi" }
            };
            context.Odemeler.AddRange(odemeler);

            var girisler = new List<GirisKaydi>
            {
                new() { UyeId = ayse.Id, GirisTarihi = bugun.AddDays(-1).AddHours(17), CikisTarihi = bugun.AddDays(-1).AddHours(18).AddMinutes(20), Notlar = "Pilates ve kardiyo" },
                new() { UyeId = can.Id, GirisTarihi = bugun.AddDays(-1).AddHours(19), CikisTarihi = bugun.AddDays(-1).AddHours(20).AddMinutes(30), Notlar = "Üst vücut" },
                new() { UyeId = elif.Id, GirisTarihi = bugun.AddHours(14).AddMinutes(15), CikisTarihi = bugun.AddHours(15).AddMinutes(30), Notlar = "Alt vücut antrenmanı" },
                new() { UyeId = ayse.Id, GirisTarihi = bugun.AddHours(18).AddMinutes(10), Notlar = "Salonda" },
                new() { UyeId = zeynep.Id, GirisTarihi = bugun.AddHours(18).AddMinutes(45), Notlar = "Salonda" }
            };
            context.GirisKayitlari.AddRange(girisler);

            context.SaveChanges();
        }
    }
}
