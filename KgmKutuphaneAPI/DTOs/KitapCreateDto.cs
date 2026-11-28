namespace KgmKutuphaneAPI.DTOs
{
    public class KitapCreateDto
    {
        public string KitapAdi { get; set; } = null!;

        public string YazarAdi { get; set; } = null!;

        public string YazarSoyadi { get; set; } = null!;

        public DateOnly BasimTarihi { get; set; }

        public string RafBilgisi { get; set; } = null!;
    }
}
