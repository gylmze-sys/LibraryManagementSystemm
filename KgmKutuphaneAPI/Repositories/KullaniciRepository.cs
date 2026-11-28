using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace KgmKutuphaneAPI.Repositories
{
    public class KullaniciRepository : IKullaniciRepository
    {
        private readonly KgmKutuphaneDbContext _context;

        public KullaniciRepository(KgmKutuphaneDbContext context)
        {
            _context = context;
        }
        public async Task<Kullanici> AddAsync(Kullanici kullanici)
        {
            await _context.Kullanicis.AddAsync(kullanici);
            await _context.SaveChangesAsync();
            return kullanici;
        }
         public async Task<bool> UpdateAsync(Kullanici kullanici)
        {
            _context.Kullanicis.Update(kullanici);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<List<Kullanici>> GetAllAsync()
        {
            return await _context.Kullanicis
                .Include(x => x.Birim)
                .Include(x => x.Durum)
                .Include(x => x.Rol)

                .ToListAsync();
        }

        public async Task<Kullanici?> GetByIdAsync(int id)
        {
            return await _context.Kullanicis
                .Include(x => x.Birim)
                .Include(x => x.Durum)
                .Include(x => x.Rol)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Kullanici?> GetByKullaniciAdiAsync(string kullaniciAdi)
        {
            return await _context.Kullanicis
                .Include(x => x.Birim)
                .Include(x => x.Durum)
                .Include(x => x.Rol)
                .FirstOrDefaultAsync(x => x.KullaniciAdi == kullaniciAdi);
        }
    }
}
