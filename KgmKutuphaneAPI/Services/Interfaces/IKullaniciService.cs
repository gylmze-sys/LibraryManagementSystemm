using KgmKutuphaneAPI.Models;

namespace KgmKutuphaneAPI.Services.Interfaces
{
    public interface IKullaniciService
    {
        Task<List<Kullanici>> GetAllAsync();
        Task<Kullanici?> GetByIdAsync(int id);
        Task<Kullanici?> GetByKullaniciAdiAsync(string kullaniciAdi);
       
        
        Task<Kullanici> AddAsync(Kullanici kullanici);
        Task<bool> UpdateAsync(Kullanici kullanici);



    }
    
    }

