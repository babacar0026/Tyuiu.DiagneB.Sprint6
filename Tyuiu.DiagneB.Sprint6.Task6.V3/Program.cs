using System;
using Tyuiu.DiagneB.Sprint6.Task6.V3.Lib;

namespace Tyuiu.DiagneB.Sprint6.Task6.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            Console.Title = "Спринт #6 | Выполнил: Диань Б. | ИБКСб-25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #6                                                               *");
            Console.WriteLine("* Тема: Методы. Обработка текста из файла                                                     *");
            Console.WriteLine("* Задание #6 | Вариант #3");
            Console.WriteLine("* Выполнил: Диань Бабакар | ИБКСб-25-1");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("УСЛОВИЕ: " + @"Вывести слова в которых встречается буква r в результирующую строку.");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("ИСХОДНЫЕ ДАННЫЕ:");
            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask6V3.txt");
            if (!File.Exists(path)) File.WriteAllText(path, "apple orange banana rabbit");
            Console.WriteLine("path = " + path);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("РЕЗУЛЬТАТ:");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine(ds.CollectTextFromFile(path));
            Console.ReadLine();
        }
    }
}
