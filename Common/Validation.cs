using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using CardProject.Models;
using Microsoft.Win32;

namespace CardProject.Common
{
    public static class Validation
    {
        public static List<ValidationResult> ValidateRegistration(RegisterModel register)
        {
            var results = new List<ValidationResult>();

            if (string.IsNullOrWhiteSpace(register.Email))
            {
                results.Add(new ValidationResult("Email is required.", new[] { nameof(register.Email) }));
            }
            else if (!IsValidEmail(register.Email))
            {
                results.Add(new ValidationResult("Invalid email format.", new[] { nameof(register.Email) }));
            }

            if (string.IsNullOrWhiteSpace(register.Password))
            {
                results.Add(new ValidationResult("Password is required.", new[] { "Password" }));
            }
            else if (!IsValidPassword(register.Password))
            {
                results.Add(new ValidationResult("Password must be at least 8 characters and contain at least one lowercase letter, one uppercase letter, one digit, and one special character.", new[] { "Password" }));
            }

            if (string.IsNullOrWhiteSpace(register.PhoneNumber))
            {
                results.Add(new ValidationResult("Phone number is required.", new[] { "PhoneNumber" }));
            }
            else if (!IsValidPhoneNumber(register.PhoneNumber))
            {
                results.Add(new ValidationResult("Invalid phone number format. Please enter a phone number with a maximum of 10 digits", new[] { "PhoneNumber" }));
            }

            if (string.IsNullOrWhiteSpace(register.ConfirmPassword))
            {
                results.Add(new ValidationResult("Confirm Password is required.", new[] { "ConfirmPassword" }));
            }

            if (register.Password != register.ConfirmPassword)
            {
                results.Add(new ValidationResult("Password and Confirm Password must match.", new[] { "Password", "ConfirmPassword" }));
            }

            return results;
        }
        public static List<ValidationResult> ValidateLogin(LoginModel login)
        {
            var results = new List<ValidationResult>();

            if (string.IsNullOrWhiteSpace(login.Email))
            {
                results.Add(new ValidationResult("Email is required.", new[] { nameof(login.Email) }));
            }
            else if (!IsValidEmail(login.Email))
            {
                results.Add(new ValidationResult("Invalid email format.", new[] { nameof(login.Email) }));
            }

            if (string.IsNullOrWhiteSpace(login.Password))
            {
                results.Add(new ValidationResult("Password is required.", new[] { "Password" }));
            }                

            return results;
        } 
        
        public static List<ValidationResult> ValidateResetPassword(ResetPasswordModel resetPassword)
        {
            var results = new List<ValidationResult>();

            if (string.IsNullOrWhiteSpace(resetPassword.NewPassword))
            {
                results.Add(new ValidationResult("NewPassword is required.", new[] { "NewPassword" }));
            }
            else if (!IsValidPassword(resetPassword.NewPassword))
            {
                results.Add(new ValidationResult("Password must be at least 8 characters and contain at least one lowercase letter, one uppercase letter, one digit, and one special character.", new[] { "Password" }));
            }
            if (string.IsNullOrWhiteSpace(resetPassword.ConfirmPassword))
            {
                results.Add(new ValidationResult("Confirm Password is required.", new[] { "ConfirmPassword" }));
            }

            if (resetPassword.NewPassword != resetPassword.ConfirmPassword)
            {
                results.Add(new ValidationResult("NewPassword and Confirm Password must match.", new[] { "NewPassword", "ConfirmPassword" }));
            }
            return results;
        }
        private static bool IsValidEmail(string email)
        {
            var emailRegex = new Regex(@"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$");
            return emailRegex.IsMatch(email);
        }

        private static bool IsValidPhoneNumber(string phoneNumber)
        {
            var phoneNumberRegex = new Regex(@"^\+?\d{1,10}$");
            return phoneNumberRegex.IsMatch(phoneNumber);
        }

        private static bool IsValidPassword(string password)
        {
            var passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$&*])[A-Za-z\d!@#$&*]{8,}$");
            return passwordRegex.IsMatch(password);
        }
    }
}