using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 1, 3, 5 };
            

            

            //FooResize(array);

           DeleteIndex(array);
        }
        static int[] DeleteIndex(int[] indexArray)
        {
            foreach (int i in indexArray)
            {
                Console.WriteLine(i);
            }

            int chooseIndex;
            while (true)
            {
                Console.WriteLine("Какой индекс удаляем?");
                chooseIndex = Convert.ToInt32(Console.ReadLine()) - 1; // если пользователь вводит "1" как первый
                if (chooseIndex >= 0 && chooseIndex < indexArray.Length) break;
                Console.WriteLine("Некорректный индекс. Попробуйте снова.");
            }

            int[] newArray = new int[indexArray.Length - 1];

            for (int i = 0; i < indexArray.Length; i++)
            {
                if (i < chooseIndex)
                {
                    newArray[i] = indexArray[i];
                }
                else if (i > chooseIndex)
                {
                    newArray[i - 1] = indexArray[i];
                }
            }

            Console.WriteLine("Новый массив: " + string.Join(", ", newArray));
            return newArray;
        }
        static int [] FooResize(int[] array)
        {
            Console.WriteLine($"Пришел массив на {array.Length}");
            Console.WriteLine("Насколько увеличить число?");
            int upper = Convert.ToInt32(Console.ReadLine());
            
            int[] tempArray = new int [array.Length+upper];

            
                for(int j = 0;j < array.Length; j++)
                {
                    tempArray[j] = array[j];
                
            }
            Console.WriteLine(tempArray.Length + " чисел");
            return tempArray;
           

            
        }
    }
}
