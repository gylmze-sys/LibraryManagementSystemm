using KgmKutuphaneAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KgmKutuphaneAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogController : ControllerBase
    {
        private readonly ILogService _logService;

        public LogController(ILogService logService)
        {
            _logService = logService;
        }

        /// <summary>
        /// İzleme loglarını getirir (SysAdmin)
        /// </summary>
        [Authorize(Roles = "SysAdmin")]
        [HttpGet("izleme")]
        public async Task<IActionResult> GetIzlemeLoglari([FromQuery] int adet = 200)
        {
            var loglar = await _logService.IzlemeleriGetir(adet);

            var result = loglar.Select(x => new
            {
                id = x.Id,
                kullaniciId = x.KullaniciId,
                kullaniciAdi = x.KullaniciAdi,
                islem = x.Islem,
                detay = x.Detay,
                tarih = x.Tarih,
                ipAdresi = x.IpAdresi
            });

            return Ok(result);
        }

        /// <summary>
        /// Sistem loglarını getirir (SysAdmin)
        /// </summary>
        [Authorize(Roles = "SysAdmin")]
        [HttpGet("sistem")]
        public async Task<IActionResult> GetSistemLoglari([FromQuery] int adet = 200)
        {
            var loglar = await _logService.SistemLoglariniGetir(adet);

            var result = loglar.Select(x => new
            {
                id = x.Id,
                logSeviye = x.LogSeviye,
                mesaj = x.Mesaj,
                detay = x.Detay,
                kaynak = x.Kaynak,
                tarih = x.Tarih
            });

            return Ok(result);
        }
    }
}
