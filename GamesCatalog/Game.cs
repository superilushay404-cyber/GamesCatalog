using System.Diagnostics;

namespace GamesCatalog
{
    internal class Game
    {

        public Game(int price, string name, string description, string genre, string dateRelease, string size, int ageRating)
        {
            Price = price;
            Name = name;
            Description = description;
            Genre = genre;
            DateRelease = dateRelease;
            Size = size;
            AgeRating = ageRating;
        }

        public float Price { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Genre { get; set; }

        public string DateRelease { get; set; }

        public string Size { get; set; }

        public int AgeRating { get; set; }

        public int Discount { get; set; } = 0;

        public List<Comment> Comments { get; set; } = new List<Comment>();

        public Stopwatch TotalSpentTime { get; set; } = new Stopwatch();
    }
}
