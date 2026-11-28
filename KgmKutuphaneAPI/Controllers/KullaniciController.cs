using KgmKutuphaneAPI.DTOs;
using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KgmKutuphaneAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KullaniciController : ControllerBase
    {
        private readonly IKullaniciService _kullaniciService;

        public KullaniciController(IKullaniciService kullaniciService)
        {
            _kullaniciService = kullaniciService;
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var kullanicilar = await _kullaniciService.GetAllAsync();

            var result = kullanicilar.Select(x => new KullaniciDto
            {
                ID = x.Id,
                KullaniciAdi = x.KullaniciAdi,
                Ad = x.Ad,
                Soyad = x.Soyad,
                BirimID = x.BirimId,
                BirimAdi = x.Birim?.BirimAdi,
                DurumID = x.DurumId,
                DurumAdi = x.Durum?.DurumAdi,
                RolID = x.RolId,
                RolAdi = x.Rol?.RolAdi
            });

            return Ok(result);
        }


        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kullaniciIdClaim = User.FindFirst(
                ClaimTypes.NameIdentifier);

            if (kullaniciIdClaim == null)
                return Unauthorized("Kullanıcı bilgisi bulunamadı.");

            var girisYapanKullaniciId =
                int.Parse(kullaniciIdClaim.Value);

            var sysAdminMi =
                User.IsInRole("SysAdmin");

            if (!sysAdminMi && girisYapanKullaniciId != id)
                return Forbid();

            var kullanici =
                await _kullaniciService.GetByIdAsync(id);

            if (kullanici == null)
                return NotFound("Kullanıcı bulunamadı.");

            var result = new KullaniciDto
            {
                ID = kullanici.Id,
                KullaniciAdi = kullanici.KullaniciAdi,
                Ad = kullanici.Ad,
                Soyad = kullanici.Soyad,
                BirimID = kullanici.BirimId,
                BirimAdi = kullanici.Birim?.BirimAdi,
                DurumID = kullanici.DurumId,
                DurumAdi = kullanici.Durum?.DurumAdi,
                RolID = kullanici.RolId,
                RolAdi = kullanici.Rol?.RolAdi
            };

            return Ok(result);
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpPost]
        public async Task<IActionResult> Add(KullaniciCreateDto dto)
        {
            var mevcutKullanici =
                await _kullaniciService
                    .GetByKullaniciAdiAsync(dto.KullaniciAdi);

            if (mevcutKullanici != null)
                return BadRequest("Bu kullanıcı adı zaten kayıtlı");

            var kullanici = new Kullanici
            {
                KullaniciAdi = dto.KullaniciAdi,
                Ad = dto.Ad,
                Soyad = dto.Soyad,
                BirimId = dto.BirimID,
                DurumId = dto.DurumID,
                RolId = dto.RolID
            };

            var result = await _kullaniciService.AddAsync(kullanici);

            return Ok(result);
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            KullaniciUpdateDto dto)
        {
            var kullanici =
                await _kullaniciService.GetByIdAsync(id);

            if (kullanici == null)
                return NotFound("Kullanıcı bulunamadı.");

            kullanici.KullaniciAdi = dto.KullaniciAdi;
            kullanici.Ad = dto.Ad;
            kullanici.Soyad = dto.Soyad;
            kullanici.BirimId = dto.BirimID;
            kullanici.DurumId = dto.DurumID;
            kullanici.RolId = dto.RolID;

            await _kullaniciService.UpdateAsync(kullanici);

            return Ok("Kullanıcı başarıyla güncellendi.");
        }
    }
}