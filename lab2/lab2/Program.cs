using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            MovingHouse GO = new MovingHouse();
            Console.WriteLine(GO.getName());
            Console.WriteLine(GO.getId());
            Console.WriteLine(GO.getX());
            GO.Move(1, 1);
            Console.WriteLine(GO.getX());
        }
    }
}
