using KgmKutuphaneAPI.DTOs;
using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace KgmKutuphaneAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IKullaniciService _kullaniciService;
        private readonly ITokenService _tokenService;
        private readonly ILdapService _ldapService;
        private readonly ILogService _logService;

        public AuthController(
            IKullaniciService kullaniciService,
            ITokenService tokenService,
            ILdapService ldapService,
            ILogService logService)
        {
            _kullaniciService = kullaniciService;
            _tokenService = tokenService;
            _ldapService = ldapService;
            _logService = logService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.KullaniciAdi))
            {
                return BadRequest("Kullanıcı adı girilmelidir.");
            }

            // 1. KGM LDAP / Active Directory Doğrulaması
            var ldapResult = await _ldapService.AuthenticateAsync(dto.KullaniciAdi, dto.Sifre);

            if (!ldapResult.IsAuthenticated)
            {
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _logService.IzlemeLogEkle(null, dto.KullaniciAdi, "GIRIS_BASARISIZ", "LDAP doğrulaması başarısız.", ip);
                await _logService.SistemLogEkle("WARNING", $"Başarısız giriş denemesi: {dto.KullaniciAdi}", null, "AuthController.Login");
                return Unauthorized(ldapResult.ErrorMessage ?? "KGM LDAP doğrulaması başarısız. Kullanıcı adı veya şifre hatalı.");
            }

            // 2. Yerel Veritabanında Kullanıcıyı Bul veya Otomatik Kaydet (Auto-Provisioning)
            var kullanici = await _kullaniciService.GetByKullaniciAdiAsync(dto.KullaniciAdi);

            if (kullanici == null)
            {
                // İlk defa giriş yapan KGM Personelini varsayılan 'Genel' okuyucu rolüyle DB'ye kaydet
                var yeniKullanici = new Kullanici
                {
                    KullaniciAdi = dto.KullaniciAdi,
                    Ad = ldapResult.Ad ?? dto.KullaniciAdi,
                    Soyad = ldapResult.Soyad ?? "KGM Personeli",
                    BirimId = 1,
                    DurumId = 1,
                    RolId = 3 // 3 = Genel (Okuyucu)
                };

                kullanici = await _kullaniciService.AddAsync(yeniKullanici);
                // İlişkili tabloları doldurmak için tekrar çekelim
                kullanici = await _kullaniciService.GetByIdAsync(kullanici.Id);
            }

            if (kullanici == null)
            {
                return StatusCode(500, "Kullanıcı profili oluşturulurken bir hata oluştu.");
            }

            // 3. JWT Token Üret
            var token = _tokenService.CreateToken(
                kullanici.Id,
                kullanici.KullaniciAdi,
                kullanici.Rol?.RolAdi ?? "Genel"
            );

            // 4. İzleme Logu — Başarılı Giriş
            var ipAdresi = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _logService.IzlemeLogEkle(kullanici.Id, kullanici.KullaniciAdi, "GIRIS_BASARILI", $"Rol: {kullanici.Rol?.RolAdi ?? "Genel"}", ipAdresi);
            await _logService.SistemLogEkle("INFO", $"Kullanıcı giriş yaptı: {kullanici.KullaniciAdi}", null, "AuthController.Login");

            return Ok(new
            {
                message = "Giriş başarılı.",
                token = token,
                kullanici = new
                {
                    id = kullanici.Id,
                    kullaniciAdi = kullanici.KullaniciAdi,
                    ad = kullanici.Ad,
                    soyad = kullanici.Soyad,
                    rol = kullanici.Rol?.RolAdi ?? "Genel",
                    birim = kullanici.Birim?.BirimAdi ?? "Genel Müdürlük"
                }
            });
        }
    }
}