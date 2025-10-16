
using PokemonReviewApp.Models;

namespace PokemonReviewApp.DTO.ReviewerDto
{
    public class ReviewerDto
    {
        public int id { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public ICollection<Review> Reviews { get; set; }

    }
}
