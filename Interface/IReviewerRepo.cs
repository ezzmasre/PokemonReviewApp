using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewerDtoFolder;
using PokemonReviewApp.DTO.ReviewPostDto;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface IReviewerRepo
    {
        ICollection<Reviewer> GetReviewer();
        Reviewer GetById(int id);
        ICollection<Review> GetReviewerByreviewID(int reviewid);
        bool PostNewReviewer(Reviewer reviewer);
        bool save();
        bool UpdateReviewer(ReviewerPostDto reviewerPostDto, int id);

    }
}
