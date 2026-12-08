namespace GamesCatalog
{
    internal class Game
    {

        public Game(int price, string name, string description, string genre, string dateRelease, string size, int ageRating, float averageRating)
        {
            Price = price;
            Name = name;
            Description = description;
            Genre = genre;
            DateRelease = dateRelease;
            Size = size;
            AgeRating = ageRating;
            AverageRating = averageRating;
        }

        public int Price { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Genre { get; set; }

        public string DateRelease { get; set; }

        public string Size { get; set; }

        public int AgeRating { get; set; }

        public float AverageRating { get; set; }
    }
}
