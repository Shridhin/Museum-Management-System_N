using System.ComponentModel.DataAnnotations;

namespace Museum_Management_System.Models
{
    public class Artist : IManageable
    {
        [Key]
        public int ArtistId { get; set; }

        public string? Name { get; set; }

        public string? Country { get; set; }

        public string? Biography { get; set; }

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
