using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using KgmKutuphaneAPI.Services.Interfaces;

namespace KgmKutuphaneAPI.Services
{
    public class KullaniciService : IKullaniciService
    {
        private readonly IKullaniciRepository _kullaniciRepository;

        public KullaniciService(IKullaniciRepository kullaniciRepository)
        {
            _kullaniciRepository = kullaniciRepository;
        }

        public async Task<List<Kullanici>> GetAllAsync()
        {
            return await _kullaniciRepository.GetAllAsync();
        }

        public async Task<Kullanici?> GetByIdAsync(int id)
        {
            return await _kullaniciRepository.GetByIdAsync(id);
        }

        public async Task<Kullanici?> GetByKullaniciAdiAsync(string kullaniciAdi)
        {
            return await _kullaniciRepository
                .GetByKullaniciAdiAsync(kullaniciAdi);
        }


        public async Task<Kullanici> AddAsync(Kullanici kullanici)
        {
            return await _kullaniciRepository.AddAsync(kullanici);
        }
        public async Task<bool> UpdateAsync(Kullanici kullanici)
        {
            return await _kullaniciRepository.UpdateAsync(kullanici);

        }
    }
}
