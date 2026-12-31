using System;
using Tyuiu.DiagneB.Sprint6.Task7.V14.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task7.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #6 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Методы. CSV матрицы                                                                   *");
            Console.WriteLine("* Задание #7 | Вариант #14");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Прочитать матрицу из CSV файла. Изменить во второй строке четные элементы на 44.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V14.csv");
            if (!File.Exists(path)) File.WriteAllText(path, "-14;8;-9\n7;-20;-18\n7;-5;4\n");
            Console.WriteLine("path = " + path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            int[,] res = ds.GetMatrix(path);
            for (int i = 0; i < res.GetLength(0); i++)
            {
                string line = "";
                for (int j = 0; j < res.GetLength(1); j++) line += res[i, j] + ";";
                Console.WriteLine(line.TrimEnd(';'));
            }
            Console.ReadLine();
        }
    }
}
