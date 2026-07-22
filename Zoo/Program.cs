using System;
using System.Collections.Generic;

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

    class SpeciesInfo
    {
        public SpeciesInfo(string species, string typeConsuming, string sound, string male, string female=null)
        {
            Species = species;
            TypeConsuming = typeConsuming;
            Sound = sound;
            Male = male;
            Female = female ?? male;
        }
        public string Species { get; private set; }
        public string TypeConsuming { get; private set; }
        public string Sound { get; private set; }
        public string Male { get; private set; }
        public string Female {  get; private set; }

        public string GetNameByGender(TypeGender gender)
        {
            return gender == TypeGender.Male ? Male : Female;
        }
    }

class Animal
    {
        public Animal(string speciesName, TypeGender gender)
        {
            Info=_speciesInfo[speciesName];
            Gender = gender;
        }

        private static Dictionary<string,SpeciesInfo> _speciesInfo = new Dictionary<string, SpeciesInfo>
        {
            { "Лев", new SpeciesInfo("Лев", "Плотоядный", "Рычит", "Лев", "Львица") },
            { "Попугай", new SpeciesInfo("Попугай", "Травоядный", "Весело клекочет","Попугай") },
            { "Обезьяна", new SpeciesInfo("Обезьяна", "Травоядный", "Ooh ooh aah aah","Обезьяна","Горила") },
            { "Слон", new SpeciesInfo("Слон", "Травоядный", "Громко трубит","Слон","Слониха") },
            { "Морской лев", new SpeciesInfo("Морской лев", "Плотоядный", "Морской лев лает","Морской лев","Морская львица") }
        };

        public TypeGender Gender { get; private set; }

       public SpeciesInfo Info { get; private set; }

    }


    class Enclosure
    {
        private List<Animal> _animals;
        private int _maxCapacity = 5;
        private int _minCapacity = 1;
        private string _speciesName;

        public Enclosure(string speciesName)
        {
            _speciesName = speciesName;
            _animals = new List<Animal>(_maxCapacity);
        }

        public string SpeciesAnimal => _speciesName;
        public void AddAnimal()
        {
            int animalCount = ZooUtils.GetRandomAnimalCount(_minCapacity, _maxCapacity);
            for (int i = 0; i < animalCount; i++)
            {
                Animal animal = new Animal(_speciesName, ZooUtils.GetRandomGender());
                _animals.Add(animal);
            }
        }
      
        public void ShowAllAnimals()
        {
            foreach (var animal in _animals)
            {
                Console.WriteLine($"Имя: {animal.Info.GetNameByGender(animal.Gender)}, Тип питания: {animal.Info.TypeConsuming}, Звук: {animal.Info.Sound}");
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
            _enclosures = new List<Enclosure>(_maxEnclosures);

            var lionEnclosure = new Enclosure("Лев");
            lionEnclosure.AddAnimal();
            AddEnclosure(lionEnclosure);

            var parrotEnclosure = new Enclosure("Попугай");
            parrotEnclosure.AddAnimal();
            AddEnclosure(parrotEnclosure);

            var monkeyEnclosure = new Enclosure("Обезьяна");
            monkeyEnclosure.AddAnimal();
            AddEnclosure(monkeyEnclosure);

            var elephantEnclosure = new Enclosure("Слон");
            elephantEnclosure.AddAnimal();
            AddEnclosure(elephantEnclosure);

            var sealEnclosure = new Enclosure("Морской лев");
            sealEnclosure.AddAnimal();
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
        private static Random s_random = new Random();

        public static int GetRandomAnimalCount(int min, int max)
        {
            return s_random.Next(min, max + 1);
        }

        public static TypeGender GetRandomGender()
        {
            return (TypeGender)s_random.Next(0, 2);
        }
    }
}
