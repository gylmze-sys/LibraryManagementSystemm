using KgmKutuphaneAPI.Models;

namespace KgmKutuphaneAPI.Services.Interfaces
{
    public interface ILogService
    {
        // İzleme Logu
        Task IzlemeLogEkle(int? kullaniciId, string? kullaniciAdi, string islem, string? detay, string? ipAdresi);
        Task<List<IzlemeLog>> IzlemeleriGetir(int adet = 200);

        // Sistem Logu
        Task SistemLogEkle(string seviye, string mesaj, string? detay = null, string? kaynak = null);
        Task<List<SistemLog>> SistemLoglariniGetir(int adet = 200);
    }
}
