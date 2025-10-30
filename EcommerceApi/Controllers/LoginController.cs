using EcommerceApi.DTO;
using EcommerceApi.Repositorys.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IRepologin _repo;
        public LoginController(IRepologin repologin)
        {
            _repo = repologin;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                var result = await _repo.Login(dto);
                return Ok(result); // "Login Success"
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    

}
}
