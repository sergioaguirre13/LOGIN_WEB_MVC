using System.ComponentModel.DataAnnotations;

namespace LOGIN_WEB.ViewModels
{
    public class LoginViewModel
    {
        [Required (ErrorMessage = "Email is required")]
        [EmailAddress]
        public string email { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [DataType (DataType.Password)]
        public string password { get; set; }


        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}   

