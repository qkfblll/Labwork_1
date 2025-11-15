using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportStore
{
    // Базовый класс для всех транспортных средств
    public class TransportVehicle
    {
        // Автоматические свойства для основных характеристик
        public string Model { get; set; }
        public string Manufacturer { get; set; }

        // Приватное поле для хранения скорости
        private double speed;
        // Виртуальное свойство Speed с валидацией - может быть переопределено в производных классах
        public virtual double Speed
        {
            get { return speed; }
            set { speed = (value > 0) ? value : 10; } // Если скорость <= 0, устанавливается 10 км/ч по умолчанию
        }

        // Приватное поле для хранения веса
        private double weight;
        // Виртуальное свойство Weight с валидацией
        public virtual double Weight
        {
            get { return weight; }
            set { weight = (value > 0) ? value : 50; } // Если вес <= 0, устанавливается 50 кг по умолчанию
        }

        // Приватное поле для хранения цены
        private double price;
        // Свойство Price с валидацией 
        public double Price
        {
            get { return price; }
            set { price = (value > 0) ? value : 100.0; } // Если цена <= 0, устанавливается $100 по умолчанию
        }

        // Конструктор базового класса с параметрами по умолчанию
        public TransportVehicle(string model = "Unknown", string manufacturer = "Generic",
                                double speed = 10, double weight = 50, double price = 100.0)
        {
            Model = model;
            Manufacturer = manufacturer;
            Speed = speed;
            Weight = weight;
            Price = price;
        }

        // Виртуальный метод для вывода информации - может быть переопределен в производных классах
        public virtual void PrintInfo()
        {
            Console.WriteLine("Transport Vehicle:");
            Console.WriteLine($"  Model: {Model}");
            Console.WriteLine($"  Manufacturer: {Manufacturer}");
            Console.WriteLine($"  Speed: {Speed} km/h");
            Console.WriteLine($"  Weight: {Weight} kg");
            Console.WriteLine($"  Price: ${Price}");
        }
    }

    // Класс Электросамокат - наследует от TransportVehicle
    public class ElectricScooter : TransportVehicle
    {
        // Приватное поле для емкости батареи
        private double batteryCapacity;
        // Свойство BatteryCapacity с валидацией (специфичное для электросамокатов)
        public double BatteryCapacity
        {
            get { return batteryCapacity; }
            set { batteryCapacity = (value > 0 && value <= 2000) ? value : 500; } // Ограничение 0-2000 Вт⋅ч
        }

        // Конструктор для электросамоката с вызовом конструктора базового класса
        public ElectricScooter(string model = "Unknown", string manufacturer = "Xiaomi",
                               double speed = 25, double weight = 15, double price = 400.0, double battery = 500)
            : base(model, manufacturer, speed, weight, price)
        {
            BatteryCapacity = battery; // Инициализация специфичного свойства
        }

        // Переопределение свойства Speed с валидацией для электросамокатов
        public override double Speed
        {
            get { return base.Speed; }
            set { base.Speed = (value >= 5 && value <= 60) ? value : 25; } // Ограничение скорости 5-60 км/ч
        }

        // Переопределение свойства Weight с валидацией для электросамокатов
        public override double Weight
        {
            get { return base.Weight; }
            set { base.Weight = (value >= 10 && value <= 40) ? value : 15; } // Ограничение веса 10-40 кг
        }

        // Переопределение метода вывода информации с добавлением емкости батареи
        public override void PrintInfo()
        {
            Console.WriteLine("Electric Scooter:");
            Console.WriteLine($"  Model: {Model}");
            Console.WriteLine($"  Manufacturer: {Manufacturer}");
            Console.WriteLine($"  Speed: {Speed} km/h");
            Console.WriteLine($"  Weight: {Weight} kg");
            Console.WriteLine($"  Battery Capacity: {BatteryCapacity} Wh");
            Console.WriteLine($"  Price: ${Price}");
        }
    }

    // Класс Легковой автомобиль - наследует от TransportVehicle
    public class Car : TransportVehicle
    {
        // Приватное поле для мощности двигателя
        private double enginePower;
        // Свойство EnginePower с валидацией (специфичное для автомобилей)
        public double EnginePower
        {
            get { return enginePower; }
            set { enginePower = (value > 0) ? value : 100; } // Минимальная мощность 100 л.с.
        }

        // Конструктор для автомобиля с вызовом конструктора базового класса
        public Car(string model = "Unknown", string manufacturer = "Generic Motors",
                   double speed = 120, double weight = 1500, double price = 15000.0, double power = 100)
            : base(model, manufacturer, speed, weight, price)
        {
            EnginePower = power; // Инициализация специфичного свойства
        }

        // Переопределение свойства Speed с валидацией для автомобилей
        public override double Speed
        {
            get { return base.Speed; }
            set { base.Speed = (value >= 30 && value <= 400) ? value : 120; } // Ограничение скорости 30-400 км/ч
        }

        // Переопределение свойства Weight с валидацией для автомобилей
        public override double Weight
        {
            get { return base.Weight; }
            set { base.Weight = (value >= 600 && value <= 3000) ? value : 1500; } // Ограничение веса 600-3000 кг
        }

        // Переопределение метода вывода информации с добавлением мощности двигателя
        public override void PrintInfo()
        {
            Console.WriteLine("Car:");
            Console.WriteLine($"  Model: {Model}");
            Console.WriteLine($"  Manufacturer: {Manufacturer}");
            Console.WriteLine($"  Speed: {Speed} km/h");
            Console.WriteLine($"  Weight: {Weight} kg");
            Console.WriteLine($"  Engine Power: {EnginePower} hp");
            Console.WriteLine($"  Price: ${Price}");
        }
    }

    // Статический класс утилит для ввода данных
    public static class InputUtils
    {
        // Обобщенный метод для получения валидного ввода в заданном диапазоне
        public static T GetValidInput<T>(string prompt, T minVal, T maxVal) where T : IComparable<T>
        {
            while (true) // Бесконечный цикл до получения корректного значения
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                try
                {
                    // Преобразование ввода в нужный тип
                    T value = (T)Convert.ChangeType(input, typeof(T));
                    // Проверка, что значение в допустимом диапазоне
                    if (value.CompareTo(minVal) >= 0 && value.CompareTo(maxVal) <= 0)
                        return value; // Возврат корректного значения
                }
                catch { } // Игнорирование исключений при некорректном вводе

                // Сообщение об ошибке при некорректном вводе
                Console.WriteLine($"Invalid input. Please enter a value between {minVal} and {maxVal}.");
            }
        }
    }

    // Основной класс программы
    internal class Program
    {
        // Метод для сравнения двух транспортных средств при сортировке
        static bool CompareVehicles(TransportVehicle a, TransportVehicle b)
        {
            // Если транспортные средства одного типа, сортируем по названию модели
            if (a.GetType() == b.GetType())
                return string.Compare(a.Model, b.Model, StringComparison.Ordinal) < 0;

            // Базовый класс должен быть перед производными классами
            return a.GetType() == typeof(TransportVehicle);
        }

        // Метод для демонстрации полиморфного поведения
        static void TestPolymorphism()
        {
            // Создание объектов разных типов
            TransportVehicle baseVehicle = new TransportVehicle("Generic", "Company", 30, 200, 1000);
            ElectricScooter scooter = new ElectricScooter("Mi Electric", "Xiaomi", 25, 15, 400, 600);
            Car car = new Car("Model S", "Tesla", 250, 1800, 80000, 600);

            // Демонстрация полиморфизма - вызов переопределенных методов
            Console.WriteLine("\n--- Base Vehicle ---");
            baseVehicle.PrintInfo();

            Console.WriteLine("\n--- Electric Scooter ---");
            scooter.PrintInfo();

            Console.WriteLine("\n--- Car ---");
            car.PrintInfo();
        }

        // Основной метод для интерактивной работы с пользователем
        static void CreateAndRunInteractiveList()
        {
            List<TransportVehicle> vehicles = new List<TransportVehicle>();
            int choice;

            do
            {
                // Вывод меню
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Add base TransportVehicle");
                Console.WriteLine("2. Add Electric Scooter");
                Console.WriteLine("3. Add Car");
                Console.WriteLine("4. Show all vehicles (sorted)");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");

                // Обработка выбора пользователя
                if (!int.TryParse(Console.ReadLine(), out choice) || choice < 0 || choice > 4)
                {
                    Console.WriteLine("Invalid choice. Please enter 0-4.");
                    continue;
                }

                // Добавление базового транспортного средства
                if (choice == 1)
                {
                    Console.Write("Model: ");
                    string model = Console.ReadLine();
                    Console.Write("Manufacturer: ");
                    string manufacturer = Console.ReadLine();
                    double speed = InputUtils.GetValidInput("Speed: ", 0.0, 100000.0);
                    double weight = InputUtils.GetValidInput("Weight: ", 1.0, 30000.0);
                    double price = InputUtils.GetValidInput("Price ($): ", 0.01, 1000000.0);

                    vehicles.Add(new TransportVehicle(model, manufacturer, speed, weight, price));
                }
                // Добавление электросамоката
                else if (choice == 2)
                {
                    Console.Write("Model: ");
                    string model = Console.ReadLine();
                    Console.Write("Manufacturer: ");
                    string manufacturer = Console.ReadLine();
                    double speed = InputUtils.GetValidInput("Speed (5–60 km/h): ", 5.0, 60.0);
                    double weight = InputUtils.GetValidInput("Weight (10–40 kg): ", 10.0, 40.0);
                    double price = InputUtils.GetValidInput("Price ($): ", 0.01, 10000.0);
                    double battery = InputUtils.GetValidInput("Battery Capacity (0–2000 Wh): ", 0.0, 2000.0);

                    vehicles.Add(new ElectricScooter(model, manufacturer, speed, weight, price, battery));
                }
                // Добавление автомобиля
                else if (choice == 3)
                {
                    Console.Write("Model: ");
                    string model = Console.ReadLine();
                    Console.Write("Manufacturer: ");
                    string manufacturer = Console.ReadLine();
                    double speed = InputUtils.GetValidInput("Speed (30–400 km/h): ", 30.0, 400.0);
                    double weight = InputUtils.GetValidInput("Weight (600–3000 kg): ", 600.0, 3000.0);
                    double price = InputUtils.GetValidInput("Price ($): ", 0.01, 1000000.0);
                    double power = InputUtils.GetValidInput("Engine Power: ", 0.01, 20000.0);

                    vehicles.Add(new Car(model, manufacturer, speed, weight, price, power));
                }
                // Вывод отсортированного списка
                else if (choice == 4)
                {
                    // Сортировка с использованием метода сравнения
                    vehicles.Sort((a, b) => CompareVehicles(a, b) ? -1 : 1);
                    Console.WriteLine("\n--- Sorted List of Vehicles ---");
                    foreach (var v in vehicles)
                        v.PrintInfo(); // Полиморфный вызов метода
                }

            } while (choice != 0); // Выход при выборе 0

            Console.WriteLine("Program ended. Memory cleaned up automatically by GC.");
        }

        // Точка входа в программу
        static void Main()
        {
            // Демонстрация работы классов
            TestPolymorphism();
            // Запуск интерактивного режима
            CreateAndRunInteractiveList();
        }
    }
}

