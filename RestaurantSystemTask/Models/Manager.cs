using RestaurantSystemTask;
using RestaurantSystemTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystemTask
{
    public class Manager : Person
    {
        public void ManagerPanel(List<Table> tables)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MANAGER PANELI ===");
                Console.WriteLine("1. Masa elave et");
                Console.WriteLine("2. Bos masalari goster");
                Console.WriteLine("0. Geri");
                Console.Write("Secim edin: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": AddTable(tables); break;
                    case "2": ShowEmptyTables(tables); break;
                    case "0": return;
                    default: Console.WriteLine("Yanlis secim!"); Console.ReadKey(); break;
                }
            }
        }

        private void AddTable(List<Table> tables)
        {
            Console.Write("Masa adi: ");
            string name = Console.ReadLine();
            Console.Write("Qiymet: ");
            decimal price = decimal.Parse(Console.ReadLine());

            tables.Add(new Table
            {
                Id = tables.Count + 1,
                Name = name,
                Price = price,
                IsReserved = false
            });

            Console.WriteLine("Masa elave olundu!");
            Console.ReadKey();
        }

        private void ShowEmptyTables(List<Table> tables)
        {
            var empty = tables.Where(t => !t.IsReserved).ToList();

            if (!empty.Any())
                Console.WriteLine("Bos masa yoxdur!");
            else
                foreach (var t in empty)
                    Console.WriteLine($"ID: {t.Id} | {t.Name} | {t.Price} AZN");

            Console.ReadKey();
        }
    }
}
