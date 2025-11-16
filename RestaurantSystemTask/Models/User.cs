using RestaurantSystemTask;
using RestaurantSystemTask.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantSystemTask
{
    public class User : Person
    {
        public void UserPanel(List<Table> tables, ref decimal systemBalance)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== USER PANELI ===");
                Console.WriteLine("1. Bos masalari goster");
                Console.WriteLine("2. Masa rezerv et");
                Console.WriteLine("0. Geri");
                Console.Write("Secim edin: ");
                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1": ShowEmptyTables(tables); break;
                    case "2": ReserveTable(tables, ref systemBalance); break;
                    case "0": return;
                    default: Console.WriteLine("Yanlis secim!"); Console.ReadKey(); break;
                }
            }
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

        private void ReserveTable(List<Table> tables, ref decimal systemBalance)
        {
            ShowEmptyTables(tables);
            Console.Write("Rezerv etmek istediyiniz masa ID: ");
            int id = int.Parse(Console.ReadLine());

            var table = tables.FirstOrDefault(t => t.Id == id);

            if (table == null || table.IsReserved)
            {
                Console.WriteLine("Masa movcud deyil veya artiq rezerv olunub!");
                Console.ReadKey();
                return;
            }

            table.IsReserved = true;
            systemBalance += table.Price;

            Console.WriteLine($"Rezerv ugurlu! {table.Price} AZN balans’a elave olundu.");
            Console.ReadKey();
        }
    }
}
