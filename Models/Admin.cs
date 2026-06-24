namespace Museum_Management_System.Models
{
    public class Admin : Person
    {
        public override string GetRole()
        {
            return "admin";
        }
    }
}
