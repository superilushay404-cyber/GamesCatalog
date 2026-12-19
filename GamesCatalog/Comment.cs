namespace GamesCatalog
{
    internal class Comment
    {
        public Comment(Account user, string text, int rating)
        {
            User = user;
            Text = text;
            Rating = rating;
        }

        public Account User { get; set; }

        public string Text { get; set; }

        public int Rating { get; set; }
    }
}
