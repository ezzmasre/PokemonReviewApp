using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.Pokemon;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface IPokemonRepository
    {
        ICollection<Pokemon> GetPokemons();
        Pokemon GetPokemonById(int id);
        Boolean IfPokemonExists(int id);
        bool PostNewPokemon(Pokemon pokemon);
        bool save();
        bool UpdatePokemon(PokemonPostDto pokemonPostDto, int id);


    }
}
