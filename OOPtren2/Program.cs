using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OOPtren2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal = new Bird();
        }
    }

    public class Animal
    {
        public int Age { get; set; }
    }

    public class Cow : Animal
    {
        public virtual void ИздатьЗвук()
        {
            Console.WriteLine("Му");
        }
    }
}