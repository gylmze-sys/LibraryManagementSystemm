using KgmKutuphaneAPI.DTOs;
using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace KgmKutuphaneAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OduncAlmaController : ControllerBase
    {
        private readonly IOduncAlmaService _oduncAlmaService;
        private readonly IKitapService _kitapService;
        private readonly IKullaniciService _kullaniciService;
        private readonly ILogService _logService;

        public OduncAlmaController(
            IOduncAlmaService oduncAlmaService,
            IKitapService kitapService,
            IKullaniciService kullaniciService,
            ILogService logService)
        {
            _oduncAlmaService = oduncAlmaService;
            _kitapService = kitapService;
            _kullaniciService = kullaniciService;
            _logService = logService;
        }



        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var oduncListesi = await _oduncAlmaService.GetAllAsync();

            var result = oduncListesi.Select(x => new OduncAlmaDto
            {
                ID = x.Id,
                KullaniciID = x.KullaniciId,
                KullaniciAdi = x.Kullanici?.KullaniciAdi,
                KitapID = x.KitapId,
                KitapAdi = x.Kitap?.KitapAdi,
                OduncAlmaTarihi = x.OduncAlmaTarihi,
                IadeSonTarihi = x.IadeSonTarihi,
                IadeTarihi = x.IadeTarihi,
                GecikmisMi = x.IadeTarihi == null &&
                             DateTime.Now > x.IadeSonTarihi
            });

            return Ok(result);
        }




        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var odunc = await _oduncAlmaService.GetByIdAsync(id);

            if (odunc == null)
                return NotFound("Ödünç kaydı bulunamadı.");

            var result = new OduncAlmaDto
            {
                ID = odunc.Id,
                KullaniciID = odunc.KullaniciId,
                KullaniciAdi = odunc.Kullanici?.KullaniciAdi,
                KitapID = odunc.KitapId,
                KitapAdi = odunc.Kitap?.KitapAdi,
                OduncAlmaTarihi = odunc.OduncAlmaTarihi,
                IadeSonTarihi = odunc.IadeSonTarihi,
                IadeTarihi = odunc.IadeTarihi,
                GecikmisMi = odunc.IadeTarihi == null &&
                             DateTime.Now > odunc.IadeSonTarihi
            };

            return Ok(result);
        }




        [Authorize]
        [HttpPost]
        public async Task<IActionResult> OduncVer(OduncAlmaCreateDto dto)
        {
            var kullaniciIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                                  User.FindFirst("nameid") ??
                                  User.FindFirst("sub") ??
                                  User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (kullaniciIdClaim == null)
                return Unauthorized("Kullanıcı bilgisi bulunamadı.");

            var kullaniciId = int.Parse(kullaniciIdClaim.Value);

            var kullanici = await _kullaniciService
                .GetByIdAsync(kullaniciId);

            if (kullanici == null)
                return NotFound("Kullanıcı bulunamadı.");

            // Kullanıcının aynı kitabı hâlihazırda ödünç alıp almadığını kontrol ediyoruz.
            var kullaniciOdunclari =
                await _oduncAlmaService
                    .GetByKullaniciIdAsync(kullaniciId);

            var zatenAlmisMi = kullaniciOdunclari
                .Any(x => x.KitapId == dto.KitapId &&
                          x.IadeTarihi == null);

            if (zatenAlmisMi)
                return BadRequest(
                    "Bu kitabı zaten ödünç aldınız.");

            var kitap = await _kitapService
                .GetByIdAsync(dto.KitapId);

            if (kitap == null)
                return NotFound("Kitap bulunamadı.");

            // KitapDurumId:
            // 1 = Kütüphanede
            // 2 = Ödünç Verildi
            // 3 = Kayıt Silindi

            if (kitap.KitapDurumId != 1)
                return BadRequest(
                    "Bu kitap şu anda kütüphanede değil.");

            if (dto.IadeSonTarih <= DateTime.Now)
                return BadRequest(
                    "İade tarihi bugünden ileri bir tarih olmalıdır.");

            var odunc = new OduncAlma
            {
                KullaniciId = kullaniciId,
                KitapId = dto.KitapId,
                OduncAlmaTarihi = DateTime.Now,
                IadeSonTarihi = dto.IadeSonTarih,
                IadeTarihi = null
            };

            kitap.KitapDurumId = 2;

            await _oduncAlmaService.AddAsync(odunc);
            await _kitapService.UpdateAsync(kitap);

            // İzleme Logu
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _logService.IzlemeLogEkle(kullaniciId, kullanici.KullaniciAdi, "ODUNC_ALMA", $"Kitap: {kitap.KitapAdi} (ID: {kitap.Id})", ip);

            return Ok("Kitap başarıyla ödünç verildi.");
        }






        [Authorize]
        [HttpPut("iade/{id}")]
        public async Task<IActionResult> IadeEt(int id)
        {
            var odunc = await _oduncAlmaService.GetByIdAsync(id);

            if (odunc == null)
                return NotFound("Ödünç kaydı bulunamadı.");

            if (odunc.IadeTarihi != null)
                return BadRequest("Bu kitap zaten iade edilmiş.");

            var kullaniciIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ??
                                  User.FindFirst("nameid") ??
                                  User.FindFirst("sub") ??
                                  User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (kullaniciIdClaim == null)
                return Unauthorized("Kullanıcı bilgisi bulunamadı.");

            var girisYapanKullaniciId = int.Parse(kullaniciIdClaim.Value);

            var sysAdminMi = User.IsInRole("SysAdmin") ||
                             User.HasClaim(ClaimTypes.Role, "SysAdmin") ||
                             User.HasClaim("role", "SysAdmin") ||
                             User.HasClaim("http://schemas.microsoft.com/ws/2008/06/identity/claims/role", "SysAdmin");

            // SysAdmin değilse sadece kendi ödünç kaydını iade edebilir.
            if (!sysAdminMi && odunc.KullaniciId != girisYapanKullaniciId)
                return Forbid();

            var kitap = await _kitapService.GetByIdAsync(odunc.KitapId);

            if (kitap == null)
                return NotFound("Kitap bulunamadı.");

            odunc.IadeTarihi = DateTime.Now;

            kitap.KitapDurumId = 1;

            await _oduncAlmaService.UpdateAsync(odunc);
            await _kitapService.UpdateAsync(kitap);

            // İzleme Logu
            var iadeIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _logService.IzlemeLogEkle(girisYapanKullaniciId, null, "KITAP_IADE", $"Kitap: {kitap.KitapAdi} (ID: {kitap.Id}), Ödünç ID: {odunc.Id}", iadeIp);

            return Ok("Kitap başarıyla iade edildi.");
        }
    }
}
