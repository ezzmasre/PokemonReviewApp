using AutoMapper;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class OwnerRepo : IOwnerRepo
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public OwnerRepo(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        }
        public Owner GetById(int id)
        {
            return _context.Owners.Find(id);
        }

        public ICollection<Owner> GetOwner()
        {
            return _context.Owners.ToList();
        }

        public ICollection<Owner> GetOwnersOfPokemons(int pokemonid)
        {
            return _context.PokemonOwners.Where(p=>p.PokemonId==pokemonid).Select(s=>s.Owner).ToList();
        }

        public ICollection<Pokemon> GetPokemonOfOwner(int Ownerid)
        {
            return _context.PokemonOwners.Where(p => p.OwnerId == Ownerid).Select(s => s.Pokemon).ToList();
        }

        public bool PostNewOwner(Owner owner, int CountryId)
        {
            var country = _context.Countries.Find(CountryId);
            owner.Country = country;
            _context.Owners.Add(owner);
            return save();
           
        }

        

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdateOwner(OwnerPostDto ownerPostDto, int id)
        {
            var FindOwner = _context.Owners.Find(id);
            _mapper.Map(ownerPostDto, FindOwner);
            return save();
        }
    }
}
