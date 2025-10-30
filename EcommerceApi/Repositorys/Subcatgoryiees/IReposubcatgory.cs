using EcommerceApi.DTO;
using EcommerceApi.Models;

namespace EcommerceApi.Repositorys.Subcatgoryiees
{
    public interface IReposubcatgory
    {
        Task AddSubCategory(subcategorydto dto);
        Task<List<subcatgorydtoget>> GetAll();

        Task<subcatgorydtoget> getbyid(int id);
        Task UpdateSubCategory(int id, subcategorydto dto);
        Task DeleteById(int id);



    }
}
