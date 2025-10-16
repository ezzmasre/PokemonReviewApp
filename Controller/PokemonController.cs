using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.Pokemon;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Mapper;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;


namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonController : ControllerBase
    {
        private readonly IPokemonRepository _pokemonRepository;
        private readonly IMapper _mapper;


        public PokemonController(IPokemonRepository pokemonRepository, IMapper a)
        {
            this._pokemonRepository = pokemonRepository;
            _mapper = a;
        }
        // GET: api/<PokemonController>
        [HttpGet]
        public IActionResult Get()
        {
            var model = _pokemonRepository.GetPokemons();
            if (model.IsNullOrEmpty())
                return BadRequest("bad");
            var dto = _mapper.Map<List<PokemonDto>>(model);
            return Ok(dto);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var model = _pokemonRepository.GetPokemonById(id);
            if(model==null)
                return BadRequest("bad");
            var dto = _mapper.Map<PokemonDto>(model);
            return Ok(dto);
        }
        [HttpGet("PokemonExixts/{id}")]

        public IActionResult PokemonExixts(int id)
        {
            var model = _pokemonRepository.IfPokemonExists(id);
            if (!model )
                return BadRequest("The pokemon not exixts");
            return Ok(_pokemonRepository.GetPokemonById(id)) ;
        }


        // POST api/<PokemonController>
        [HttpPost]
        public IActionResult Post([FromBody] PokemonPostDto pokemonPostDto)
        {
            var check=_pokemonRepository.PostNewPokemon(_mapper.Map<Pokemon>(pokemonPostDto));
            if (check)
                return BadRequest("eorre");
            return Ok("succfull");


        }

        // PUT api/<PokemonController>/5
        [HttpPut("{id}")]
        public IActionResult Update([FromBody] PokemonPostDto pokemonPostDto, int id)
        {
            if (pokemonPostDto == null || id == null)
                return BadRequest("null");

            var d = _pokemonRepository.UpdatePokemon(pokemonPostDto, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }

        // DELETE api/<PokemonController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
