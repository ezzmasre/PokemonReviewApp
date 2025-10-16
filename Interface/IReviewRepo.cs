using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewPostDto;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface IReviewRepo
    {
        ICollection<Review> GetReview();
        Review GetById(int id);
        ICollection<Review> GetReviewByPokemonID(int pokemonid);
        bool PostNewReview(Review review,int ReviewerId,int PokemonId);
        bool save();
        bool UpdateReview(ReviewPostDto reviewPostDto, int id);

    }
}
