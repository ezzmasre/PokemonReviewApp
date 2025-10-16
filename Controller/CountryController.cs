using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Country;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryRepo _Icountry;
        private readonly IMapper _mapper;

        public CountryController(ICountryRepo categoryRepository, IMapper a)
        {
            _Icountry = categoryRepository;
            _mapper = a;


        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_mapper.Map <List<CountryDto >>( _Icountry.GetCountry()));
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_mapper.Map < CountryDto > (_Icountry.GetCountryById(id)));
        }
        [HttpGet("GetCountryByOwnerId/{id}")]
        public IActionResult GetCountryByOwnerId(int id)
        {
            return Ok(_mapper.Map<CountryDto>(_Icountry.GetCountryByOwnerId(id)));
        }
        [HttpGet("GetOwnerFromCountry/{id}")]
        public IActionResult GetOwnerFromCountry(int id)
        {
            return Ok(_Icountry.GetOwnerFromCountry(id));

        }
        [HttpPost]
        public IActionResult create([FromBody]  CountryPostDto countryPostDto)
        {
            if (countryPostDto == null)
                return BadRequest("null");

            var d = _Icountry.PostNewCountry (_mapper.Map<Country>(countryPostDto));
            if (d)
                return Ok("succefull");
            return BadRequest("eroor");
        }
        [HttpPut("{id}")]
        public IActionResult Update([FromBody] CountryPostDto countryPostDto, int id)
        {
            if (countryPostDto == null || id == null)
                return BadRequest("null");

            var d = _Icountry.UpdateCountry(countryPostDto, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }

    }
}
