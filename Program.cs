using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
Пользователь задает:
1 = верхнюю цену
2 - нижнюю цену
3 - шаг уровня

Программа должна расчитать сколько уровней получится. Должно получится целое число. 
Если целое число не получается, программа должна преобразовать значение к билжайшему целому.
*/

namespace MyConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<decimal> levels = new List<decimal>();

            //WriteLine();
            /*
            string str = ReadLine("Введите количество уровней: ");

            int contLevels = Convert.ToInt32(str);
            */
            string str = ReadLine("Задайте верхнюю цену: ");

            decimal priceUp = decimal.Parse(str);

            str = ReadLine("Задайте нижнюю цену: ");

            decimal priceLow = decimal.Parse(str);

            str = ReadLine("Введите шаг уровня: ");

            decimal stepLevels = decimal.Parse(str);

            decimal priceDelta = priceUp - priceLow;

            int contLevels = 0;

            if(priceDelta - stepLevels > 0)
                contLevels++;

            Console.WriteLine(contLevels);

            Console.ReadLine();


            /*
            decimal priceLevel = priceUp;

            for (int i = 0; i < contLevels; i++)
            {
                levels.Add(priceLevel);

                priceLevel -= stepLevels;

            }

            WriteLine();
            
            for (int i = 0; i < levels.Count; i++)
            {
                Console.WriteLine(levels[i]);

            }

            Console.ReadLine();

            void WriteLine()
            {
                Console.WriteLine("Кол-во элементов в списке: " + levels.Count.ToString());
            }
            */
            string ReadLine(string message)
            {
                Console.WriteLine(message);

                return Console.ReadLine();

            }
        }
    }
}
