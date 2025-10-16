using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.DTO.Pokemon;
using PokemonReviewApp.Interface;
using PokemonReviewApp.Models;
using PokemonReviewApp.Repository;



namespace PokemonReviewApp.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryRepository _iCategoryRepository;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryRepository categoryRepository, IMapper a)
        {
            _iCategoryRepository = categoryRepository;
            _mapper = a;


        }

        [HttpGet]
        public IActionResult Get()
        {
            var dto = _mapper.Map<List<CategoryDto>>(_iCategoryRepository.Get());
            return Ok(dto);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            return Ok(_mapper.Map<CategoryDto>(_iCategoryRepository.GetCategoryById(id)));
        }

        [HttpGet("pokemon/{categoryid}")]
        public IActionResult GetPokemonById(int categoryid)
        {
            var dto = _mapper.Map<List<PokemonDto>>(_iCategoryRepository.GetPokemonByCategorys(categoryid));
            return Ok(dto);
        }
        [HttpPost]
        public IActionResult create([FromBody] CategoryPostDto categoryPost)
        {
            if (categoryPost == null)
                return BadRequest("null");

            var d = _iCategoryRepository.PostNewCategory(_mapper.Map<Category>(categoryPost));
            if (d)
                return Ok("succefull");
            return BadRequest("eroor");
        }
        [HttpPut("{id}")]
        public IActionResult Update([FromBody] CategoryPostDto categoryPost, int id)
        {
            if (categoryPost == null || id == null)
                return BadRequest("null");

            var d = _iCategoryRepository.UpdateCategory(categoryPost, id);
            if (d)
                return Ok("Update succefull");
            return BadRequest("eroor");


        }
    }
}
