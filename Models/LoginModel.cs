using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.CodeAnalysis.Scripting;
using System.ComponentModel.DataAnnotations;



namespace VoterList.Models
{
        public class LoginModel
        {
            [Required]
            public string Email { get; set; }

            [Required(ErrorMessage = "Voter ID is required")]
            public string VoterId { get; set; }

           

            [Required(ErrorMessage = "Password is required")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

         
        }
    

}
