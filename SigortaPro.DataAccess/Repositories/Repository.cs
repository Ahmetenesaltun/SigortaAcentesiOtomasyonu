using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace SigortaPro.DataAccess.Repositories;

/// <summary>
/// IRepository&lt;T&gt;'nin EF Core ile yazılmış genel uygulaması.
/// Metotlar "virtual" olduğu için özel bir repository ihtiyaç halinde override edebilir.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly SigortaDbContext Context;
    protected readonly DbSet<T> Tablo;

    public Repository(SigortaDbContext context)
    {
        Context = context;
        Tablo = context.Set<T>();
    }

    public virtual List<T> TumunuGetir() => Tablo.ToList();

    public virtual List<T> IliskiliGetir(params Expression<Func<T, object?>>[] iliskiler)
    {
        IQueryable<T> sorgu = Tablo;
        foreach (var iliski in iliskiler)
            sorgu = sorgu.Include(iliski);
        return sorgu.ToList();
    }

    public virtual T? IdIleGetir(int id) => Tablo.Find(id);

    public virtual List<T> Bul(Expression<Func<T, bool>> kosul) => Tablo.Where(kosul).ToList();

    public virtual void Ekle(T entity)
    {
        Tablo.Add(entity);
        Context.SaveChanges();
    }

    public virtual void Guncelle(T entity)
    {
        Tablo.Update(entity);
        Context.SaveChanges();
    }

    public virtual void Sil(T entity)
    {
        Tablo.Remove(entity);
        Context.SaveChanges();
    }

    public void DegisiklikleriGeriAl()
    {
        // SaveChanges hata verirse EF Core değişiklikleri hâlâ bekletir;
        // temizlemezsek sonraki her kaydetme de aynı hatayı verir.
        foreach (var kayit in Context.ChangeTracker.Entries().ToList())
        {
            switch (kayit.State)
            {
                case EntityState.Added:
                    kayit.State = EntityState.Detached;   // eklenmek istenen kaydı unut
                    break;
                case EntityState.Modified:
                case EntityState.Deleted:
                    kayit.CurrentValues.SetValues(kayit.OriginalValues); // eski değerlere dön
                    kayit.State = EntityState.Unchanged;
                    break;
            }
        }
    }
}
