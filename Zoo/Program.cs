using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Zoo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ZooController zoo=new ZooController();
            zoo.Run();
        }
    }

    enum TypeGender
    {
        Male,
        Female
    }

    abstract class Animal
    {
        public string AnimalType { get; private set; }
        public string TypeConsuming { get; private set; }

        public TypeGender Gender { get; private set; }

        public Animal(string animalType, string typeConsuming, TypeGender gender)
        {
            AnimalType = animalType;
            TypeConsuming = typeConsuming;
            Gender = gender;
        }
        public abstract string MakeSound();

        public abstract Animal CreateNew(TypeGender gender);

        public virtual string GetGenderName()
        {
            return AnimalType;
        }
    }

    class Lion : Animal
    {

        public Lion(TypeGender gender = TypeGender.Male) : base("Лев", "Плотоядный", gender)
        {
        }

        public override string MakeSound()
        {
            return "Рычит";
        }

        public override Animal CreateNew(TypeGender gender)
        {
            return new Lion(gender);
        }

        public override string GetGenderName()
        {
            return Gender == TypeGender.Male ? "Лев" : "Львица";
        }
    }

    class Parrot : Animal
    {
        public Parrot(TypeGender gender = TypeGender.Male) : base("Попугай", "Травоядный", gender)
        {
        }

        public override string MakeSound()
        {
            return "Весело клекочет";
        }

        public override Animal CreateNew(TypeGender gender)
        {
            return new Parrot(gender);
        }
    }
    class Monkey : Animal
    {
        public Monkey(TypeGender gender = TypeGender.Male) : base("Обезьяна", "Травоядный", gender)
        {
        }

        public override string MakeSound()
        {
            return "Ooh ooh aah aah";
        }

        public override Animal CreateNew(TypeGender gender)
        {
            return new Monkey(gender);
        }

        public override string GetGenderName()
        {
            return Gender == TypeGender.Male ? "Обезьяна" : "Горила";
        }
    }

    class Elephant : Animal
    {
        public Elephant(TypeGender gender = TypeGender.Male) : base("Слон", "Травоядный", gender)
        {
        }

        public override string MakeSound()
        {
            return "Громко трубит";
        }

        public override Animal CreateNew(TypeGender gender)
        {
            return new Elephant(gender);
        }

        public override string GetGenderName()
        {
            return Gender == TypeGender.Male ? "Слон" : "Слониха";
        }
    }

    class SeeLion : Animal
    {
        public SeeLion(TypeGender gender = TypeGender.Male) : base("Морской лев", "Плотоядный", gender)
        {
        }
        public override string MakeSound()
        {
            return "Морской лев лает";
        }

        public override Animal CreateNew(TypeGender gender)
        {
            return new SeeLion(gender);
        }
    }

    class Enclosure
    {
        private List<Animal> animals;
        public int maxCapacity = 5;
        public int minCapacity = 1;
        public Enclosure()
        {
            animals = new List<Animal>(maxCapacity);
        }

        public string SpeciesAnimal => animals.Count > 0 ? animals[0].AnimalType : "Пусто";
        public void AddAnimal(Animal animal)
        {
            int animalCount = ZooUtils.GetRandomAnimalCount(minCapacity, maxCapacity);
            for (int i = 0; i < animalCount; i++)
            {
                animal = animal.CreateNew(ZooUtils.GetRandomAnimalGender());

                animals.Add(animal);

            }

        }
      
        public void ShowAllAnimals()
        {
            foreach (var animal in animals)
            {
                string sound = animal.MakeSound();
                Console.WriteLine($"Имя: {animal.AnimalType}, Тип питания: {animal.TypeConsuming}, Пол: {animal.GetGenderName()}, Звук: {sound}");
            }
        }
    }

    class ZooController
    {
        const int CommandLionEnclosure = 1;
        const int CommandParrotEnclosure = 2;
        const int CommandMonkeyEnclosure = 3;
        const int CommandElephantEnclosure = 4;
        const int CommandSealEnclosure = 5;
        const int CommandExit = 6;

        private List<Enclosure> _enclosures;
        private int _maxEnclosures = 5;
        public ZooController()
        {
            _enclosures = new List<Enclosure>();

            var lionEnclosure = new Enclosure();
            lionEnclosure.AddAnimal(new Lion());
            AddEnclosure(lionEnclosure);

            var parrotEnclosure = new Enclosure();
            parrotEnclosure.AddAnimal(new Parrot());
            AddEnclosure(parrotEnclosure);

            var monkeyEnclosure = new Enclosure();
            monkeyEnclosure.AddAnimal(new Monkey());
            AddEnclosure(monkeyEnclosure);

            var elephantEnclosure = new Enclosure();
            elephantEnclosure.AddAnimal(new Elephant());
            AddEnclosure(elephantEnclosure);

            var sealEnclosure = new Enclosure();
            sealEnclosure.AddAnimal(new SeeLion());
            AddEnclosure(sealEnclosure);

        }

        public void AddEnclosure(Enclosure enclosure)
        {
            if (_enclosures.Count < _maxEnclosures)
            {
                _enclosures.Add(enclosure);
            }
        }

        public void Run()
        {
            bool IsOpen = true;

            while(IsOpen)
            {
                Console.WriteLine("Выберите вольер и подойдите к нему:");
                Console.WriteLine($"{CommandLionEnclosure}. Лев");
                Console.WriteLine($"{CommandParrotEnclosure}. Попугай");
                Console.WriteLine($"{CommandMonkeyEnclosure}. Обезьяна");
                Console.WriteLine($"{CommandElephantEnclosure}. Слон");
                Console.WriteLine($"{CommandSealEnclosure}. Морской лев");
                Console.WriteLine($"{CommandExit}. Выйти из программы");

                string input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    int index = value - 1;
                    switch (value)
                    {
                        case CommandLionEnclosure:
                        case CommandParrotEnclosure:
                        case CommandMonkeyEnclosure:
                        case CommandElephantEnclosure:
                        case CommandSealEnclosure:
                            _enclosures[index].ShowAllAnimals();
                            Console.WriteLine("Нажмите любую клавишу...");
                            Console.ReadKey();
                            break;
                        case CommandExit:
                            IsOpen = false;
                            break;
                        default:
                            Console.WriteLine("Неверный ввод. Попробуйте снова.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Неверный ввод. Попробуйте снова.");
                    continue;
                }
                
            }
        }
    }

    static class ZooUtils
    {
        private static Random random = new Random();

        public static int GetRandomAnimalCount(int min, int max)
        {
            return random.Next(min, max + 1);
        }

        public static TypeGender GetRandomAnimalGender()
        {
            return (TypeGender)random.Next(0, 2);
        }

    }
}
