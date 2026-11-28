using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Repositories
{
    public class KitapRepository : IKitapRepository
    {
        private readonly KgmKutuphaneDbContext _context;

        public KitapRepository(KgmKutuphaneDbContext context)
        {
            _context = context;
        }

        public async Task<List<Kitap>> GetAllAsync()
        {
            return await _context.Kitaps
                .Include(x => x.KitapDurum)
                .ToListAsync();
        }

        public async Task<Kitap?> GetByIdAsync(int id)
        {
            return await _context.Kitaps
                .Include(x => x.KitapDurum)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Kitap> AddAsync(Kitap kitap)
        {
            await _context.Kitaps.AddAsync(kitap);
            await _context.SaveChangesAsync();

            return kitap;
        }

        public async Task<bool> UpdateAsync(Kitap kitap)
        {
            _context.Kitaps.Update(kitap);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}