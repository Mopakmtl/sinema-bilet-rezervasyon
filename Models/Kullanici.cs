using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required]
        public string AdSoyad { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Sifre { get; set; }

        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
    }
}
