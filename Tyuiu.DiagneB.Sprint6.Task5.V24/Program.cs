using System;
using Tyuiu.DiagneB.Sprint6.Task5.V24.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task5.V24
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #6 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Методы. Файлы и массивы                                                                *");
            Console.WriteLine("* Задание #5 | Вариант #24");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Прочитать данные из файла. Вывести все элементы, равные 0.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask5V24.txt");
            if (!File.Exists(path)) File.WriteAllText(path, "0\n-3\n0\n5\n0\n");
            Console.WriteLine("path = " + path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(string.Join(", ", ds.LoadFromDataFile(path)));
            Console.ReadLine();
        }
    }
}
