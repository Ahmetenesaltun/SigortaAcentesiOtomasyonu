using System.Linq.Expressions;

namespace SigortaPro.DataAccess.Repositories;

/// <summary>
/// Generic (genel) veri erişim sözleşmesi. T yerine herhangi bir entity gelebilir:
/// IRepository&lt;Musteri&gt;, IRepository&lt;Police&gt; ... Böylece CRUD kodu bir kez yazılır.
/// </summary>
public interface IRepository<T> where T : class
{
    List<T> TumunuGetir();
    T? IdIleGetir(int id);
    List<T> Bul(Expression<Func<T, bool>> kosul);
    void Ekle(T entity);
    void Guncelle(T entity);
    void Sil(T entity);

    /// <summary>Kaydedilemeyen (hatalı) değişiklikleri bellekten temizler.</summary>
    void DegisiklikleriGeriAl();
}
