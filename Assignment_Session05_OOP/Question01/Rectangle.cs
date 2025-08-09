using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session05_OOP.Question01
{
    internal class Rectangle : IRectangle
    {
        public int Area { get; set; }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"The Shape Area = {Area}");
            Console.WriteLine(" This Is A Rectangle");
        }
    }
}
