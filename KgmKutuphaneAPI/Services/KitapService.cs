using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using KgmKutuphaneAPI.Services.Interfaces;

namespace KgmKutuphaneAPI.Services
{
    public class KitapService:IKitapService
    {
        private readonly IKitapRepository _kitapRepository;

        public KitapService(IKitapRepository kitapRepository)
        {
            _kitapRepository = kitapRepository;
        }

        public async Task<List<Kitap>> GetAllAsync()
        {
            return await _kitapRepository.GetAllAsync();
        }

        public async Task<Kitap?> GetByIdAsync(int id)
        {
            return await _kitapRepository.GetByIdAsync(id);
        }

        public async Task<Kitap> AddAsync(Kitap kitap)
        {
            return await _kitapRepository.AddAsync(kitap);
        }

        public async Task<bool> UpdateAsync(Kitap kitap)
        {
            return await _kitapRepository.UpdateAsync(kitap);
        }
    }
}
