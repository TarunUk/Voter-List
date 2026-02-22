using System.ComponentModel.DataAnnotations;

namespace VoterList.Models
{
    public class RegisterModel
    {

        [Key]   // Primary Key
        public int Id { get; set; }


            [Required(ErrorMessage = "Full name is required")]
            [Display(Name = "Full Name")]
            public string FullName { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress(ErrorMessage = "Enter a valid email")]
            public string Email { get; set; }


        [Required(ErrorMessage = "Voter ID is required")]
        [RegularExpression(@"^[A-Za-z0-9]{1,7}$",
         ErrorMessage = "Voter ID must contain only letters and numbers and maximum 7 characters.")]
        public string VoterId { get; set; }

        

       


            [Required(ErrorMessage = "Date of birth is required")]
            [DataType(DataType.Date)]
            public DateTime DateOfBirth { get; set; }

            [Required(ErrorMessage = "Aadhaar number is required")]
            [Range(100000000000, 999999999999, ErrorMessage = "Aadhaar must be 12 digits")]
             public long Aadhaar { get; set; }
        

            [Required(ErrorMessage = "Address is required")]
            public string Address { get; set; }

            [Required(ErrorMessage = "State is required")]
            public string State { get; set; }

            [Required(ErrorMessage = "Password is required")]
            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
            public string Password { get; set; }

            [Required(ErrorMessage = "Confirm password is required")]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Passwords do not match")]
            public string ConfirmPassword { get; set; }

            public bool HasVoted { get; set; } = false;


    }

}

