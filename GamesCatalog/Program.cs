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
                            Console.WriteLine($"Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating}, Average Rating: {game.AverageRating}");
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
                                    Console.WriteLine($"Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating}, Average Rating: {game.AverageRating}");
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
                                Console.WriteLine($"Name: {game.Name}, Description: {game.Description}, Genre: {game.Genre}, Release Date: {game.DateRelease}, Size: {game.Size}, Age Rating: {game.AgeRating}, Average Rating: {game.AverageRating}");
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
                    else if (userInput == 6)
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
                    else if (userInput == 7)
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
                    else if (userInput == 8)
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
                                if (findedAccount.Balance >= findedGame.Price)
                                {
                                    PurchaseInfo purchaseInfo = new PurchaseInfo(findedGame.Name, findedGame.Price, findedAccount.Balance - findedGame.Price, findedAccount.Balance);
                                    findedAccount.Balance -= findedGame.Price;
                                    findedAccount.History.Add(purchaseInfo);
                                    findedAccount.OwnedGames.Add(findedGame);
                                    Console.WriteLine("Game purchased successfully");
                                }
                                else
                                {
                                    Console.WriteLine("Not enough balance to purchase the game");
                                }
                            }
                        }
                    }
                    else if (userInput == 9)
                    {
                        Console.WriteLine("Enter name of account");
                        string nameOfUser = Console.ReadLine();
                        Account findedAccount = GetAccountByName(accounts, nameOfUser);

                        if (findedAccount != null)
                        {
                           foreach (PurchaseInfo purchase in findedAccount.History)
                           {
                                Console.WriteLine($"Game: {purchase.GameName}, Price: {purchase.TotalSpend}, Balance after purchase: {purchase.BalanceAfterPurchase}, Balance before purchase: {purchase.BalanceAfterPurchase}");
                           }
                        }
                    }
                    else if (userInput == 10)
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
                            }
                        }
                    }
                    else if (userInput == 11)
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
                                if (findedAccount.OwnedGames.Contains(findedGame))
                                {
                                    findedAccount.DownloadedGames.Add(findedGame);
                                    Console.WriteLine("Game downloaded successfully");
                                }
                                else
                                {
                                    Console.WriteLine("You don't own this game");
                                }
                            }
                        }
                    }
                    else if (userInput == 12)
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
                    else if (  userInput == 13)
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
        }

        static List<Game> AddGame()
        {
            bool continueAdding = true;
            List<Game> games = new List<Game>();

            while (continueAdding)
            {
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
                int ageRating = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter the game average rating");
                float averageRating = float.Parse(Console.ReadLine());
                Game newGame = new Game(0, name, description, genre, dateRelease, size, ageRating, averageRating);
                games.Add(newGame);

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
    }
}
