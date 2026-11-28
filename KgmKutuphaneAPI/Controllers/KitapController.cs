using KgmKutuphaneAPI.DTOs;
using KgmKutuphaneAPI.Models;
using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KgmKutuphaneAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitapController : ControllerBase
    {
        private readonly IKitapService _kitapService;

        public KitapController(IKitapService kitapService)
        {
            _kitapService = kitapService;
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var kitaplar = await _kitapService.GetAllAsync();

            kitaplar = kitaplar
                .Where(x => x.KitapDurumId != 3)
                .ToList();

            var result = kitaplar.Select(x => new KitapDto
            {
                ID = x.Id,
                KitapAdi = x.KitapAdi,
                YazarAdi = x.YazarAdi,
                YazarSoyadi = x.YazarSoyadi,
                BasimTarihi = x.BasimTarihi,
                KayitTarihi = x.KayitTarihi,
                KitapDurumID = x.KitapDurumId,
                KitapDurumu = x.KitapDurum?.DurumAdi,
                RafBilgisi = x.RafBilgisi
            });

            return Ok(result);
        }


        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kitap = await _kitapService.GetByIdAsync(id);

            if (kitap == null)
                return NotFound("Kitap bulunamadı.");

            var result = new KitapDto
            {
                ID = kitap.Id,
                KitapAdi = kitap.KitapAdi,
                YazarAdi = kitap.YazarAdi,
                YazarSoyadi = kitap.YazarSoyadi,
                BasimTarihi = kitap.BasimTarihi,
                KayitTarihi = kitap.KayitTarihi,
                KitapDurumID = kitap.KitapDurumId,
                KitapDurumu = kitap.KitapDurum?.DurumAdi,
                RafBilgisi = kitap.RafBilgisi
            };

            return Ok(result);
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpPost]
        public async Task<IActionResult> Add(KitapCreateDto dto)
        {
            var kitap = new Kitap
            {
                KitapAdi = dto.KitapAdi,
                YazarAdi = dto.YazarAdi,
                YazarSoyadi = dto.YazarSoyadi,
                BasimTarihi = dto.BasimTarihi,
                KayitTarihi = DateTime.Now,
                KitapDurumId = 1,
                RafBilgisi = dto.RafBilgisi
            };

            var result = await _kitapService.AddAsync(kitap);

            return Ok(result);
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            KitapUpdateDto dto)
        {
            var kitap = await _kitapService.GetByIdAsync(id);

            if (kitap == null)
                return NotFound("Kitap bulunamadı.");

            kitap.KitapAdi = dto.KitapAdi;
            kitap.YazarAdi = dto.YazarAdi;
            kitap.YazarSoyadi = dto.YazarSoyadi;
            kitap.BasimTarihi = dto.BasimTarihi;
            kitap.KitapDurumId = dto.KitapDurumID;
            kitap.RafBilgisi = dto.RafBilgisi;

            await _kitapService.UpdateAsync(kitap);

            return Ok("Kitap başarıyla güncellendi.");
        }


        [Authorize(Roles = "SysAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var kitap = await _kitapService.GetByIdAsync(id);

            if (kitap == null)
                return NotFound("Kitap bulunamadı.");

            if (kitap.KitapDurumId == 2)
                return BadRequest(
                    "Ödünç verilmiş kitap silinemez.");

            kitap.KitapDurumId = 3;

            await _kitapService.UpdateAsync(kitap);

            return Ok("Kitap kayıt silindi durumuna getirildi.");
        }

    }
}