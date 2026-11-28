using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Repositories
{
    public class OduncAlmaRepository : IOduncAlmaRepository
    {
        private readonly KgmKutuphaneDbContext _context;

        public OduncAlmaRepository(KgmKutuphaneDbContext context)
        {
            _context = context;
        }

        public async Task<List<OduncAlma>> GetAllAsync()
        {
            return await _context.OduncAlmas
                .Include(x => x.Kullanici)
                .Include(x => x.Kitap)
                .ToListAsync();
        }

        public async Task<OduncAlma?> GetByIdAsync(int id)
        {
            return await _context.OduncAlmas
                .Include(x => x.Kullanici)
                .Include(x => x.Kitap)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<OduncAlma>> GetByKullaniciIdAsync(int kullaniciId)
        {
            return await _context.OduncAlmas
                .Include(x => x.Kitap)
                .Where(x => x.KullaniciId == kullaniciId)
                .ToListAsync();
        }

        public async Task<List<OduncAlma>> GetByKitapIdAsync(int kitapId)
        {
            return await _context.OduncAlmas
                .Include(x => x.Kullanici)
                .Where(x => x.KitapId == kitapId)
                .ToListAsync();
        }

        public async Task<OduncAlma> AddAsync(OduncAlma oduncAlma)
        {
            await _context.OduncAlmas.AddAsync(oduncAlma);
            await _context.SaveChangesAsync();

            return oduncAlma;
        }

        public async Task<bool> UpdateAsync(OduncAlma oduncAlma)
        {
            _context.OduncAlmas.Update(oduncAlma);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}