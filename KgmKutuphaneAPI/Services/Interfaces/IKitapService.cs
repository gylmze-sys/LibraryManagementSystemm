using KgmKutuphaneAPI.Models;


namespace KgmKutuphaneAPI.Services.Interfaces
{
    public interface IKitapService
    {
        Task<List<Kitap>> GetAllAsync();
        Task<Kitap?> GetByIdAsync(int id);
        Task<Kitap> AddAsync(Kitap kitap);
        Task<bool> UpdateAsync (Kitap kitap);

    }
}
