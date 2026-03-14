using System.ComponentModel.DataAnnotations;

namespace ModelsInASP.Models
{
    public class Users
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Must Enter UserName")]
        [MinLength(3, ErrorMessage = "UserName must contain atleast 3 letters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Must Enter UserEmail")]
        [RegularExpression("^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$" ,ErrorMessage = "Please Enter valid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Must Enter UserPassword")]
        [RegularExpression("^.{8,}$" , ErrorMessage = "Your Password must contain 8 letters combination of special symbol, digits, uppercase and lowercase")]
        public string Password { get; set; }
    }
}
