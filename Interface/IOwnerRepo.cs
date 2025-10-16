using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface IOwnerRepo
    {

        ICollection<Owner> GetOwner();
        Owner GetById(int id);
        ICollection<Owner> GetOwnersOfPokemons(int pokemonid);
        ICollection<Pokemon> GetPokemonOfOwner(int Ownerid);
        bool PostNewOwner(Owner owner,int CountryId);
        bool save();
        bool UpdateOwner(OwnerPostDto ownerPostDto, int id);


    }
}
