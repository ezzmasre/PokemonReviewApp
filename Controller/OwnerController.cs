using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Country;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        private readonly IOwnerRepo _ownerRepo;
        private readonly IMapper _mapper;

        public OwnerController(IOwnerRepo owner, IMapper a)
        {
            _ownerRepo = owner;
            _mapper = a;


        }
        [HttpGet]
        public IActionResult Get()
        {
            var dto = _mapper.Map<List<Ownerdto>>(_ownerRepo.GetOwner());
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);

        }

        [HttpGet("{id}")]
        public IActionResult Getbyid(int id)
        {
            var dto = _mapper.Map<Ownerdto>(_ownerRepo.GetById(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }
        [HttpGet("GetOwnerByPokemonId/{id}")]
        public IActionResult Getownerby(int id)
        {
            var dto = _mapper.Map<List<Ownerdto>>(_ownerRepo.GetOwnersOfPokemons(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }
        [HttpGet("GetPokemonByOwnerId/{id}")]

        public IActionResult GetPokemonby(int id)
        {
            var dto = _mapper.Map<List<Ownerdto>>(_ownerRepo.GetPokemonOfOwner(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult create([FromBody] OwnerPostDto ownerPostDto, [FromQuery] int CountryId)
        {
            if (ownerPostDto == null && CountryId==null)
                return BadRequest("null");

            var d = _ownerRepo.PostNewOwner (_mapper.Map<Owner>(ownerPostDto),CountryId);
            if (d)
                return Ok("succefull");
            return BadRequest("eroor");
        }

        [HttpPut("{id}")]
        public IActionResult Update([FromBody] OwnerPostDto ownerPostDto, int id)
        {
            if (ownerPostDto == null || id == null)
                return BadRequest("null");

            var d = _ownerRepo.UpdateOwner(ownerPostDto, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }

        // DELETE api/<OwnerController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
