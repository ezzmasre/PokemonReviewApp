using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface IPokemonCategory
    {
        bool PostNewCategoreyPokemon(int categoryId,int PokemonId);
       ICollection<PokemonCategory> getall();


    }
}
