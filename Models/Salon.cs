using System.ComponentModel.DataAnnotations;

namespace SinemaBilet.Models
{
    public class Salon
    {
        public int Id { get; set; }

        [Required]
        public string Ad { get; set; }

        public int Kapasite { get; set; }

        public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();
    }
}
