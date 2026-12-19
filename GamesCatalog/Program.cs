using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace GamesCatalog
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Game> games = AddGame();
            List<Account> accounts = new List<Account>();

            bool continueRunning = true;

            while (continueRunning)
            {
                Printinfo();
                bool isUserInputInt = int.TryParse(Console.ReadLine(), out int userInput);

                if (isUserInputInt == true)
                {
                    if (userInput == 1)
                    {
                        foreach (Game game in games)
                        {
                            Console.WriteLine($"Price: {game.Price} Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating}");
                        }
                    }
                    else if (userInput == 2)
                    {
                        Console.WriteLine("Enter the price to search for a game");
                        bool isPriceInputInt = int.TryParse(Console.ReadLine(), out int priceInput);

                        if (isPriceInputInt == true)
                        {
                            foreach (Game game in games)
                            {
                                if (game.Price == priceInput)
                                {
                                    Console.WriteLine($"Price:  {game.Price}  Name:  {game.Name} , Description:  {game.Description} , Genre:  {game.Genre} , Release Date:  {game.DateRelease} , Size:  {game.Size} , Age Rating:  {game.AgeRating}");
                                }
                            }
                        }
                    }
                    else if (userInput == 3)
                    {
                        Console.WriteLine("Enter the genre to search for a game");
                        string genreInput = Console.ReadLine();

                        foreach (Game game in games)
                        {
                            if (game.Genre == genreInput)
                            {
                                Console.WriteLine($"Price: {game.Price} Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating}");
                            }
                        }
                    }
                    else if (userInput == 4)
                    {
                        Console.WriteLine("Enter your name");
                        string name = Console.ReadLine();
                        Console.WriteLine("Enter your balance");
                        bool isBalanceInputFloat = float.TryParse(Console.ReadLine(), out float balanceInput);

                        if (isBalanceInputFloat == true)
                        {
                            Account newAccount = new Account(name, balanceInput);
                            accounts.Add(newAccount);
                            Console.WriteLine("Account created successfully");
                        }
                    }
                    else if (userInput == 5)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter your name");
                            string name = Console.ReadLine();
                            Console.WriteLine("Enter the amount of cash to add");
                            bool isCashInputFloat = float.TryParse(Console.ReadLine(), out float cashInput);

                            if (isCashInputFloat == true)
                            {
                                Account findedAccount = GetAccountByName(accounts, name);

                                if (findedAccount != null)
                                {
                                    findedAccount.Balance += cashInput;
                                    Console.WriteLine($"Cash added successfully. New balance: {findedAccount.Balance}");
                                }
                                else
                                {
                                    Console.WriteLine("Account not found");
                                }

                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 6)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter your name");
                            string name = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, name);

                            if (findedAccount != null)
                            {
                                Console.WriteLine($"Current balance: {findedAccount.Balance}");
                            }
                            else
                            {
                                Console.WriteLine("Account not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 7)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter your name");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    findedAccount.Wishlist.Add(findedGame);
                                    Console.WriteLine("Game added to wishlist successfully");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 8)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter your name");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    if (findedAccount.Balance >= findedGame.Price - (findedGame.Price * findedGame.Discount / 100) && !findedAccount.OwnedGames.Contains(findedGame))
                                    {
                                        PurchaseInfo purchaseInfo = new PurchaseInfo(findedGame.Name, findedGame.Price, findedAccount.Balance - findedGame.Price, findedAccount.Balance);
                                        findedAccount.Balance -= findedGame.Price - (findedGame.Price * findedGame.Discount / 100);
                                        findedAccount.History.Add(purchaseInfo);
                                        findedAccount.OwnedGames.Add(findedGame);
                                        Console.WriteLine("Game purchased successfully");

                                        if (findedAccount.Wishlist.Contains(findedGame))
                                        {
                                            findedAccount.Wishlist.Remove(findedGame);
                                            Console.WriteLine("Game removed from wishlist");
                                        }
                                    }
                                    else if (findedAccount.OwnedGames.Contains(findedGame))
                                    {
                                        Console.WriteLine("You already own this game");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Not enough balance to purchase the game");
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 9)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                foreach (PurchaseInfo purchase in findedAccount.History)
                                {
                                    Console.WriteLine($"Game: {purchase.GameName}, Price: {purchase.TotalSpend}, Balance after purchase: {purchase.BalanceAfterPurchase}, Balance before purchase: {purchase.BalanceBeforePurchase}");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 10)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                int numberOfGame = 1;

                                foreach (Game game in findedAccount.OwnedGames)
                                {
                                    Console.WriteLine($"{numberOfGame}) {game.Name}");
                                    numberOfGame++;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 11)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    if (findedAccount.OwnedGames.Contains(findedGame) && !findedAccount.DownloadedGames.Contains(findedGame))
                                    {
                                        findedAccount.DownloadedGames.Add(findedGame);
                                        Console.WriteLine("Game downloaded successfully");
                                    }
                                    else if (findedAccount.OwnedGames.Contains(findedGame) && findedAccount.DownloadedGames.Contains(findedGame))
                                    {
                                        Console.WriteLine("Game is already downloaded");
                                    }
                                    else
                                    {
                                        Console.WriteLine("You don't own this game");
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 12)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    if (findedAccount.DownloadedGames.Contains(findedGame))
                                    {
                                        findedAccount.DownloadedGames.Remove(findedGame);
                                        Console.WriteLine("Game deleted successfully");
                                    }
                                    else
                                    {
                                        Console.WriteLine("You haven't download this game");
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (  userInput == 13)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine($"Current balance: {findedAccount.Balance}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 14)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    if (findedAccount.Wishlist.Contains(findedGame))
                                    {
                                        findedAccount.Wishlist.Remove(findedGame);
                                        Console.WriteLine("Game removed from wishlist successfully");
                                    }
                                    else
                                    {
                                        Console.WriteLine("This game is not in your wishlist");
                                    }
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 15)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfUser = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfUser);

                            if (findedAccount != null)
                            {
                                int numberOfGame = 1;

                                foreach (Game game in findedAccount.Wishlist)
                                {
                                    Console.WriteLine($"{numberOfGame}) {game.Name}");
                                    numberOfGame++;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 16)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of game");
                            string nameOfGame = Console.ReadLine();
                            Game findedGame = GetGameByName(games, nameOfGame);

                            if (findedGame != null)
                            {
                                Console.WriteLine("Enter discount percentage");
                                bool isDiscountInputInt = int.TryParse(Console.ReadLine(), out int discountInput);

                                if (isDiscountInputInt == true && discountInput > 0 && discountInput < 101)
                                {
                                    findedGame.Discount = discountInput;
                                    Console.WriteLine($"Discount of {discountInput}% added to the game {findedGame.Name}");
                                }
                                else if (isDiscountInputInt == true && (discountInput <= 0 || discountInput > 100))
                                {
                                    Console.WriteLine("Invalid discount percentage. Please enter a value between 1 and 100.");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid input. Please enter a valid integer for the discount percentage.");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 17)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of game");
                            string nameOfGame = Console.ReadLine();
                            Game findedGame = GetGameByName(games, nameOfGame);

                            if (findedGame != null)
                            {
                                findedGame.Discount = 0;
                                Console.WriteLine($"Discount removed from the game {findedGame.Name}");
                            }

                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 18)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Games with discount:");

                            foreach (Game game in games)
                            {
                                if (game.Discount > 0)
                                {
                                    Console.WriteLine($"Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating} Discount: {game.Discount}%");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 19)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfAccount = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfAccount);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null && findedAccount.OwnedGames.Contains(findedGame))
                                {
                                    Console.WriteLine("Enter your comment");
                                    string commentText = Console.ReadLine();
                                    Console.WriteLine("Enter your ratting (1-10)");
                                    bool isRattingInputInt = int.TryParse(Console.ReadLine(), out int rattingInput);

                                    if (isRattingInputInt == true && !string.IsNullOrEmpty(commentText) && rattingInput > 0 && rattingInput < 11)
                                    {
                                        bool hasCommented = false;

                                        for (int i = 0; i < findedGame.Comments.Count; i++)
                                        {
                                            if (findedGame.Comments[i].User.Name == findedAccount.Name)
                                            {
                                                hasCommented = true;
                                            }
                                        }

                                        if (hasCommented)
                                        {
                                            Console.WriteLine("You have already commented on this game");
                                        }
                                        else
                                        {
                                            Comment newComment = new Comment(findedAccount, commentText, rattingInput);
                                            findedGame.Comments.Add(newComment);
                                            Console.WriteLine("Comment added successfully");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Wrong input of text or ratting");
                                    }
                                }
                                else if (findedGame != null && !findedAccount.OwnedGames.Contains(findedGame))
                                {
                                    Console.WriteLine("You don't own this game");
                                }
                                else
                                {
                                    Console.WriteLine("Game not found");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 20)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of game");
                            string nameOfGame = Console.ReadLine();
                            Game findedGame = GetGameByName(games, nameOfGame);

                            if (findedGame != null)
                            {
                                Console.WriteLine($"Comments for {findedGame.Name}:");

                                foreach (Comment comment in findedGame.Comments)
                                {
                                    Console.WriteLine($"User: {comment.User.Name}, Rating: {comment.Rating}, Comment: {comment.Text}");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Game not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 21) 
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of game");
                            string nameOfGame = Console.ReadLine();
                            Game findedGame = GetGameByName(games, nameOfGame);

                            if (findedGame != null)
                            {
                                if (findedGame.Comments.Count > 0)
                                {
                                    float averageRating = 0;

                                    foreach (Comment comment in findedGame.Comments)
                                    {
                                        averageRating += comment.Rating;
                                    }

                                    averageRating /= findedGame.Comments.Count;
                                    Console.WriteLine($"Average rating for {findedGame.Name} is {averageRating}");
                                }
                                else
                                {
                                    Console.WriteLine("No comments for this game");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Game not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 22 )
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfAccount = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfAccount);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    Comment commentToRemove = null;

                                    foreach (Comment comment in findedGame.Comments)
                                    {
                                        if (comment.User.Name == findedAccount.Name)
                                        {
                                            commentToRemove = comment;
                                        }
                                    }

                                    if (commentToRemove != null)
                                    {
                                        findedGame.Comments.Remove(commentToRemove);
                                        Console.WriteLine("Comment removed successfully");
                                    }
                                    else
                                    {
                                        Console.WriteLine("You haven't commented on this game");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Game not found");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 23)
                    {
                        if (accounts.Count > 0)
                        {
                            Console.WriteLine("Enter name of account");
                            string nameOfAccount = Console.ReadLine();
                            Account findedAccount = GetAccountByName(accounts, nameOfAccount);

                            if (findedAccount != null)
                            {
                                Console.WriteLine("Enter name of game");
                                string nameOfGame = Console.ReadLine();
                                Game findedGame = GetGameByName(games, nameOfGame);

                                if (findedGame != null)
                                {
                                    Comment commentToChange = null;

                                    foreach (Comment comment in findedGame.Comments)
                                    {
                                        if (comment.User.Name == findedAccount.Name)
                                        {
                                            commentToChange = comment;
                                        }
                                    }
                                    if (commentToChange != null)
                                    {
                                        Console.WriteLine("Enter your new comment");
                                        string newCommentText = Console.ReadLine();
                                        Console.WriteLine("Enter your new ratting (1-10)");
                                        bool isNewRattingInputInt = int.TryParse(Console.ReadLine(), out int newRattingInput);

                                        if (isNewRattingInputInt == true && !string.IsNullOrEmpty(newCommentText) && newRattingInput > 0 && newRattingInput < 11)
                                        {
                                            commentToChange.Text = newCommentText;
                                            commentToChange.Rating = newRattingInput;
                                            Console.WriteLine("Comment changed successfully");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Wrong input of text or ratting");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("You haven't commented on this game");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Game not found");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Account not found");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No accounts found. Please create an account first.");
                        }
                    }
                    else if (userInput == 24)
                    {
                        Console.WriteLine("Enter your name");
                        string nameOfUser = Console.ReadLine();
                        Account findedAccount = GetAccountByName(accounts, nameOfUser);

                        if (findedAccount != null)
                        {
                            Console.WriteLine("Enter name of game");
                            string nameOfGame = Console.ReadLine();
                            Game findedGame = GetGameByName(games, nameOfGame);

                            if (findedGame != null)
                            {
                                Stopwatch stopWatch = new Stopwatch();
                                findedGame.TotalSpentTime.Start();
                                bool userIsPlaying = true;
                                Console.WriteLine($"Playing {findedGame.Name}...");
                                Console.WriteLine("Press x to stop playing...");
                                int miniGames = 0;

                                while (userIsPlaying)
                                {
                                    Random random = new Random();
                                    int neededNumber = random.Next(1, 20);
                                    string input = Console.ReadLine();

                                    if (input == "x" || input == "X")
                                    {
                                        userIsPlaying = false;
                                        findedGame.TotalSpentTime.Stop();
                                        Console.WriteLine($"You have spent {findedGame.TotalSpentTime.Elapsed} playing {findedGame.Name}");
                                    }

                                    if (neededNumber >= 1 && neededNumber <= 9 && miniGames < 6)
                                    {
                                        int extraCash = MiniGame(neededNumber);

                                        findedAccount.Balance += extraCash;
                                        Console.WriteLine($"You got extra {extraCash} cash");
                                        Console.WriteLine($"Your current balance is {findedAccount.Balance}");
                                        miniGames++;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please try again.");

                    }
                    
                }
            }
        }


        static void Printinfo()
        {
            Console.WriteLine("Enter 1 to see all games");
            Console.WriteLine("Enter 2 to search for a game by price");
            Console.WriteLine("Enter 3 to find a game by genre");
            Console.WriteLine("Enter 4 to create new account");
            Console.WriteLine("Enter 5 to add cash");
            Console.WriteLine("Enter 6 to see current balance of user");
            Console.WriteLine("Enter 7 to add a game to wishlist");
            Console.WriteLine("Enter 8 to buy a game");
            Console.WriteLine("Enter 9 to see story or purchases of user");
            Console.WriteLine("Enter 10 to see purchased games of user");
            Console.WriteLine("Enter 11 to download a game");
            Console.WriteLine("Enter 12 to delete a game");
            Console.WriteLine("Enter 13 to see balance of user");
            Console.WriteLine("Enter 14 to remove game from wishlist");
            Console.WriteLine("Enter 15 to see wishlist of user");
            Console.WriteLine("Enter 16 to add a discount to the game");
            Console.WriteLine("Enter 17 to remove discount from game");
            Console.WriteLine("Enter 18 to see games with discount");
            Console.WriteLine("Enter 19 to leave a comment on game");
            Console.WriteLine("Enter 20 to see all comments of game");
            Console.WriteLine("Enter 21 to see average rating on game");
            Console.WriteLine("Enter 22 to delete a comment from game");
            Console.WriteLine("Enter 23 to change your comment");
            Console.WriteLine("Enter 24 to play a game");
        }

        static List<Game> AddGame()
        {
            bool continueAdding = true;
            List<Game> games = new List<Game>();

            while (continueAdding)
            {
                Console.WriteLine("Enter the game price");
                bool isPriceInputInt = int.TryParse(Console.ReadLine(), out int priceInput);
                Console.WriteLine("Enter the game name");
                string name = Console.ReadLine();
                Console.WriteLine("Enter the game description");
                string description = Console.ReadLine();
                Console.WriteLine("Enter the game genre");
                string genre = Console.ReadLine();
                Console.WriteLine("Enter the game release date");
                string dateRelease = Console.ReadLine();
                Console.WriteLine("Enter the game size ");
                string size = Console.ReadLine();
                Console.WriteLine("Enter the game age rating");
                bool isAgeRatingParseSuccess = int.TryParse(Console.ReadLine(), out int ageRating);
                Game newGame = new Game(0, name, description, genre, dateRelease, size, ageRating);
                games.Add(newGame);

                if (isPriceInputInt == true)
                {
                    newGame.Price = priceInput;
                }
                else
                {
                    Console.WriteLine("Invalid input for price. Setting price to 0.");
                    newGame.Price = 0;
                }

                if (isAgeRatingParseSuccess == true)
                {
                    newGame.AgeRating = ageRating;
                }
                else
                {
                    Console.WriteLine("Invalid input for age rating. Setting age rating to 18.");
                    newGame.AgeRating = 18;
                }

                Console.WriteLine("Game added successfully!");
                Console.WriteLine("Do you want to add another game? Yes to continue and any other input to end");
                string choice = Console.ReadLine();

                if (choice != "yes" && choice != "Yes")
                {
                    continueAdding = false;
                }
            }

            return games;
        }

        static Account GetAccountByName(List<Account> accounts, string name)
        {
            foreach (Account account in accounts)
            {
                if (account.Name == name)
                {
                    return account;
                }
            }

            return null;
        }

        static Game GetGameByName(List<Game> games, string name)
        {
            foreach (Game game in games)
            {
                if (game.Name == name)
                {
                    return game;
                }
            }

            return null;
        }

        static int MiniGame(int number)
        {
            Console.WriteLine($"Press {number} to get extra cash");

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            bool isInputInt = int.TryParse(Console.ReadLine(), out int input);
            stopWatch.Stop();

            long elapsedMs = stopWatch.ElapsedMilliseconds;

            if (!isInputInt || input != number)
            {
                Console.WriteLine("Invalid input. No extra cash awarded.");
                return 0;
            }

            int reward;

            if (elapsedMs < 1000)
            {
                reward = 50;
            }
            else if (elapsedMs < 2000)
            {
                reward = 40;
            }
            else if (elapsedMs < 3000)
            {
                reward = 30;
            }
            else if (elapsedMs < 4000)
            {
                reward = 20;
            }
            else if (elapsedMs < 5000)
            {
                reward = 10;
            }
            else
            {
                reward = 5;
            }

            Console.WriteLine($"You got extra cash ({reward})");
            return reward;
        }
    }
}
