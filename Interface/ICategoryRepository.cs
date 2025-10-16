using PokemonReviewApp.DTO.CategoryDto;
using PokemonReviewApp.Models;

namespace PokemonReviewApp.Interface
{
    public interface ICategoryRepository
    {
        ICollection<Category> Get();
        Category GetCategoryById(int id);
        ICollection<Pokemon> GetPokemonByCategorys(int CategoryId);
        bool PostNewCategory(Category category);
        bool save();
        bool UpdateCategory(CategoryPostDto category, int id);


    }
}
