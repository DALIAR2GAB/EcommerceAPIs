using EcommerceApi.DTO;
using EcommerceApi.Repositorys.Subcatgoryiees;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCtegoryController : ControllerBase
    {
        private readonly IReposubcatgory _repo;
        public SubCtegoryController(IReposubcatgory reposubcatgory)
        {
            _repo = reposubcatgory;
        }


        [HttpPost("Add subcatgeory")]
        public async Task<IActionResult> addsub(subcategorydto dto)
        {
            try
            {
                await _repo.AddSubCategory(dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get All Subcatgeory")]
        public async Task<IActionResult> Getall()
        {
            try
            {
                var res = await _repo.GetAll();
                if (res == null || res.Count == 0)
                {
                    return NotFound("No subcategories found.");
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("Get By Id")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var res = await _repo.getbyid(id);
                if (res == null)
                {
                    return NotFound("Subcategory not found.");
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("Update Subcatgeory")]
        public async Task<IActionResult> update(int id, subcategorydto dto)
        {
            try
            {
                await _repo.UpdateSubCategory(id, dto);
                return Ok(dto);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpDelete("Delete By Id")]
        public async Task<IActionResult> DeleteById(int id)
        {
            try
            {
                await _repo.DeleteById(id);
                return Ok("Subcategory deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
    }
}
