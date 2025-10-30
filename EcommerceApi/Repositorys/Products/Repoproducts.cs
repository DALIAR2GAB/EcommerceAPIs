using EcommerceApi.DTO;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositorys.Products
{
    public class Repoproducts : IRepoproducts
    {
        private readonly AppDbContext _context;
        public Repoproducts(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }


        public async Task AddProduct(ProductDtopost dto)
        {
            Product product1 = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Imagep = dto.Imagep,
                SubCategoryId=dto.SubCategoryId,                
                

            };
            _context.Products.Add(product1);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ProductDtoGet>> GetAll()
        {
            var res = await _context.Products.Select(x => new ProductDtoGet
            {
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Imagep = x.Imagep,
                SubCategoryId = x.SubCategoryId,
                
            }).ToListAsync();
            return res;
        }
        public async Task<ProductDtoGet> GetById(int id)
        {
            var product = await _context.Products
                .Where(x => x.Id == id)
                .Select(x => new ProductDtoGet
                {
                    Name = x.Name,
                    Description = x.Description,
                    Price = x.Price,
                    Imagep = x.Imagep,
                    SubCategoryId = x.SubCategoryId,

                }).FirstOrDefaultAsync();

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            return product;
        }   

        public async Task  UpdateProduct(int id, ProductDtopost dto)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Imagep = dto.Imagep;
            product.SubCategoryId = dto.SubCategoryId;

            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                throw new Exception("Product not found");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
