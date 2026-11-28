using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Services
{
    public class LogService : ILogService
    {
        private readonly KgmKutuphaneDbContext _context;

        public LogService(KgmKutuphaneDbContext context)
        {
            _context = context;
        }

        // ==================== İZLEME LOGU ====================

        public async Task IzlemeLogEkle(int? kullaniciId, string? kullaniciAdi, string islem, string? detay, string? ipAdresi)
        {
            var log = new IzlemeLog
            {
                KullaniciId = kullaniciId,
                KullaniciAdi = kullaniciAdi,
                Islem = islem,
                Detay = detay,
                Tarih = DateTime.Now,
                IpAdresi = ipAdresi
            };

            _context.IzlemeLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<IzlemeLog>> IzlemeleriGetir(int adet = 200)
        {
            return await _context.IzlemeLogs
                .OrderByDescending(x => x.Tarih)
                .Take(adet)
                .ToListAsync();
        }

        // ==================== SİSTEM LOGU ====================

        public async Task SistemLogEkle(string seviye, string mesaj, string? detay = null, string? kaynak = null)
        {
            var log = new SistemLog
            {
                LogSeviye = seviye,
                Mesaj = mesaj,
                Detay = detay,
                Kaynak = kaynak,
                Tarih = DateTime.Now
            };

            _context.SistemLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SistemLog>> SistemLoglariniGetir(int adet = 200)
        {
            return await _context.SistemLogs
                .OrderByDescending(x => x.Tarih)
                .Take(adet)
                .ToListAsync();
        }
    }
}
