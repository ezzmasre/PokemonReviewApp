using AutoMapper;
using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Country;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.Pokemon;
using PokemonReviewApp.DTO.ReviewPostDto;
using PokemonReviewApp.DTO.ReviewDto;
using PokemonReviewApp.DTO.ReviewerDto;
using PokemonReviewApp.Models;
using PokemonReviewApp.DTO.ReviewerDtoFolder;

namespace PokemonReviewApp.Mapper
{
    public class MapperFunctions:Profile
    {
        public MapperFunctions()
        {
            CreateMap<Pokemon, PokemonDto>();
            CreateMap<PokemonPostDto, Pokemon>();



            CreateMap<Category, CategoryDto>();
            CreateMap<CategoryPostDto, Category>();

            CreateMap<Country, CountryDto>();
            CreateMap<CountryPostDto, Country>();

            CreateMap<Owner, Ownerdto>();
            CreateMap<OwnerPostDto, Owner>();

            CreateMap<Review, ReviewDto>();
            CreateMap<ReviewPostDto, Review>();




            CreateMap<Reviewer, ReviewerDto>();
            CreateMap<ReviewerPostDto, Reviewer>();





        }
    }
}
