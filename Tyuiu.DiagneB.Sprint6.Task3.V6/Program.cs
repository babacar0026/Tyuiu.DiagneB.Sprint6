using System;
using Tyuiu.DiagneB.Sprint6.Task3.V6.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task3.V6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #6 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Методы. Двумерные массивы                                                              *");
            Console.WriteLine("* Задание #3 | Вариант #6");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Дан массив 5 на 5. Заменить четные значения в третьей строке на 0.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            int[,] matrix = new int[,]
            {
                { -2, -10, -8, 11, 1 },
                { -15, -9, -4, -15, 18 },
                { -15, 12, 7, 6, 9 },
                { -14, -10, 10, 18, -5 },
                { -1, 7, -19, -19, -4 }
            };
            Console.WriteLine("Матрица 5x5 задана");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            int[,] res = ds.Calculate(matrix);
            for (int i = 0; i < res.GetLength(0); i++)
            {
                string line = "";
                for (int j = 0; j < res.GetLength(1); j++) line += res[i, j] + " ";
                Console.WriteLine(line);
            }
            Console.ReadLine();
        }
    }
}
