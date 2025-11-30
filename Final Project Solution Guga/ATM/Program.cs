using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace ATMSystem
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PersonalId { get; set; } 
        public string Password { get; set; }     
        public decimal Balance { get; set; }

        public User() { }

        public User(int id, string firstName, string lastName, string personalId, string password, decimal balance)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            PersonalId = personalId;
            Password = password;
            Balance = balance;
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }

    public class TransactionLog
    {
        public string UserName { get; set; }
        public string Operation { get; set; }
        public decimal Amount { get; set; }
        public decimal CurrentBalance { get; set; }
        public string Date { get; set; }
        public string Message { get; set; }

        public TransactionLog() { }

        public TransactionLog(string userName, string operation, decimal amount, decimal currentBalance)
        {
            UserName = userName;
            Operation = operation;
            Amount = amount;
            CurrentBalance = currentBalance;
            Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            Message = GenerateMessage();
        }

        private string GenerateMessage()
        {
            switch (Operation)
            {
                case "Check Balance":
                    return $"მომხმარებელმა {UserName} - შეამოწმა ბალანსი : {Date} - ში.";

                case "Deposit":
                    return $"მომხმარებელმა {UserName} - შეავსო ბალანსი {Amount} ლარით : {Date} - ში. მისი აქტიური ბალანსი შეადგენს {CurrentBalance} ლარს";

                case "Withdraw":
                    return $"მომხმარებელმა {UserName} - გაანაღდა {Amount} ლარით : {Date} - ში. მისი აქტიური ბალანსი შეადგენს {CurrentBalance} ლარს";

                default:
                    return $"ოპერაცია: {Operation}";
            }
        }
    }

    public class ATMManager
    {
        private const string UsersFile = "users.json";
        private const string LogsFile = "transaction_logs.json";

        private List<User> users;
        private List<TransactionLog> logs;
        private int nextUserId;

        public ATMManager()
        {
            users = new List<User>();
            logs = new List<TransactionLog>();
            nextUserId = 1;

            LoadUsers();
            LoadLogs();
        }


        private void LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFile))
                {
                    string json = File.ReadAllText(UsersFile);
                    users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();

                    if (users.Count > 0)
                    {
                        nextUserId = users.Max(u => u.Id) + 1;
                    }

                    Console.WriteLine($"ჩაიტვირთა {users.Count} მომხმარებელი");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"შეცდომა მომხმარებლების ჩატვირთვისას: {ex.Message}");
            }
        }

        private void SaveUsers()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(users, options);
                File.WriteAllText(UsersFile, json);
                Console.WriteLine("მომხმარებლები შენახულია");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"შეცდომა მომხმარებლების შენახვისას: {ex.Message}");
            }
        }

        private void LoadLogs()
        {
            try
            {
                if (File.Exists(LogsFile))
                {
                    string json = File.ReadAllText(LogsFile);
                    logs = JsonSerializer.Deserialize<List<TransactionLog>>(json) ?? new List<TransactionLog>();
                    Console.WriteLine($"ჩაიტვირთა {logs.Count} ოპერაცია");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"შეცდომა ლოგების ჩატვირთვისას: {ex.Message}");
            }
        }

        private void SaveLogs()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(logs, options);
                File.WriteAllText(LogsFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"შეცდომა ლოგების შენახვისას: {ex.Message}");
            }
        }

        private void LogTransaction(string userName, string operation, decimal amount, decimal currentBalance)
        {
            TransactionLog log = new TransactionLog(userName, operation, amount, currentBalance);
            logs.Add(log);
            SaveLogs();
            Console.WriteLine($"{log.Message}");
        }


        public void RegisterUser()
        {
            Console.Clear();
            Console.WriteLine("ახალი მომხმარებლის რეგისტრაცია");


            Console.Write("სახელი: ");
            string firstName = Console.ReadLine();

            Console.Write("გვარი: ");
            string lastName = Console.ReadLine();

            string personalId;
            while (true)
            {
                Console.Write("პირადი ნომერი (11 ციფრი): ");
                personalId = Console.ReadLine();

                if (personalId.Length != 11 || !personalId.All(char.IsDigit))
                {
                    Console.WriteLine("პირადი ნომერი უნდა შედგებოდეს 11 ციფრისგან!");
                    continue;
                }

                if (users.Any(u => u.PersonalId == personalId))
                {
                    Console.WriteLine("ამ პირადი ნომრით მომხმარებელი უკვე რეგისტრირებულია!");
                    continue;
                }

                break;
            }

            string password = GenerateUniquePassword();

            Console.Write("საწყისი ბალანსი: ");
            decimal balance = 0;
            while (!decimal.TryParse(Console.ReadLine(), out balance) || balance < 0)
            {
                Console.WriteLine("შეიყვანეთ სწორი თანხა!");
                Console.Write("საწყისი ბალანსი: ");
            }

            User newUser = new User(nextUserId++, firstName, lastName, personalId, password, balance);
            users.Add(newUser);
            SaveUsers();

            Console.WriteLine("მომხმარებელი წარმატებით დარეგისტრირდა!");
            Console.WriteLine($"═══════════════════════════════════");
            Console.WriteLine($"თქვენი მონაცემები:");
            Console.WriteLine($"ID: {newUser.Id}");
            Console.WriteLine($"სახელი: {newUser.GetFullName()}");
            Console.WriteLine($"პირადი ნომერი: {newUser.PersonalId}");
            Console.WriteLine($"პაროლი (ოთხნიშნა): {newUser.Password}");
            Console.WriteLine($"ბალანსი: {newUser.Balance} ლარი");
            Console.WriteLine($"═══════════════════════════════════");
            Console.WriteLine("გთხოვთ დაიმახსოვროთ თქვენი პაროლი!");
        }

        private string GenerateUniquePassword()
        {
            Random random = new Random();
            string password;

            do
            {
                password = random.Next(1000, 10000).ToString();
            }
            while (users.Any(u => u.Password == password));

            return password;
        }


        public User Login()
        {
            Console.Clear();
            Console.WriteLine(" ATM სისტემაში შესვლა ");
          

            Console.Write("პირადი ნომერი: ");
            string personalId = Console.ReadLine();

            Console.Write("პაროლი (4 ციფრი): ");
            string password = Console.ReadLine();

            User user = users.FirstOrDefault(u => u.PersonalId == personalId && u.Password == password);

            if (user == null)
            {
                Console.WriteLine("არასწორი პირადი ნომერი ან პაროლი!");
                return null;
            }

            Console.WriteLine($"კეთილი იყოს თქვენი მობრძანება, {user.GetFullName()}!");
            return user;
        }


        public void CheckBalance(User user)
        {
            Console.Clear();
            Console.WriteLine(" ბალანსის შემოწმება ");
            Console.WriteLine($"თქვენი ბალანსი: {user.Balance} ლარი");
            LogTransaction(user.GetFullName(), "Check Balance", 0, user.Balance);
        }

        public void Deposit(User user)
        {
            Console.Clear();
            Console.WriteLine("თანხის შეტანა");          
            Console.WriteLine($"მიმდინარე ბალანსი: {user.Balance} ლარი");
            Console.Write("შეიყვანეთ თანხა შესატანად: ");

            decimal amount;
            while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
            {
                Console.WriteLine("შეიყვანეთ სწორი თანხა!");
                Console.Write("შეიყვანეთ თანხა შესატანად: ");
            }

            user.Balance += amount;
            SaveUsers();

            Console.WriteLine($"თანხა წარმატებით შეტანილია!");
            Console.WriteLine($"ახალი ბალანსი: {user.Balance} ლარი");

            LogTransaction(user.GetFullName(), "Deposit", amount, user.Balance);
        }

        public void Withdraw(User user)
        {
            Console.Clear();
            Console.WriteLine("თანხის განაღდება");          
            Console.WriteLine($"მიმდინარე ბალანსი: {user.Balance} ლარი\n");
            Console.Write("შეიყვანეთ თანხა განსანაღდებად: ");

            decimal amount;
            while (true)
            {
                if (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
                {
                    Console.WriteLine(" შეიყვანეთ სწორი თანხა!");
                    Console.Write("შეიყვანეთ თანხა განსანაღდებად: ");
                    continue;
                }

                if (amount > user.Balance)
                {
                    Console.WriteLine($"არასაკმარისი თანხა! თქვენი ბალანსი: {user.Balance} ლარი");
                    Console.Write("შეიყვანეთ თანხა განსანაღდებად: ");
                    continue;
                }

                break;
            }

            user.Balance -= amount;
            SaveUsers();

            Console.WriteLine($"თანხა წარმატებით განაღდებულია!");
            Console.WriteLine($"ახალი ბალანსი: {user.Balance} ლარი");

            LogTransaction(user.GetFullName(), "Withdraw", amount, user.Balance);
        }

        public void ViewTransactionHistory(User user)
        {
            Console.Clear();
            Console.WriteLine("ოპერაციების ისტორია");
            
            var userLogs = logs.Where(l => l.UserName == user.GetFullName()).ToList();

            if (userLogs.Count == 0)
            {
                Console.WriteLine("ოპერაციების ისტორია ცარიელია.");
                return;
            }

            Console.WriteLine($"სულ ოპერაციები: {userLogs.Count}\n");
            Console.WriteLine(new string('═', 80));

            foreach (var log in userLogs)
            {
                Console.WriteLine($"\n{log.Message}");
                Console.WriteLine(new string('-', 80));
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ATMManager atm = new ATMManager();
            User currentUser = null;

            while (true)
            {
                if (currentUser == null)
                {
                    Console.Clear();
                    Console.WriteLine("ATM სისტემა");
                    Console.WriteLine("\n1. რეგისტრაცია");
                    Console.WriteLine("2. შესვლა");
                    Console.WriteLine("3. გასვლა");
                    Console.Write("\nაირჩიეთ ოპერაცია: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            atm.RegisterUser();
                            break;
                        case "2":
                            currentUser = atm.Login();
                            break;
                        case "3":
                            Console.WriteLine("\nნახვამდის!");
                            return;
                        default:
                            Console.WriteLine("არასწორი არჩევანი!");
                            break;
                    }
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine($"მომხმარებელი: {currentUser.GetFullName(),-18}");
                    Console.WriteLine("1. ბალანსის შემოწმება");
                    Console.WriteLine("2. თანხის შეტანა");
                    Console.WriteLine("3. თანხის განაღდება");
                    Console.WriteLine("4. ოპერაციების ისტორია");
                    Console.WriteLine("5. გასვლა");
                    Console.Write("\nაირჩიეთ ოპერაცია: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            atm.CheckBalance(currentUser);
                            break;
                        case "2":
                            atm.Deposit(currentUser);
                            break;
                        case "3":
                            atm.Withdraw(currentUser);
                            break;
                        case "4":
                            atm.ViewTransactionHistory(currentUser);
                            break;
                        case "5":
                            currentUser = null;
                            Console.WriteLine("\n✓ გასულია სისტემიდან");
                            continue;
                        default:
                            Console.WriteLine("\n❌ არასწორი არჩევანი!");
                            break;
                    }
                }

                Console.WriteLine("დააჭირეთ ნებისმიერ ღილაკს გასაგრძელებლად...");
                Console.ReadKey();
            }
        }
    }
}
