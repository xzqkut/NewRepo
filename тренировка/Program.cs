using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace тренировка
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintPerson("valerii",12, "BMW");
        }

        static void PrintPerson(string name, int age, string Company="unknown")
        {
            Console.WriteLine($"Name: {name}, Age: {age}, Company: {Company}");
        }
    }
}
