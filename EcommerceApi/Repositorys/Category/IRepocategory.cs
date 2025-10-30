using EcommerceApi.DTO;
using EcommerceApi.Models;

namespace EcommerceApi.Repositorys.Category
{
    public interface IRepocategory
    {
        Task AddCategory(categorydto categorydto);

        Task<List<CatgoryDtoGet>> getall();
        Task<CatgoryDtoGet> GetById(int id);

        Task Updatecategory(int id, categorydto dto);

        Task DeleteById(int id);


    }
}
