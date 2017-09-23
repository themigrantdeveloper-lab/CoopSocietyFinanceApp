using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpSctyApp.App.DTOs.Auth
{
    public class AccountAuthObject
    {
        [DataType(DataType.Text)]
        //[Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Username must have at least 8 characters and no more than of 50 characters")]
        [RegularExpression(@"^[A-Za-z0-9\[\]/!$%^&*()\-_+{};:'£@#.?]*$", ErrorMessage = "Username must not have any spaces")]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Confirm password doesn't match Password, Type again !")]
        public string ConfirmPasword { get; set; }
    }
}
