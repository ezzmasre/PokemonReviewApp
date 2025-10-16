using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Country;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface ICountryRepo
    {
        ICollection<Country> GetCountry();
        Country GetCountryById(int id);
        Country GetCountryByOwnerId(int IdOwner);
        ICollection<Owner> GetOwnerFromCountry(int id);
        bool PostNewCountry(Country country);
        bool save();
        bool UpdateCountry(CountryPostDto country, int id);

    }
}
