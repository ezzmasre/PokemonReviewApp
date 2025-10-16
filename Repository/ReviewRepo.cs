using AutoMapper;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewPostDto;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class ReviewRepo : IReviewRepo
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public ReviewRepo(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        }
        public Review GetById(int id)
        {
            return _context.Reviews.Find(id);
        }

        public ICollection<Review> GetReview()
        {
            return _context.Reviews.ToList();        }

        public ICollection<Review> GetReviewByPokemonID(int pokemonid)
        {
            return _context.Reviews.Where(q => q.Pokemon.id == pokemonid).ToList();
        }

        public bool PostNewReview(Review review, int ReviewerId, int PokemonId)
        {
            var reviewer = _context.Reviewers.Find(ReviewerId);
            var pokemon = _context.Pokemons.Find(PokemonId);
            review.Pokemon = pokemon;
            review.Reviewer = reviewer;
            _context.Add(review);
            return save();


        }

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdateReview(ReviewPostDto reviewPostDto, int id)
        {
            var Findreview = _context.Reviews.Find(id);
            _mapper.Map(reviewPostDto, Findreview);
            return save();
        }
    }
}
