namespace PokemonReviewApp.Models
{
    public class Pokemon
    {
        public int id { get; set; }
        public string  Name { get; set; }

        public DateTime Birthday { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<PokemonCategory> PokemonCategories { get; set; }

        public ICollection<PokemonOwner> PokemonOwners { get; set; }





    }
}
