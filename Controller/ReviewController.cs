using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewPostDto;
using PokemonReviewApp.DTO.ReviewDto;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewRepo _ReviewRepo;
        private readonly IMapper _mapper;

        public ReviewController(IReviewRepo ReviewRepo, IMapper a)
        {
            _ReviewRepo = ReviewRepo;
            _mapper = a;


        }
        [HttpGet]
        public IActionResult Get()
        {
            var dto = _mapper.Map<List<ReviewDto>>(_ReviewRepo.GetReview());
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);

        }

        [HttpGet("{id}")]
        public IActionResult Getbyid(int id)
        {
            var dto = _mapper.Map<ReviewDto>(_ReviewRepo.GetById(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }
        [HttpGet("GetReviewsByPokemonId/{id}")]
        public IActionResult Getownerby(int id)
        {
            var dto = _mapper.Map<List<ReviewDto>>(_ReviewRepo.GetReviewByPokemonID(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult create([FromBody] ReviewPostDto reviewPostDto, [FromQuery] int PokemonId,int ReviewerId)
        {
            if (reviewPostDto == null || PokemonId == null || ReviewerId == null)
                return BadRequest("null");

            var d = _ReviewRepo.PostNewReview(_mapper.Map<Review>(reviewPostDto), ReviewerId ,PokemonId);
            if (d)
                return Ok("succefull");
            return BadRequest("eroor");
        }

        // PUT api/<ReviewController>/5
        [HttpPut("{id}")]
        public IActionResult Update([FromBody] ReviewPostDto reviewPostDto, int id)
        {
            if (reviewPostDto == null || id == null)
                return BadRequest("null");

            var d = _ReviewRepo.UpdateReview(reviewPostDto, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }

        // DELETE api/<ReviewController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
