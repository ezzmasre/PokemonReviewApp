using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;

        public CategoryRepository(DataContext dataContext, IMapper a )
        {
            _context = dataContext;
            _mapper = a;
        }
        public ICollection<Category> Get()
        {
            return _context.Categories.ToList();
        }

        public Category GetCategoryById(int id)
        {
           return _context.Categories.Find(id);
        }

        public ICollection< Pokemon> GetPokemonByCategorys(int CategoryId)
        {
           return _context.PokemonCategories.Where(p=>p.CategoryId==CategoryId).Select(p=>p.Pokemon).ToList();
        }

        public bool PostNewCategory(Category category)
        {
            _context.Categories.Add(category);
            return save();
        }

      

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdateCategory(CategoryPostDto category,int id)
        {
            var FindCateory=_context.Categories.Find(id);
            _mapper.Map( category,FindCateory);
            return save();
        }

        
    }
}
