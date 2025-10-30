using EcommerceApi.DTO;
using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Repositorys.Category
{
    public class Repocatgeory : IRepocategory
    {
        private readonly AppDbContext _context;
        public Repocatgeory(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }



        public async Task AddCategory(categorydto categorydto)
        {
            var categoriee = new Categoriee
            {
                Name = categorydto.Name,
            };
            _context.Categoriees.Add(categoriee);
            await _context.SaveChangesAsync();
        }



        public async Task<List<CatgoryDtoGet>> getall()
        {
            var res = await _context.Categoriees.Include(x => x.SubCategoriees).Select(x => new CatgoryDtoGet
            {
                Name = x.Name,
                SubCategoriees = x.SubCategoriees.Select(s => new subcategorydto
                {
                    Name = s.Name,
                    CategoryId = s.CategoryId,
                }).ToList(),
            }).ToListAsync();
            
            return res;
        }


        public async Task<CatgoryDtoGet> GetById(int id)
        {
            var res=await _context.Categoriees.Include(x=>x.SubCategoriees).Select(x=>new CatgoryDtoGet
            {
                Name = x.Name,
                SubCategoriees = x.SubCategoriees.Select(s => new subcategorydto
                {
                    Name = s.Name,
                    CategoryId = s.CategoryId,
                }).ToList(),
            }).FirstOrDefaultAsync();
            return res;
        }


        public async Task Updatecategory(int id,categorydto dto)
        {
            var res=await _context.Categoriees.FirstOrDefaultAsync(x=>x.Id== id);
            if (res != null)
            {
                res.Name=dto.Name;
            }
            _context.Categoriees.UpdateRange(res);
            _context.SaveChanges();

        }


        public async Task DeleteById(int id)
        {
            var res=await _context.Categoriees.FindAsync(id);
            if (res != null)
            {
                _context.Categoriees.RemoveRange(res);
                _context.SaveChanges(); 
            }
        }

    }
}
