using System;
using System.IO;
using Tyuiu.MatyushenkoSV.Sprint5.Task7.V3.Lib;

namespace Tyuiu.MatyushenkoSV.Sprint5.Task7.V3
{
    internal class Program
    {
        static void Main(string[] args) 
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Матюшенко С. В. | ИИПб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Матюшенко Савелий Владимирович | ИИПб-26-1                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask7V3.txt, в котором есть набор  *");
            Console.WriteLine("* символьных данных. Удалить все русские буквы из файла. Полученный       *");
            Console.WriteLine("* результат сохранить в файл OutPutDataFileTask7V3.txt.                   *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine(@"C:\", "DataSprint5", "InPutDataFileTask7V3.txt"); 
            Console.WriteLine("Данные находятся в файле: " + path);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************"); 

            string pathSaveFile = ds.LoadDataAndSave(path);
            Console.WriteLine("Результат сохранён в файле: " + pathSaveFile);
            Console.WriteLine("Содержимое файла:");
            Console.WriteLine(File.ReadAllText(pathSaveFile));

            Console.ReadKey();
        }
    }
}