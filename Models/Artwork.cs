using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Museum_Management_System.Models
{
    public class Artwork : IManageable
    {
        [Key]
        public int ArtworkId { get; set; }

        public string Title { get; set; }

        public int Year { get; set; }

   //   public string? ImageUrl { get; set; }

        public string? Description { get; set; }

        [ForeignKey("Artist")]
        public int? ArtistId { get; set; }

        [ForeignKey("Gallery")]
        public int? GalleryId { get; set; }

        public Artist? Artist { get; set; }

        public Gallery? Gallery { get; set; }

     // public string? Gallery { get; set; }

     // public string? Artist { get; set; }

        public string? ImagePath { get; set; } // new

        public void Add()
        {
            throw new NotImplementedException();
        }

        public void Delete()
        {
            throw new NotImplementedException();
        }

        public void Update()
        {
            throw new NotImplementedException();
        }
    }
}
