using System;
using System.Collections.Generic;

namespace Zoo
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Zoo zoo = ZooFactory.Create();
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
        public Animal(SpeciesInfo speciesInfo, TypeGender gender)
        {
            Info=speciesInfo;
            Gender = gender;
        }

        public TypeGender Gender { get; private set; }
       public SpeciesInfo Info { get; private set; }
    }

    class Enclosure
    {
        private List<Animal> _animals;
        
        public Enclosure(List<Animal> animals, string name)
        {
            _animals = animals;
            Name = name;
        }

        public string Name { get; private set; }
        public void ShowAllAnimals()
        {
            foreach (var animal in _animals)
            {
                Console.WriteLine($"Имя: {animal.Info.GetNameByGender(animal.Gender)}, Тип питания: {animal.Info.TypeConsuming}, Звук: {animal.Info.Sound}");
            }
        }
    }

    static class ZooFactory
    {
        private const int _maxCapacity = 5;
        private const int _minCapacity = 1;

        private static Dictionary<string, SpeciesInfo> _speciesInfo = new Dictionary<string, SpeciesInfo>
        {
            { "Лев", new SpeciesInfo("Лев", "Плотоядный", "Рычит", "Лев", "Львица") },
            { "Попугай", new SpeciesInfo("Попугай", "Травоядный", "Весело клекочет","Попугай") },
            { "Обезьяна", new SpeciesInfo("Обезьяна", "Травоядный", "Ooh ooh aah aah","Обезьяна","Горила") },
            { "Слон", new SpeciesInfo("Слон", "Травоядный", "Громко трубит","Слон","Слониха") },
            { "Морской лев", new SpeciesInfo("Морской лев", "Плотоядный", "Морской лев лает","Морской лев","Морская львица") }
        };

        public static Zoo Create()
        {
         List<Enclosure> enclosures = new List<Enclosure>();
            enclosures.Add(new Enclosure(CreateAnimals("Лев"), "Вольер с львами"));
            enclosures.Add(new Enclosure(CreateAnimals("Попугай"), "Вольер с попугаями"));
            enclosures.Add(new Enclosure(CreateAnimals("Обезьяна"), "Вольер с обезьянами"));
            enclosures.Add(new Enclosure(CreateAnimals("Слон"), "Вольер с слонами"));
            enclosures.Add(new Enclosure(CreateAnimals("Морской лев"), "Вольер с морскими львами"));
            return new Zoo(enclosures);
        }

        public static List<Animal> CreateAnimals(string speciesName)
        {
            List<Animal> animals = new List<Animal>();
            int animalCount=ZooUtils.GetRandomAnimalCount(_minCapacity, _maxCapacity);
            for(int i = 0; i < animalCount; i++)
            {
                Animal animal = new Animal(_speciesInfo[speciesName], ZooUtils.GetRandomGender());
                animals.Add(animal);
            }
            return animals;
        }
    }

    class Zoo
    {
        const int CommandExit = 6;

        private List<Enclosure> _enclosures;

        public Zoo(List<Enclosure> enclosures)
        {
            _enclosures = enclosures;
        }

        public void Run()
        {
            bool IsOpen = true;

            while(IsOpen)
            {
                Console.WriteLine("Выберите вольер и подойдите к нему:");
                foreach (var enclosure in _enclosures)
                {
                    int index = _enclosures.IndexOf(enclosure) + 1;
                    Console.WriteLine($"{index}. {enclosure.Name}");
                }
                Console.WriteLine($"{CommandExit}. Выйти из программы");

                string input = Console.ReadLine();
                if (int.TryParse(input, out int value))
                {
                    int index = value - 1;
                    if (input == CommandExit.ToString())
                    {
                        IsOpen = false;
                        Console.WriteLine("Выход из программы.");
                    }
                    else if (index >= 0 && index < _enclosures.Count)
                    {
                        Console.WriteLine($"Вы выбрали вольер: {_enclosures[index].Name}");
                        _enclosures[index].ShowAllAnimals();
                    }
                    else
                    {
                        Console.WriteLine("Неверный ввод. Попробуйте снова.");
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
