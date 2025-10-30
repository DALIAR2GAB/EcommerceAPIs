using EcommerceApi.DTO;
using EcommerceApi.Repositorys.Category;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly IRepocategory _repo;
        public CategoryController(IRepocategory repocategory)
        {
            _repo = repocategory;
        }


        [HttpPost("Add Category")]
        public async Task<IActionResult> AddCategry(categorydto dto)
        {
            try
            {

               await _repo.AddCategory(dto);
                return Ok(dto);

            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
        }

        [Authorize]
        [HttpGet("Get All Catgory")]
        public async Task<IActionResult> Getall()
        {
            try
            {
                var res = await _repo.getall();
                if (res == null || res.Count == 0)
                {
                    return NotFound("No categories found.");
                }
                return Ok(res);
            }catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Get By Id")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var res = await _repo.GetById(id);
                if (res == null)
                {
                    return NotFound("Category not found.");
                }
                return Ok(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("Update Category")]
        public async Task<IActionResult> UpdateCategory(int id, categorydto dto)
        {
            try
            {
                await _repo.Updatecategory(id, dto);
                return Ok("Category updated successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("Delete By Id")]
        public async Task<IActionResult> Deltet(int id)
        {
            try
            {

                await _repo.DeleteById(id);
                return Ok("Deleted succ");
            }catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
