using CardProject.Common;
using CardProject.Models;
using CardProject.Respository;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc;
using CardProject.Module;
using Microsoft.Win32;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CardProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChitController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ChitRepository _repository;
        public ChitController(IConfiguration configuration, ChitRepository repository)
        {
            _configuration = configuration;
            _repository = repository;          
        }

        [HttpPost("InsertorUpdatechit")]
        public IActionResult InsertUpdatechit([FromBody] ChitModel addchit)
        {            
            var chit = new ChitModel
            {
                Id = addchit.Id,
                ChitName = addchit.ChitName,
                ChitAmount = addchit.ChitAmount,
                BidDate = addchit.BidDate,
                ChitStartDate = addchit.ChitStartDate,
                ChitEndDate = addchit.ChitEndDate,
                NumberOfMonth = addchit.NumberOfMonth,
                NofMember = addchit.NofMember,
                CompanyChit = addchit.CompanyChit,
            };

            var registeredUser = _repository.InsertUpdatechit(chit);


            if (registeredUser != null)
            {
                if (addchit.Id > 0)
                {
                    return Ok(new { status = "Success", message = "Chit Updated SuccessfulLy", chit });
                }
                else
                {
                    return Ok(new { status = "Success", message = "Chit Insert SuccessfulLy",chit});
                }
            }
            else
                return BadRequest(new { Status = "Error", message = "Issue while save or update values" });
        }




		[HttpGet("ViewAllChit")]
        public  IActionResult ViewAllChit()
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
				ChitRepository _chitDetailService = new ChitRepository(_configuration);
				var chitDetail = _chitDetailService.ViewAllChitAsync();
                
                if (chitDetail == null)
                {
                    return NotFound(new { status = "Error", statusCode = 404, message = "User profile not found" });
                }

				return Ok(new { message = "Chit retrieved successfully", chits=chitDetail });
				//return Ok(chits=chitDetail);
			}
			catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { status = "Error", statusCode = 500, message = "Failed to retrieve chit", error = ex.Message });
            }
        }
    }
}
