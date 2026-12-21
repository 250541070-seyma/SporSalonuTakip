using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;
using SporSalonuTakip.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SporSalonuTakip.Services
{
    public class UyeServisi
    {
        private readonly SporSalonuDbContext _context;
        private readonly IRepository<Uye> _uyeRepo;

        public event UyeIslemEventHandler? UyeEklendi;
        public event UyeIslemEventHandler? UyeGuncellendi;
        public event UyeIslemEventHandler? UyelikYenilendi;

        public UyeServisi(SporSalonuDbContext context, IRepository<Uye> uyeRepo)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _uyeRepo = uyeRepo ?? throw new ArgumentNullException(nameof(uyeRepo));
        }

        public List<Uye> TumUyeleriGetir()
        {
            return _context.Uyeler
                .AsNoTracking()
                .Include(u => u.UyelikPaketi)
                .Include(u => u.Antrenor)
                .OrderBy(u => u.Ad)
                .ThenBy(u => u.Soyad)
                .ToList();
        }

        public Uye? IdIleGetir(int id)
        {
            return _context.Uyeler
                .AsNoTracking()
                .Include(u => u.UyelikPaketi)
                .Include(u => u.Antrenor)
                .FirstOrDefault(u => u.Id == id);
        }

        public List<Uye> Ara(string? aramaMetni, UyelikDurumu? durum = null)
        {
            var uyeler = TumUyeleriGetir();

            if (durum.HasValue)
            {
                uyeler = uyeler.Where(u => u.Durum == durum.Value).ToList();
            }

            if (!string.IsNullOrWhiteSpace(aramaMetni))
            {
                var aranan = aramaMetni.Trim();
                uyeler = uyeler.Where(u =>
                    u.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    u.Telefon.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(aranan, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return uyeler;
        }

        public void UyeEkle(Uye uye)
        {
            ArgumentNullException.ThrowIfNull(uye);

            // EF Core'un ilişkili kayıtları yeniden eklemeye çalışmaması için navigasyonları temizle
            uye.UyelikPaketi = null;
            uye.Antrenor = null;

            _uyeRepo.Ekle(uye);
            UyeEklendi?.Invoke(this, new UyeIslemEventArgs(uye, $"{uye.AdSoyad} sisteme eklendi."));
        }

        public void UyeGuncelle(Uye uye)
        {
            ArgumentNullException.ThrowIfNull(uye);

            var mevcut = _context.Uyeler.Find(uye.Id)
                ?? throw new InvalidOperationException("Güncellenecek üye bulunamadı.");

            mevcut.Ad = uye.Ad;
            mevcut.Soyad = uye.Soyad;
            mevcut.Telefon = uye.Telefon;
            mevcut.Email = uye.Email;
            mevcut.Cinsiyet = uye.Cinsiyet;
            mevcut.DogumTarihi = uye.DogumTarihi;
            mevcut.BoyCm = uye.BoyCm;
            mevcut.KiloKg = uye.KiloKg;
            mevcut.Hedef = uye.Hedef;
            mevcut.BaslangicTarihi = uye.BaslangicTarihi;
            mevcut.BitisTarihi = uye.BitisTarihi;
            mevcut.Durum = uye.Durum;
            mevcut.UyelikPaketiId = uye.UyelikPaketiId;
            mevcut.AntrenorId = uye.AntrenorId;

            _context.SaveChanges();
            UyeGuncellendi?.Invoke(this, new UyeIslemEventArgs(mevcut, $"{mevcut.AdSoyad} bilgileri güncellendi."));
        }

        public void UyeSil(int id)
        {
            _uyeRepo.Sil(id);
        }

        public Uye PaketYenile(int uyeId, int paketId, DateTime baslangicTarihi)
        {
            var uye = _context.Uyeler.Find(uyeId)
                ?? throw new InvalidOperationException("Üye bulunamadı.");
            var paket = _context.UyelikPaketleri.Find(paketId)
                ?? throw new InvalidOperationException("Üyelik paketi bulunamadı.");

            uye.PaketTanimla(paket, baslangicTarihi);
            _context.SaveChanges();

            UyelikYenilendi?.Invoke(
                this,
                new UyeIslemEventArgs(uye, $"{uye.AdSoyad} için {paket.PaketAdi} tanımlandı."));

            return uye;
        }

        public int SuresiDolanlariGuncelle()
        {
            var bugun = DateTime.Today;
            var suresiDolanlar = _context.Uyeler
                .Where(u => u.Durum == UyelikDurumu.Aktif && u.BitisTarihi.HasValue && u.BitisTarihi.Value.Date < bugun)
                .ToList();

            if (suresiDolanlar.Count == 0)
                return 0;

            foreach (var uye in suresiDolanlar)
            {
                uye.Durum = UyelikDurumu.SuresiDolmus;
            }

            _context.SaveChanges();
            return suresiDolanlar.Count;
        }
    }
}
