using KgmKutuphaneAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KgmKutuphaneAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BirimController : ControllerBase
    {
        private readonly KgmKutuphaneDbContext _context;

        public BirimController(KgmKutuphaneDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Tüm aktif birimleri döner (Birim seçimi için dropdown listesi)
        /// </summary>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var birimler = await _context.Birims
                .Where(b => b.AktifMi)
                .OrderBy(b => b.BirimAdi)
                .Select(b => new
                {
                    id = b.Id,
                    birimAdi = b.BirimAdi,
                    parentId = b.ParentId
                })
                .ToListAsync();

            return Ok(birimler);
        }
    }
}
