using CardProject.Models;
using CardProject.Respository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using CardProject.Common;
using CardProject.Module;
using System.Reflection;
using Microsoft.Win32;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Principal;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Dapper;
using System.Data;

namespace CardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly CardRepository _repository;
        private readonly HelperClass _helperclass;
        private readonly EmailService _emailService;
        private readonly JwtService _jwtService;
        private string _key;

        public AccountController(IConfiguration configuration, CardRepository repository, HelperClass helperclass, EmailService emailService, JwtService jwtService)
        {
            _configuration = configuration;
            _repository = repository;
            _key = _configuration.GetValue<string>("SecurityKey:PasswordKey");
            _helperclass = helperclass;
            _emailService = emailService;
            _jwtService = jwtService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel register)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var validationResults = Validation.ValidateRegistration(register);
            if (validationResults.Any())
            {
                return BadRequest(new { status = "Error", statusCode = 0, message = validationResults.Select(r => r.ErrorMessage).ToList() });
            }

            Cryptography cryptography = new Cryptography();
            string encryptedPassword = cryptography.Encryption(register.Password, _key);
            string encryptedConfirmPassword = cryptography.Encryption(register.ConfirmPassword, _key);
            register.Password = encryptedPassword;


            try
            {
                var user = new UserModel
                {
                    FirstName = register.FirstName,
                    LastName = register.LastName,
                    Email = register.Email,
                    Password = encryptedPassword,
                    PhoneNumber = register.PhoneNumber,
                    Address = register.Address,
                    ConfirmPassword = encryptedConfirmPassword,

                };

                var registeredUser = await _repository.RegisterAsync(user);

                return Ok(new { message = "Registration successful", user = registeredUser });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { status = "Error", statusCode = 500, message = "Registration failed", error = ex.Message });
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginModel login)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var validationResults = Validation.ValidateLogin(login);
            if (validationResults.Any())
            {
                return BadRequest(new { status = "Error", statusCode = 0, message = validationResults.Select(r => r.ErrorMessage).ToList() });
            }
            DBResponse response = new DBResponse();
            JwtService jwtService = new JwtService(_configuration);
            try
            {

                Cryptography cryptography = new Cryptography();
                string encryptedPassword = cryptography.Encryption(login.Password, _key);

                var user = new UserModel
                {
                    Email = login.Email,
                    Password = encryptedPassword 
                };

                var loginuser = await _repository.LoginAsync(user);
                if (loginuser == null)
                {
                    return Unauthorized(new { status = "Error", statusCode = 401, message = "Invalid credentials." });
                }
                // string ID = response.Users.             
                string Email = login.Email;
                string authenticateToken = jwtService.AuthenticateJwtToken(Email);
                response.Token = authenticateToken;
                return Ok(new { message = "Login successfully", user = loginuser, response.Token });
            }

            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { status = "Error", statusCode = 500, message = "Login Failed", error = ex.Message });
            }

        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPasswordModel([FromBody] ResetPasswordModel resetPassword)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var validationResults = Validation.ValidateResetPassword(resetPassword);
            if (validationResults.Any())
            {
                return BadRequest(new { status = "Error", statusCode = 0, message = validationResults.Select(r => r.ErrorMessage).ToList() });
            }
            try
            {
                var principal = _jwtService.GetPrincipalFromExpiredToken(resetPassword.Token);
                var email = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
                if (email == null)
                {
                    return BadRequest(new { message = "Invalid token" });
                }
                Cryptography cryptography = new Cryptography();
                string encryptedPassword = cryptography.Encryption(resetPassword.NewPassword, _key);

                var user = new ResetPasswordModel
                {
                    NewPassword = encryptedPassword,
                    ConfirmPassword = encryptedPassword,

                };

                var ResetPassword = await _repository.ResetPasswordAsync(email, user);

                return Ok(new { message = "Password Reset Sucessfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { status = "Error", statusCode = 500, message = "ResetPassword Failed", error = ex.Message });
            }
        }

        [HttpPost("ForgotPassword")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordModel forgotpassword)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var user = new UserModel
                {
                    Email = forgotpassword.Email,
                };
                string Email = forgotpassword.Email;
                var forgotuser = await _helperclass.IsEmailExists(Email);

                if (forgotuser == null)
                {
                    return NotFound(new { message = "The provided email address is not registered with us" });
                }
                var token = _jwtService.GeneratePasswordResetToken(Email);

                string logoPath = $"{Request.Scheme}://{Request.Host}/asset/chitlogo.png";
                string resetLink = $"{Request.Scheme}://localhost:5008/resetPassword?token={token}";

                string subject = "Reset Password";

               
                string body = $@"
                       <div style='font-family: Arial, sans-serif;'>
                       <img src='{logoPath}' alt='Chit Fund Logo' style='height: 80px; margin-bottom: 20px;' />
                       <p>Please reset your password by clicking 
                         <a href='{resetLink}' style='color: #007bff; text-decoration: none;'>here</a>.
                       </p>
                      <p>If you didn’t request a password reset, please ignore this email.</p>
                      </div>";


                
                await _emailService.SendEmailAsync(Email, subject, body);

                return Ok(new { message = "Reset password link has been sent to your registered email address" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error",
                    statusCode = 500,
                    message = "An error occurred while processing your request",
                    error = ex.Message
                });
            }
        }



        [HttpGet("ViewAllUser")]
        public async Task<IActionResult> ViewAllUser( [FromQuery] int pageSize = 10,[FromQuery] int pageNumber = 1, [FromQuery] string sortDirection = "ASC", [FromQuery] string searchKey = "", [FromQuery] bool download = false)
        {
            try
            {
                var (users, totalCount) = await _repository.ViewAllUserAsync(pageSize, pageNumber, sortDirection, searchKey);

                if (users == null || !users.Any())
                {
                    return NotFound(new { status = "Error", statusCode = 404, message = "No users found." });
                }

                if (download)
                {
                    var pdfBytes = _repository.GeneratePdf(users);
                    return File(pdfBytes, "application/pdf", "UserList.pdf");
                }

                return Ok(new
                {
                    message = "User data retrieved successfully",
                    data = users,
                    pagination = new
                    {
                        totalCount,
                        pageSize,
                        pageNumber,
                        totalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error",
                    statusCode = 500,
                    message = "Failed to retrieve user data",
                    error = ex.Message
                });
            }
        }


        [HttpPost("AddUser")]
        public async Task<IActionResult> AddUser([FromForm] ChitAddModel register, IFormFile file)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            Cryptography cryptography = new Cryptography();
            string encryptedPassword = cryptography.Encryption(register.Password, _key);
            string encryptedConfirmPassword = cryptography.Encryption(register.ConfirmPassword, _key);
            register.Password = encryptedPassword;

            string filePath = null;

            if (file != null && file.Length > 0)
            {
                var extension = Path.GetExtension(file.FileName).ToLower();

                if (extension == ".dwg")
                {
                  
                    var accessToken = await _repository.GetForgeAccessToken();
                    var objectId = await _repository.UploadToForge(accessToken, file);
                    var urn = await _repository.TranslateToViewable(accessToken, objectId);

                    
                    filePath = $"https://viewer.autodesk.com/viewers/latest/viewer3D.min.js?urn={urn}";
                }
                else
                {
                    // 📁 Local file upload for other file types
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    string localPath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(localPath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    filePath = "http://localhost:5008/uploads/" + Path.GetFileName(localPath);
                }
            }

            try
            {
                var user = new UserModel
                {
                    FirstName = register.FirstName,
                    LastName = register.LastName,
                    Email = register.Email,
                    Password = encryptedPassword,
                    PhoneNumber = register.PhoneNumber,
                    Address = register.Address,
                    ConfirmPassword = encryptedConfirmPassword,
                    ImagePath = filePath 
                };

                var registeredUser = await _repository.AddUserAsync(user, register.ChitId);

                return Ok(new { message = "User Added Successfully", user = registeredUser });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error",
                    statusCode = 500,
                    message = "AddUser failed",
                    error = ex.Message
                });
            }
        }




        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var user = await _repository.GetUserByIdAsync(id);
                if (user == null)
                {
                    return NotFound(new { status = "Error", statusCode = 404, message = "User not found" });
                }

                return Ok(new { message = "User data retrieved successfully", User = user });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error",
                    statusCode = 500,
                    message = "Failed to retrieve user profile",
                    error = ex.Message
                });
            }
        }

        [HttpPut("UpdateUser")]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateModel updateUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var existingUser = await _repository.GetUserByIdAsync(updateUser.ID);
                if (existingUser == null)
                {
                    return NotFound(new { status = "Error", statusCode = 404, message = "User not found" });
                }            

                var updatedUser = await _repository.UpdateUserAsync(updateUser);

                return Ok(new { message = "User updated successfully", user = updatedUser });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error", statusCode = 500,message = "Update failed",error = ex.Message
                });
            }
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            try
            {
                var existingUser = await _repository.GetUserByIdAsync(id);
                if (existingUser == null)
                {
                    return NotFound(new { status = "Error", statusCode = 404, message = "User not found" });
                }

                await _repository.DeleteUserAsync(id);

                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    status = "Error",statusCode = 500,message = "Delete failed",error = ex.Message
                });
            }
        }   

    }
}
