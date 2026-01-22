using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    internal class Garage
    {
        public List<Car> Cars = new List<Car>();

        public void AddCar(Car car)
        {
            Cars.Add(car);
        }

        public void DisplayCars()
        {
            Console.WriteLine("Cars in garage: ");
            foreach (Car car in Cars)
            {
                Console.WriteLine(car.Model);
            }
        }
    }
}
