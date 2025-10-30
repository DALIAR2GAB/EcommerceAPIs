using EcommerceApi.DTO;
using EcommerceApi.Repositorys.Register;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly IReporegister _repo;
        public RegisterController(IReporegister reporegister)
        {
            _repo = reporegister;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> Reg(registerdto dto)
        {
            if (dto.ProfileImage == null || dto.ProfileImage.Length == 0)
            {
                return BadRequest("No image uploaded.");
            }

            try
            {
                await _repo.Register(dto);
                return Ok("تم التسجيل بنجاح ✅");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في الخادم: {ex.Message}");
            }
        }



        [HttpPost("activate")]
        public async Task<IActionResult> ActivateAccount([FromQuery] string code)
        {
            var result = await _repo.ActivateUserAsync(code);
            if (!result)
                return NotFound("Invalid code");

            return Ok("Account activated successfully");
        }

        [HttpGet("getallmembers")]
        public async Task<IActionResult> GetAllMembers()
        {
            try
            {
                var members = await _repo.getallmembers();
                return Ok(members);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"خطأ في الخادم: {ex.Message}");
            }
        }

    }
}
