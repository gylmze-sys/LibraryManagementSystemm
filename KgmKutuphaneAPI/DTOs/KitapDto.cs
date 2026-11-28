namespace KgmKutuphaneAPI.DTOs
{
    public class KitapDto
    {
        public int ID { get; set; }

        public string KitapAdi { get; set; } = null!;

        public string YazarAdi { get; set; } = null!;

        public string YazarSoyadi { get; set; } = null!;

        public DateOnly BasimTarihi { get; set; }

        public DateTime KayitTarihi { get; set; }

        public int KitapDurumID { get; set; }

        public string? KitapDurumu { get; set; }

        public string RafBilgisi { get; set; } = null!;
    }
}
