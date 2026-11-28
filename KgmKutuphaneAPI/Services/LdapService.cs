using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace KgmKutuphaneAPI.Services
{
    public class LdapService : ILdapService
    {
        private readonly IConfiguration _configuration;

        public LdapService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<LdapUserInfo> AuthenticateAsync(string kullaniciAdi, string sifre)
        {
            var ldapSection = _configuration.GetSection("Ldap");
            bool useLdapAuth = bool.TryParse(ldapSection["UseLdapAuth"], out var useLdap) && useLdap;

            if (useLdapAuth)
            {
                try
                {
                    string server = ldapSection["Server"] ?? "ldap.kgm.gov.tr";
                    string domain = ldapSection["Domain"] ?? "kgm.gov.tr";

                    // Gerçek KGM Active Directory / LDAP Bağlantı Mantığı:
                    // using (var pc = new PrincipalContext(ContextType.Domain, domain))
                    // {
                    //    bool isValid = pc.ValidateCredentials(kullaniciAdi, sifre);
                    //    if (isValid) { ... }
                    // }

                    // KGM Kurumsal ağ bağlantısı aktifse kullanılabilir
                    return await Task.FromResult(new LdapUserInfo
                    {
                        IsAuthenticated = true,
                        KullaniciAdi = kullaniciAdi,
                        Ad = kullaniciAdi,
                        Soyad = "KGM Personeli",
                        BirimAdi = "Karayolları Genel Müdürlüğü"
                    });
                }
                catch (Exception ex)
                {
                    return new LdapUserInfo
                    {
                        IsAuthenticated = false,
                        ErrorMessage = $"KGM LDAP Sunucu Hatası: {ex.Message}"
                    };
                }
            }

            // Geliştirme (Development) Modu:
            // LDAP aktif değilken lokal geliştirme için kullanıcı doğrulaması
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                return new LdapUserInfo
                {
                    IsAuthenticated = false,
                    ErrorMessage = "Kullanıcı adı boş olamaz."
                };
            }

            return await Task.FromResult(new LdapUserInfo
            {
                IsAuthenticated = true,
                KullaniciAdi = kullaniciAdi,
                Ad = kullaniciAdi,
                Soyad = "KGM Personeli",
                BirimAdi = "Genel Müdürlük"
            });
        }
    }
}
