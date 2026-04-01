using System.ComponentModel.DataAnnotations;

namespace exam.Models.ModelDTOs.Login
{
    public class CreateLoginDTO
    {
        [Required]
        [EmailAddress]
        public string username { get; set; }
        [Required]
        [StringLength(100)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
            ErrorMessage = "Password must be at least 8 characters, include uppercase, lowercase, number, and special character.")]
        public string password { get; set; }

    }
}
