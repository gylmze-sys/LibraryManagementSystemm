namespace KgmKutuphaneAPI.DTOs
{
    public class KitapUpdateDto
    {
        public string KitapAdi { get; set; } = null!;

        public string YazarAdi { get; set; } = null!;

        public string YazarSoyadi { get; set; } = null!;

        public DateOnly BasimTarihi { get; set; }

        public int KitapDurumID { get; set; }

        public string RafBilgisi { get; set; } = null!;
    }
}
