namespace KgmKutuphaneAPI.DTOs
{
    public class OduncAlmaDto
    {
        public int ID { get; set; }

        public int KullaniciID { get; set; }

        public string? KullaniciAdi { get; set; }

        public int KitapID { get; set; }

        public string? KitapAdi { get; set; }

        public DateTime OduncAlmaTarihi { get; set; }

        public DateTime IadeSonTarihi { get; set; }

        public DateTime? IadeTarihi { get; set; }

        public bool GecikmisMi { get; set; }
    }
}