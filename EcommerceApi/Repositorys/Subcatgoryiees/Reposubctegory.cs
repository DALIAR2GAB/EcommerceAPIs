using EcommerceApi.DTO;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositorys.Subcatgoryiees
{
    public class Reposubctegory : IReposubcatgory
    {
        private readonly AppDbContext _context;
        public Reposubctegory(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task AddSubCategory(subcategorydto dto)
        {
            SubCategoriee add = new SubCategoriee
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
            };
            _context.SubCategoriees.Add(add);
            await _context.SaveChangesAsync();
        }


        public async Task<List<subcatgorydtoget>> GetAll()
        {
            var res = await _context.SubCategoriees.Include(x => x.Category).Select(x => new subcatgorydtoget
            {
                CategoryId = x.CategoryId,
                Category=new categorydto
                {
                    Name = x.Category.Name,
                },
                Name = x.Name,
                Products = x.Products.Select(p => new productdto3
                {
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description,
                    Imagep = p.Imagep,
                }).ToList()
            }).ToListAsync(); 
            return res;
        }

        public async Task<subcatgorydtoget> getbyid(int id)
        {
            var res = await _context.SubCategoriees.Include(x => x.Category).Where(x=>x.Id==id).Select(x=>new subcatgorydtoget
            {

                CategoryId = x.CategoryId,
                Category = new categorydto
                {
                    Name = x.Category.Name,
                },
                Name = x.Name,
                Products = x.Products.Select(p => new productdto3
                {
                    Name = p.Name,
                    Price = p.Price,
                    Description = p.Description,
                    Imagep = p.Imagep,
                }).ToList()
            }).FirstOrDefaultAsync();
            return res;
        }

        public async Task UpdateSubCategory(int id, subcategorydto dto)
        {
            var res = await _context.SubCategoriees.FirstOrDefaultAsync(x => x.Id == id);
            if (res != null)
            {
                res.Name = dto.Name;
                res.CategoryId = dto.CategoryId;
            }
            _context.SubCategoriees.UpdateRange(res);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteById(int id)
        {
            var res = await _context.SubCategoriees.FindAsync(id);
            if (res != null)
            {
                _context.SubCategoriees.Remove(res);
                await _context.SaveChangesAsync();
            }
        }
    }
}
