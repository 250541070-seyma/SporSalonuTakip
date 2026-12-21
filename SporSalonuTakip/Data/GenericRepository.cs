using Microsoft.EntityFrameworkCore;
using SporSalonuTakip.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace SporSalonuTakip.Data
{
    public class GenericRepository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly SporSalonuDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(SporSalonuDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public List<T> TumunuGetir()
        {
            return _dbSet.AsNoTracking().ToList();
        }

        public List<T> Filtrele(Expression<Func<T, bool>> kosul)
        {
            return _dbSet.AsNoTracking().Where(kosul).ToList();
        }

        public T? IdIleGetir(int id)
        {
            return _dbSet.Find(id);
        }

        public void Ekle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            _dbSet.Add(varlik);
            _context.SaveChanges();
        }

        public void Guncelle(T varlik)
        {
            ArgumentNullException.ThrowIfNull(varlik);
            var yerelKayit = _dbSet.Local.FirstOrDefault(e => e.Id == varlik.Id);

            if (yerelKayit != null && !ReferenceEquals(yerelKayit, varlik))
            {
                _context.Entry(yerelKayit).CurrentValues.SetValues(varlik);
            }
            else
            {
                _dbSet.Update(varlik);
            }

            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var varlik = _dbSet.Find(id);
            if (varlik == null)
                return;

            _dbSet.Remove(varlik);
            _context.SaveChanges();
        }

        public bool VarMi(int id)
        {
            return _dbSet.Any(e => e.Id == id);
        }
    }
}
