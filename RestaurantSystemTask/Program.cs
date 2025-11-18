using RestaurantSystemTask;
using RestaurantSystemTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystemTask
{
    class Program
    {
        static List<Admin> admins = new();
        static List<Manager> managers = new();
        static List<User> users = new();
        static List<Table> tables = new();

        static decimal systemBalance = 0;

        static void Main(string[] args)
        {
            SeedDefaultAdmin();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== RESTORAN SISTEMI ===");
                Console.WriteLine("1. Admin Login");
                Console.WriteLine("2. Manager Login");
                Console.WriteLine("3. User Login");
                Console.WriteLine("4. User Register");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim edin: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AdminLogin(); break;
                    case "2": ManagerLogin(); break;
                    case "3": UserLogin(); break;
                    case "4": UserRegister(); break;
                    case "0": return;
                    default: Console.WriteLine("Yanlis secim"); Console.ReadKey(); break;
                }
            }
        }

        static void SeedDefaultAdmin()
        {
            admins.Add(new Admin { Id = 1, Username = "telman", Password = "123", Balance = 0 });
        }



        static void AdminLogin()
        {
            Console.Write("Username: ");
            string user = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            var admin = admins.FirstOrDefault(a => a.Username == user && a.Password == pass);
            if (admin == null)
            {
                Console.WriteLine("Duzgun login deyil");
                Console.ReadKey();
                return;
            }

            admin.AdminPanel(managers, ref systemBalance);
        }

        static void ManagerLogin()
        {
            Console.Write("Username: ");
            string user = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            var manager = managers.FirstOrDefault(a => a.Username == user && a.Password == pass);
            if (manager == null)
            {
                Console.WriteLine("Duzgun login deyil");
                Console.ReadKey();
                return;
            }

            manager.ManagerPanel(tables);
        }

        static void UserLogin()
        {
            Console.Write("Username: ");
            string user = Console.ReadLine();
            Console.Write("Password: ");
            string pass = Console.ReadLine();

            var userObj = users.FirstOrDefault(a => a.Username == user && a.Password == pass);
            if (userObj == null)
            {
                Console.WriteLine("Duzgun login deyil");
                Console.ReadKey();
                return;
            }

            userObj.UserPanel(tables, ref systemBalance);
        }
        static void UserRegister()
        {
            Console.Write("Yeni username: ");
            string username = Console.ReadLine();
            if (users.Any(u => u.Username == username))
            {
                Console.WriteLine("Bu username artiq movcuddur");
                Console.ReadKey();
                return;
            }
            Console.Write("Password: ");
            string password = Console.ReadLine();
            Console.Write("Balans");
            int balance = int.Parse(Console.ReadLine());
            users.Add(new User
            {
                Id = users.Count + 1,
                Username = username,
                Password = password,
                Balance = balance
            });
            Console.WriteLine("Qeydiyyat ugurla tamamlandi");
            Console.ReadKey();
        }
    }
}
