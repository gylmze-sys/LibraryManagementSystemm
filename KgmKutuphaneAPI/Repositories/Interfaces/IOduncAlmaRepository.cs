using KgmKutuphaneAPI.Models;

namespace KgmKutuphaneAPI.Repositories.Interfaces
{
    public interface IOduncAlmaRepository
    {
        Task<List<OduncAlma>> GetAllAsync();
        Task<OduncAlma?> GetByIdAsync(int i);
        Task<List<OduncAlma>> GetByKullaniciIdAsync(int kullaniciId);
        Task<List<OduncAlma>> GetByKitapIdAsync(int kitapId);
        Task<OduncAlma>AddAsync(OduncAlma oduncAlma);
        Task<bool> UpdateAsync(OduncAlma oduncAlma);

    }
}
