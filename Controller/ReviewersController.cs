using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTO.Owner;
using PokemonReviewApp.DTO.ReviewDto;
using PokemonReviewApp.DTO.ReviewerDto;
using PokemonReviewApp.DTO.ReviewerDtoFolder;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewersController : ControllerBase
    {
        private readonly IReviewerRepo _IReviewerRepo;
        private readonly IMapper _mapper;

        public ReviewersController(IReviewerRepo ReviewerRepo, IMapper a)
        {
            _IReviewerRepo = ReviewerRepo;
            _mapper = a;


        }
        [HttpGet]
        public IActionResult Get()
        {
            var dto = _mapper.Map<List<ReviewerDto>>(_IReviewerRepo.GetReviewer());
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);

        }

        [HttpGet("{id}")]
        public IActionResult Getbyid(int id)
        {
            var dto = _mapper.Map<ReviewDto>(_IReviewerRepo.GetById(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }
        [HttpGet("GetReviewerByreviewID/{id}")]
        public IActionResult GetReviewerByreviewIDGetownerby(int id)
        {
            var dto =_mapper.Map<List<ReviewDto>>(  _IReviewerRepo.GetReviewerByreviewID(id));
            if (dto == null)
                return BadRequest("nothing");
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult Post([FromBody] ReviewerPostDto reviewerPostDto)
        {
            if (reviewerPostDto == null)
                return BadRequest("is null");
            var check=_IReviewerRepo.PostNewReviewer(_mapper.Map<Reviewer>(reviewerPostDto));
            if (check)
                return Ok("succfull");
            return BadRequest("reror in database");

        }


        [HttpPut("{id}")]
        public IActionResult Update([FromBody] ReviewerPostDto reviewerPostDto, int id)
        {
            if (reviewerPostDto == null || id == null)
                return BadRequest("null");

            var d = _IReviewerRepo.UpdateReviewer(reviewerPostDto, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }

        // DELETE api/<ReviewersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
