using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystemTask.Models
{
    public class Admin : Person
    {
        public decimal Balance { get; set; }

        public void AdminPanel(List<Manager> managers, ref decimal systemBalance)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ADMIN PANELI ===");
                Console.WriteLine("1. Manager elave et");
                Console.WriteLine("2. Manager sil");
                Console.WriteLine("3. Managerleri goster");
                Console.WriteLine("4. Balansi goster");
                Console.WriteLine("0. Geri");
                Console.Write("Secim edin: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": AddManager(managers); break;
                    case "2": RemoveManager(managers); break;
                    case "3": ShowManagers(managers); break;
                    case "4": ShowBalance(systemBalance); break;
                    case "0": return;
                    default: Console.WriteLine("Yanlis secim!"); Console.ReadKey(); break;
                }
            }
        }

        private void AddManager(List<Manager> managers)
        {
            Console.Write("Yeni Manager username: ");
            string username = Console.ReadLine();

            if (managers.Any(m => m.Username == username))
            {
                Console.WriteLine("Bu username artiq movcuddur!");
                Console.ReadKey();
                return;
            }

            Console.Write("Password: ");
            string password = Console.ReadLine();

            managers.Add(new Manager
            {
                Id = managers.Count + 1,
                Username = username,
                Password = password
            });

            Console.WriteLine("Manager elave olundu!");
            Console.ReadKey();
        }

        private void RemoveManager(List<Manager> managers)
        {
            ShowManagers(managers);
            Console.Write("Silmek istediyiniz Manager ID: ");
            int id = int.Parse(Console.ReadLine());

            var manager = managers.FirstOrDefault(m => m.Id == id);
            if (manager == null)
            {
                Console.WriteLine("Manager tapilmadi!");
                Console.ReadKey();
                return;
            }

            managers.Remove(manager);
            Console.WriteLine("Manager silindi!");
            Console.ReadKey();
        }

        private void ShowManagers(List<Manager> managers)
        {
            if (!managers.Any())
                Console.WriteLine("Manager yoxdur!");
            else
                foreach (var m in managers)
                    Console.WriteLine($"ID: {m.Id} | Username: {m.Username}");

            Console.ReadKey();
        }

        private void ShowBalance(decimal balance)
        {
            Console.WriteLine($"Sistem Balansi: {balance} AZN");
            Console.ReadKey();
        }
    }
}
