using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

namespace Hangman
{
    public static class Program
    {
        private const string ScoreFile = "scores.xml";

        private static readonly List<string> Words = new()
        {
            "apple", "banana", "orange", "grape", "kiwi",
            "strawberry", "pineapple", "blueberry", "peach", "watermelon"
        };
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Hangman Game (6 letter attempts) ===");
                Console.WriteLine("1 Play");
                Console.WriteLine("2 Top 10");
                Console.WriteLine("3 Exit");
                Console.Write("Your Choice: ");
                var choice = (Console.ReadLine());

                switch (choice)
                {
                    case "1":
                        PlayRound();
                        Pause();
                        break;
                    case "2":
                        ShowTop10();
                        Pause();
                        break;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        private static void PlayRound()
        {
            Console.Write("Your name: ");
            var name = (Console.ReadLine());
           
            if (string.IsNullOrWhiteSpace(name) || name.All(char.IsDigit)) { Console.WriteLine("Name is required."); return; }

            var rnd = new Random();
            var word = Words[rnd.Next(Words.Count)].ToLowerInvariant();
            var target = word.ToCharArray();
            var revealed = target.Select(_ => '_').ToArray();

            const int maxAttempts = 6;
            int attemptsUsed = 0;
            int wrong = 0;
            var guessed = new HashSet<char>();

            Console.WriteLine();
            Console.WriteLine("Topic: Fruits");
            Console.WriteLine($"Word: {Mask(revealed)}");
            Console.WriteLine($"You have {maxAttempts} letter attempts.");

            while (attemptsUsed < maxAttempts && !AllRevealed(revealed))
            {
                Console.Write($"Enter a letter [{attemptsUsed + 1}/{maxAttempts}]: ");
                var optionalLetter = ReadSingleLetter();
                if (optionalLetter == null) { Console.WriteLine("Enter exactly one letter [a-z]."); continue; }

                var ch = optionalLetter.Value;

                if (!guessed.Add(ch))
                {
                    Console.WriteLine("Already tried. (does not consume attempt)");
                    continue;
                }

                attemptsUsed++;

                var positions = Reveal(target, revealed, ch);
                if (positions.Count > 0)
                {
                    Console.WriteLine($"Hit Positions: {string.Join(", ", positions.Select(p => p + 1))}");
                    Console.WriteLine($"Word: {Mask(revealed)}");

                    if (AllRevealed(revealed))
                    {
                        Console.Write("All letters revealed! Type the full word to confirm: ");
                        var full = (Console.ReadLine());
                        if (full == word)
                        {
                            var score = (maxAttempts - wrong) * 10;
                            Console.WriteLine($"You win! Score: {score}");
                            UpdateHighScore(name, score);
                        }
                        else
                        {
                            Console.WriteLine($"Nope. Correct was: {word}. You lose.");
                            UpdateHighScore(name, 0);
                        }
                        return;
                    }
                }
                else
                {
                    wrong++;
                    Console.WriteLine($"Remaining attampts before instant loss: {maxAttempts - wrong}");
                    Console.WriteLine($"Word: {Mask(revealed)}");
                    if (wrong == maxAttempts)
                    {
                        Console.WriteLine($"All 6 wrong letters used. The word was: {word}. You lose.");
                        UpdateHighScore(name, 0);
                        return;
                    }
                }
            }

            Console.Write("Now type the full word: ");
            var guess = (Console.ReadLine());
            if (guess == word)
            {
                var score = (maxAttempts - wrong) * 10;
                Console.WriteLine($"Correct! You win! Score: {score}");
                UpdateHighScore(name, score);
            }
            else
            {
                Console.WriteLine($"Wrong. The word was: {word}. You lose.");
                UpdateHighScore(name, 0);
            }
        }

        private static List<int> Reveal(char[] target, char[] revealed, char ch)
        {
            var positions = new List<int>();
            for (int i = 0; i < target.Length; i++)
            {
                if (target[i] == ch && revealed[i] != ch)
                {
                    revealed[i] = ch;
                    positions.Add(i);
                }
            }
            return positions;
        }

        private static string Mask(char[] revealed)
        {
            var sb = new StringBuilder(revealed.Length * 2);
            for (int i = 0; i < revealed.Length; i++)
            {
                sb.Append(revealed[i]);
                if (i + 1 < revealed.Length) sb.Append(' ');
            }
            return sb.ToString();
        }

        private static bool AllRevealed(char[] revealed) => revealed.All(c => c != '_');

        private static char? ReadSingleLetter()
        {
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) return null;
            var t = line.Trim().ToLowerInvariant();
            if (t.Length != 1) return null;
            var ch = t[0];
            if (ch < 'a' || ch > 'z') return null;
            return ch;
        }
        private static XDocument LoadScores()
        {
            if (!File.Exists(ScoreFile))
                return new XDocument(new XElement("Scoreboard"));
            try { return XDocument.Load(ScoreFile); }
            catch {return new XDocument(new XElement("Scoreboard")); }
        }

        private static void SaveScores(XDocument doc) => doc.Save(ScoreFile);

        private static void UpdateHighScore(string name, int score)
        {
            var doc = LoadScores();
            var root = doc.Root!;
            var player = root.Elements("Player")
                             .FirstOrDefault(x => string.Equals((string?)x.Attribute("name") ?? "",
                                                                name, StringComparison.OrdinalIgnoreCase));
            if (player == null)
            {
                player = new XElement("Player",
                    new XAttribute("name", name),
                    new XAttribute("score", score));
                root.Add(player);
            }
            else
            {
                var current = (int?)player.Attribute("score") ?? 0;
                if (score > current) player.SetAttributeValue("score", score);
            }
            SaveScores(doc);
        }

        private static void ShowTop10()
        {
            var doc = LoadScores();
            var root = doc.Root!;
            var top = root.Elements("Player")
                          .Select(x => new
                          {
                              Name = (string?)x.Attribute("name") ?? "",
                              Score = (int?)x.Attribute("score") ?? 0
                          })
                          .OrderByDescending(p => p.Score)
                          .ThenBy(p => p.Name, StringComparer.OrdinalIgnoreCase)
                          .Take(10)
                          .ToList();

            Console.WriteLine();
            Console.WriteLine("=== Top 10 High Scores ===");
            if (top.Count == 0) { Console.WriteLine("No records yet."); return; }

            Console.WriteLine("#  Name                   HighScore");
            Console.WriteLine("-----------------------------------");
            for (int i = 0; i < top.Count; i++)
            {
                var p = top[i];
                Console.WriteLine($"{i + 1,-2} {Trunc(p.Name, 20),-20} {p.Score,9}");
            }
        }

        private static string Trunc(string s, int max) =>
            string.IsNullOrEmpty(s) ? s : (s.Length <= max ? s : s.Substring(0, max));

        private static void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }
    }
}