using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewerDtoFolder;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class ReviewerRepo : IReviewerRepo
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public ReviewerRepo(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        }
        public Reviewer GetById(int id)
        {
            return _context.Reviewers.Where(q=>q.id==id).Include(p=>p.Reviews).FirstOrDefault();
        }

        public ICollection<Reviewer> GetReviewer()
        {
            return _context.Reviewers.ToList();        }

        public ICollection<Review> GetReviewerByreviewID(int reviewid)
        {
            return _context.Reviews.Where(q => q.Reviewer.id == reviewid).ToList();        }

        public bool PostNewReviewer(Reviewer reviewer)
        {
            var d = _context.Reviewers.Add(reviewer);
            return save();
        }

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdateReviewer(ReviewerPostDto reviewerPostDto, int id)
        {
            var FindReviewer = _context.Reviewers.Find(id);
            _mapper.Map(reviewerPostDto, FindReviewer);
            return save();
        }
    }
}
