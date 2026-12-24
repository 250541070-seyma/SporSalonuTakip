using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;
using SporSalonuTakip.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SporSalonuTakip.Services
{
    public class OdemeServisi
    {
        private readonly SporSalonuDbContext _context;
        private readonly IRepository<Odeme> _odemeRepo;

        public event OdemeAlindiEventHandler? OdemeAlindi;

        public OdemeServisi(SporSalonuDbContext context, IRepository<Odeme> odemeRepo)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _odemeRepo = odemeRepo ?? throw new ArgumentNullException(nameof(odemeRepo));
        }

        public List<Odeme> TumOdemeleriGetir()
        {
            return _context.Odemeler
                .AsNoTracking()
                .Include(o => o.Uye)
                .ThenInclude(u => u.UyelikPaketi)
                .OrderByDescending(o => o.OdemeTarihi)
                .ToList();
        }

        public List<Odeme> UyeOdemeleriniGetir(int uyeId)
        {
            return _context.Odemeler
                .AsNoTracking()
                .Include(o => o.Uye)
                .Where(o => o.UyeId == uyeId)
                .OrderByDescending(o => o.OdemeTarihi)
                .ToList();
        }

        public void OdemeEkle(Odeme odeme)
        {
            ArgumentNullException.ThrowIfNull(odeme);

            odeme.Uye = null;
            _odemeRepo.Ekle(odeme);

            OdemeAlindi?.Invoke(
                this,
                new OdemeAlindiEventArgs(odeme, $"{odeme.Tutar:C0} tutarında ödeme kaydedildi."));
        }

        public void OdemeSil(int id)
        {
            _odemeRepo.Sil(id);
        }

        public decimal TarihAraligiToplamGetir(DateTime baslangic, DateTime bitis)
        {
            var altSinir = baslangic.Date;
            var ustSinir = bitis.Date.AddDays(1);

            // SQLite EF Core'da decimal Sum desteği olmadığı için toplam bellekte hesaplanır
            var tutarlar = _context.Odemeler
                .AsNoTracking()
                .Where(o => o.OdemeTarihi >= altSinir && o.OdemeTarihi < ustSinir)
                .Select(o => o.Tutar)
                .ToList();

            return tutarlar.Sum();
        }
    }
}
