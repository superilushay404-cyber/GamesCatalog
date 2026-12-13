namespace GamesCatalog
{
    internal class Account
    {
        public Account(string name, float balance)
        {
            Name = name;
            Balance = balance;
        }

        public string Name { get; set; }

        public float Balance { get; set; }

        public List<Game> OwnedGames = new List<Game>();

        public List<Game> Wishlist = new List<Game>();

        public List<PurchaseInfo> History = new List<PurchaseInfo>();

        public List<Game> DownloadedGames = new List<Game>();

        // добавить дату рождения и проверку возраста, чтобы пользователь не мог купить игру с возрастным рейтингом выше его возраста
    }
}
