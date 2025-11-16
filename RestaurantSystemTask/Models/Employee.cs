using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantSystemTask.Models
{
    public class Employee : Person
    {
        public string Position { get; set; }

        public void ServeTable(int tableId)
        {
            Console.WriteLine($"İşçi {Username} {tableId}-ci masaya xidmət göstərdi.");
        }
    }

}
