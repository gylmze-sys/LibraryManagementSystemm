using KgmKutuphaneAPI.Models;

namespace KgmKutuphaneAPI.Services.Interfaces
{
    public interface IOduncAlmaService
    {
        Task<List<OduncAlma>> GetAllAsync();
        Task<OduncAlma?> GetByIdAsync(int id);
        Task<List<OduncAlma>> GetByKullaniciIdAsync(int kullaniciId);
        Task<List<OduncAlma>> GetByKitapIdAsync(int kitapId);
        Task<OduncAlma> AddAsync(OduncAlma oduncAlma);
        Task<bool> UpdateAsync(OduncAlma oduncAlma);
    }
}