using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel_booking_system
{
    internal class Program
    {
        static void Main(string[] args)
        {
            reserve_a_room(5);
        }

        static private void reserve_a_room(int num)
        {
            Console.WriteLine($"Забранирована комната с номером: {num}");
        }
    }
}
