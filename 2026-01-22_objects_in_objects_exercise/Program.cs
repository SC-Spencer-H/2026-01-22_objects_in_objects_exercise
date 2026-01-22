using Classes;
using Tools;

public class Program
{
    static void Main()
    {
        Garage garage = new Garage();

        garage.AddCar(new Car("Civic"));
        garage.AddCar(new Car("Camry"));

        garage.DisplayCars();
    }
}