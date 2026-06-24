using System.ComponentModel.DataAnnotations;

namespace Museum_Management_System.Models
{
    public abstract class Person
    {
        [Key]
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // admin / user

        public virtual string GetRole()
        {
            return Role;
        }
    }
}
