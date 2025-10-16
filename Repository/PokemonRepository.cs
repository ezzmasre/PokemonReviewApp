using AutoMapper;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.Pokemon;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class PokemonRepository:IPokemonRepository
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public PokemonRepository(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        }

        public ICollection<Pokemon> GetPokemons()
        {
            return _context.Pokemons.OrderBy(p=>p.id).ToList();
        }

        public bool PostNewPokemon(Pokemon pokemon)
        {
            _context.Pokemons.Add(pokemon);
            return save();
        }

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdatePokemon(PokemonPostDto pokemonPostDto, int id)
        {
            var Findpokemon = _context.Pokemons.Find(id);
            _mapper.Map(pokemonPostDto, Findpokemon);
            return save();
        }

        Pokemon IPokemonRepository.GetPokemonById(int id)
        {

           return _context.Pokemons.Find(id);
        }

        bool IPokemonRepository.IfPokemonExists(int id)
        {
            return _context.Pokemons.Any(p => p.id == id);
        }
    }
}
