namespace Museum_Management_System.Models
{
    public class User : Person
    {
        public override string GetRole()
        {
            return "user";
        }
    }
}
