namespace KgmKutuphaneAPI.DTOs
{
    public class KullaniciUpdateDto
    {
        public string KullaniciAdi { get; set; } = null!;
        public string Ad {  get; set; }  = null!;
        public string Soyad { get; set; } = null!;
        public int BirimID { get; set; }
        public int DurumID { get; set; }
        public int RolID { get; set; }

    }
}
