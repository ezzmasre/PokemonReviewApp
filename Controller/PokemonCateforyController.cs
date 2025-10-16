using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PokemonCateforyController : ControllerBase
    {
     private readonly IPokemonCategory _pokemonCategory;

    public PokemonCateforyController(IPokemonCategory pokemonCategory)
    {
        _pokemonCategory = pokemonCategory;
        


    }
    [HttpGet]
        public IActionResult Get()
        {
            return Ok(_pokemonCategory.getall());
        }

      

        [HttpPost]
        public IActionResult Post([FromQuery] int CategoryId,int PokemonID )
        {
            _pokemonCategory.PostNewCategoreyPokemon(CategoryId, PokemonID);
            return Ok("succfull");


        }

    }
}
