namespace GuessNumber
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Number Guessing Game");
                Console.WriteLine("1. Play Game");
                Console.WriteLine("2. View TOP 10");
                Console.WriteLine("3. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                    PlayGame();
                else if (choice == "2")
                    ShowTop10();
                else if (choice == "3")
                    break;
            }
        }
        static void PlayGame()
        {
            try
            {
                Console.Write("\nEnter your name and surname: ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                    throw new ArgumentException("Name cannot be empty.");

                Console.WriteLine("\n1. Easy (1-15)");
                Console.WriteLine("2. Medium (1-25)");
                Console.WriteLine("3. Hard (1-50)");
                Console.Write("Choose difficulty: ");

                int maxNumber = Console.ReadLine() switch
                {
                    "1" => 15,
                    "2" => 25,
                    "3" => 50,
                    _ => throw new ArgumentException("Invalid difficulty choice.")
                };

                Random random = new Random();
                int target = random.Next(1, maxNumber + 1);
                bool won = false;

                Console.WriteLine($"\nI've chosen a number between 1 and {maxNumber}.");
                Console.WriteLine("You have 10 attempts to guess it!\n");

                for (int i = 1; i <= 10; i++)
                {
                    try
                    {
                        Console.Write($"Attempt {i}/10: ");
                        int guess = int.Parse(Console.ReadLine());

                        if (guess < 1 || guess > maxNumber)
                            throw new ArgumentException($"Number must be between 1 and {maxNumber}.");

                        if (guess == target)
                        {
                            Console.WriteLine($"Congratulations! You guessed the number {target} in {i} attempts!");
                            won = true;
                            break;
                        }
                        else if (guess < target)
                            Console.WriteLine("Your guess is LOWER than the target.");
                        else
                            Console.WriteLine("Your guess is HIGHER than the target.");
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Error: Please enter a valid number.");
                        i--;
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        i--;
                    }
                }

                if (!won)
                    Console.WriteLine($" Game Over! The correct number was {target}.");

                SaveStats(name, won);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void SaveStats(string name, bool won)
        {
            try
            {
                bool fileExists = File.Exists("stats.csv");

                if (!fileExists)
                    File.WriteAllText("stats.csv", "Name,Wins,Games\n");

                File.AppendAllText("stats.csv", $"{name},{(won ? 1 : 0)},1\n");
                Console.WriteLine("\nYour stats have been saved!");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error saving stats: {ex.Message}");
            }
        }

        static void ShowTop10()
        {
            try
            {
                if (!File.Exists("stats.csv"))
                {
                    Console.WriteLine("\nNo statistics found yet. Play a game first!");
                    return;
                }

                var stats = new Dictionary<string, (int wins, int total)>();
                var lines = File.ReadAllLines("stats.csv");

                for (int i = 1; i < lines.Length; i++)
                {
                    try
                    {
                        var parts = lines[i].Split(',');

                        if (parts.Length < 3)
                            continue;

                        string name = parts[0];
                        int wins = int.Parse(parts[1]);
                        int total = int.Parse(parts[2]);

                        if (stats.ContainsKey(name))
                        {
                            stats[name] = (stats[name].wins + wins, stats[name].total + total);
                        }
                        else
                        {
                            stats[name] = (wins, total);
                        }
                    }
                    catch (FormatException)
                    {
                        continue;
                    }
                }

                if (stats.Count == 0)
                {
                    Console.WriteLine("\nNo valid statistics found!");
                    return;
                }

                Console.WriteLine("TOP 10 Players");
                Console.WriteLine($"{"Rank",-6}{"Name",-25}{"Wins",-8}{"Games",-8}{"Win %"}");
                Console.WriteLine(new string('-', 55));

                int rank = 1;
                foreach (var player in stats.OrderByDescending(p => p.Value.wins)
                                            .ThenByDescending(p => (double)p.Value.wins / p.Value.total)
                                            .Take(10))
                {
                    double percent = (double)player.Value.wins / player.Value.total * 100;
                    Console.WriteLine($"{rank,-6}{player.Key,-25}{player.Value.wins,-8}{player.Value.total,-8}{percent:F1}%");
                    rank++;
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error reading stats: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}





