using System;
using System.Collections.Generic;
using System.Text;
using Classes;

namespace Tools
{
    static internal class CarUtilities
    {
        public static Car CreateCar()
        {
            Console.WriteLine("Enter car model: ");
            string input = Console.ReadLine();
            Car car = new Car(input);
            return car;
        }
    }
}
