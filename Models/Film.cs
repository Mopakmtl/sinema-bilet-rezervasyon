using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public int Sure { get; set; }

        public string Tur { get; set; }

        public string Yonetmen { get; set; }

        public string AfisUrl { get; set; }

        public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();
    }
}
