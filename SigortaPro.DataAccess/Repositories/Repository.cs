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
}
