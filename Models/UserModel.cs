using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CardProject.Models
{
    public class UserModel
    {   
            [Required]
            public int ID { get; set; }
            public string FirstName { get; set; }
            [Required]
            public string LastName { get; set; }
            [Required]
            public string Email { get; set; }
            [Required]
            [JsonIgnore]
            public string Password { get; set; }
            [Required]
            public string PhoneNumber { get; set; }
            public string Address { get; set; }
            [JsonIgnore]
            public string ConfirmPassword { get; set; }
            public string ImagePath { get; set; }


    }
    public class RegisterModel
    {
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Address { get; set; }

        public string ConfirmPassword { get; set; }

    }
    public class UpdateModel
    {
        [Required]
        public int ID { get; set; }
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        public string Address { get; set; }


    }
	public class ChitAddModel
	{
		public string FirstName { get; set; }
		[Required]
		public string LastName { get; set; }
		[Required]
		public string Email { get; set; }
		[Required]
		public string Password { get; set; }
		[Required]
		public string PhoneNumber { get; set; }
		public string Address { get; set; }

		public string ConfirmPassword { get; set; }
		public int ChitId { get; set; }
	}
	public class LoginModel
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class ForgotPasswordModel
    {
        public string Email { get; set; }
    }

    public class ResetPasswordModel
    {     
        public string Token { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }

    public class DBResponse
    {
        public string Token;
        [JsonIgnore]
        public UserModel Users { get; set; }

    }
}
