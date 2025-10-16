using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PokemonReviewApp.Data;
using PokemonReviewApp.DTO.Country;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Repository
{
    public class CountryRepo : ICountryRepo
    {
        private readonly DataContext _context;
        private readonly IMapper _mapper;
        public CountryRepo(DataContext dataContext, IMapper a)
        {
            _context = dataContext;
            _mapper = a;
        }
        public ICollection<Country> GetCountry()
        {
            return _context.Countries.ToList();
        }

        public Country GetCountryById(int id)
        {
            return _context.Countries.Find(id);
        }

        public Country GetCountryByOwnerId(int IdOwner)
        {
            return _context.Owners.Where(q => q.id == IdOwner).Select(p => p.Country).FirstOrDefault();

        }

        public ICollection<Owner> GetOwnerFromCountry(int id)
        {
            return _context.Owners.Where(q => q.Country.id == id).ToList();
        }

        public bool PostNewCountry(Country country)
        {
            _context.Countries.Add(country);
            return
                save();
        }

        public bool save()
        {
            var v = _context.SaveChanges();
            return v > 0 ? true : false;
        }

        public bool UpdateCountry(CountryPostDto country, int id)
        {
            var Findcountry = _context.Countries.Find(id);
            _mapper.Map(country, Findcountry);
            return save();
        }
    }
}
