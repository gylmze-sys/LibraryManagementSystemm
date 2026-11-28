using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using KgmKutuphaneAPI.Services.Interfaces;

namespace KgmKutuphaneAPI.Services
{
    public class OduncAlmaService : IOduncAlmaService
    {
        private readonly IOduncAlmaRepository _oduncAlmaRepository;

        public OduncAlmaService(IOduncAlmaRepository oduncAlmaRepository)
        {
            _oduncAlmaRepository = oduncAlmaRepository;
        }

        public async Task<List<OduncAlma>> GetAllAsync()
        {
            return await _oduncAlmaRepository.GetAllAsync();
        }

        public async Task<OduncAlma?> GetByIdAsync(int id)
        {
            return await _oduncAlmaRepository.GetByIdAsync(id);
        }

        public async Task<List<OduncAlma>> GetByKullaniciIdAsync(int kullaniciId)
        {
            return await _oduncAlmaRepository
                .GetByKullaniciIdAsync(kullaniciId);
        }

        public async Task<List<OduncAlma>> GetByKitapIdAsync(int kitapId)
        {
            return await _oduncAlmaRepository
                .GetByKitapIdAsync(kitapId);
        }

        public async Task<OduncAlma> AddAsync(OduncAlma oduncAlma)
        {
            return await _oduncAlmaRepository.AddAsync(oduncAlma);
        }

        public async Task<bool> UpdateAsync(OduncAlma oduncAlma)
        {
            return await _oduncAlmaRepository.UpdateAsync(oduncAlma);
        }
    }
}