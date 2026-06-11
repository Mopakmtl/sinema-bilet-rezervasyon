using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class Bilet
    {
        public int Id { get; set; }

        public int KullaniciId { get; set; }
        public int SeansId { get; set; }

        [Required]
        public int KoltukNo { get; set; }

        public DateTime AlisTarihi { get; set; } = DateTime.Now;

        public Kullanici? Kullanici { get; set; }
        public Seans? Seans { get; set; }
    }
}
