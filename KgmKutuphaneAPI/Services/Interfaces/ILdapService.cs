namespace KgmKutuphaneAPI.Services.Interfaces
{
    public class LdapUserInfo
    {
        public bool IsAuthenticated { get; set; }
        public string KullaniciAdi { get; set; } = string.Empty;
        public string? Ad { get; set; }
        public string? Soyad { get; set; }
        public string? Email { get; set; }
        public string? BirimAdi { get; set; }
        public string? ErrorMessage { get; set; }
    }

    public interface ILdapService
    {
        Task<LdapUserInfo> AuthenticateAsync(string kullaniciAdi, string sifre);
    }
}
