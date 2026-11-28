namespace KgmKutuphaneAPI.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(
            int kullaniciId,
            string kullaniciAdi,
            string rolAdi);
    }
}
