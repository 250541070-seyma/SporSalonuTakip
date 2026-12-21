using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SporSalonuTakip.Core
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        List<T> Filtrele(Expression<Func<T, bool>> kosul);
        T? IdIleGetir(int id);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(int id);
        bool VarMi(int id);
    }
}
