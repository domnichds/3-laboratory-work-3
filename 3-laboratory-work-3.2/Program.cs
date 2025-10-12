using System;

namespace lab03_02
{
    interface IEquatable<Car>
    {
        bool Equals(Car other);
    }
    class Car : IEquatable<Car>
    {
        public string Name;
        public string Engine;
        public int MaxSpeed;

        public override string ToString()
        {
            return Name;
        }

        public Car(string name, string engine, int maxspeed)
        {
            Name = name; 
            Engine = engine;
            MaxSpeed = maxspeed;
        }

        public bool Equals(Car other)
        {
            if (other is null) return false;
            return Name == other.Name && Engine == other.Engine && MaxSpeed == other.MaxSpeed;
        }

        public static bool operator== (Car a, Car b)
        {
            if (a is null) return b is null;
            return a.Equals(b);
        }

        public static bool operator !=(Car a, Car b)
        {
            return !a.Equals(b);
        }
    }

    class CarCatalog
    {
        Car[] cars;
        public CarCatalog(Car[] cars)
        {
            this.cars = cars;
        }
        public string this[int index]
        {
            get
            {
                return $"{cars[index].Name}, {cars[index].Engine}";
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car("Ford Focus", "v4", 180);
            Car car2 = new Car("Opel Astra", "v2", 150);
            Console.WriteLine(car1.ToString());
            Console.WriteLine(car1 == car2);

            CarCatalog catalog = new CarCatalog(new Car[] { car1, car2});
            for (int i = 0; i < 2; i++)
            {
                Console.WriteLine($"Car {i}: {catalog[i]}");
            }
        }
    }
}