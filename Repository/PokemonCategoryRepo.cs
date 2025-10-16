using AutoMapper;
using PokemonReviewApp.Data;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class PokemonCategoryRepo : IPokemonCategory
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
       


        public PokemonCategoryRepo(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        
        }

        public ICollection<PokemonCategory> getall()
        {
            return _context.PokemonCategories .ToList();  
        }

        public bool PostNewCategoreyPokemon(int categoryId, int PokemonId)
        {
            var cate = _context.Categories.Find(categoryId);
            var poke = _context.Pokemons.Find(PokemonId);
            PokemonCategory pokemonCategory = new PokemonCategory
            {
                CategoryId = categoryId,
                PokemonId = PokemonId,
                Category = cate,
                Pokemon = poke
            };
            _context.PokemonCategories.Add(pokemonCategory);
            return save();



        }
        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }
    }
}
