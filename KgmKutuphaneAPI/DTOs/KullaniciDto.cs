namespace KgmKutuphaneAPI.DTOs
{
    public class KullaniciDto
    {
        public int ID { get; set; }

        public string KullaniciAdi { get; set; } = null!;

        public string Ad { get; set; } = null!;

        public string Soyad { get; set; } = null!;

        public int BirimID { get; set; }

        public string? BirimAdi { get; set; }

        public int DurumID { get; set; }

        public string? DurumAdi { get; set; }

        public int RolID { get; set; }

        public string? RolAdi { get; set; }
    
}
}
