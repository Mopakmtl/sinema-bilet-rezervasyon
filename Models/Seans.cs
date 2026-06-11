using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class Seans
    {
        public int Id { get; set; }

        public int FilmId { get; set; }
        public int SalonId { get; set; }

        [Required]
        public string BaslangicSaati { get; set; }

        [Required]
        public DateTime Tarih { get; set; }

        public Film? Film { get; set; }
        public Salon? Salon { get; set; }

        public ICollection<Bilet> Biletler { get; set; } = new List<Bilet>();
    }
}
