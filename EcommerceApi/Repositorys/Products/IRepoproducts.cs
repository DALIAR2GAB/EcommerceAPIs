using EcommerceApi.DTO;

namespace EcommerceApi.Repositorys.Products
{
    public interface IRepoproducts
    {
        Task AddProduct(ProductDtopost dto);
        Task<List<ProductDtoGet>> GetAll();
        Task<ProductDtoGet> GetById(int id);
        Task UpdateProduct(int id, ProductDtopost dto);
        Task DeleteProduct(int id);


    }
}
