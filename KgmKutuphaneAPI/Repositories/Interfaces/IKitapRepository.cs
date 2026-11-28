using KgmKutuphaneAPI.Models;

namespace KgmKutuphaneAPI.Repositories.Interfaces
{
    public interface IKitapRepository
    {
        Task<List<Kitap>> GetAllAsync();
        Task<Kitap?> GetByIdAsync(int id);
        Task<Kitap> AddAsync(Kitap kitap);
        Task<bool> UpdateAsync(Kitap kitap);
    }
}
