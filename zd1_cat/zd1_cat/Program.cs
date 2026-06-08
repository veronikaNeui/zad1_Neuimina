using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace zd1_cat
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество котов: ");
            int catCount;

            // Пока пользователь не введёт целое положительное число выводим ошибку
            while (!int.TryParse(Console.ReadLine(), out catCount) || catCount <= 0)
            {
                Console.Write("Ошибка! Введите положительное целое число: ");
            }

            // Массив для хранения котор, размер массива-количество котов, которое ввел пользователь
            Cat[] cats = new Cat[catCount];

            // Ввод данных для каждого кота
            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"\n=== Ввод данных для кота №{i + 1} ===");

                // Вызываем методы из класса Cat 
                string name = Cat.InputName();
                double weight = Cat.InputWeight();

                // Создаем нового кота с введенными данными и добавляем его в массив
                cats[i] = new Cat(name, weight);
            }

            Console.WriteLine("\n=== Коты мяукают ===");
            foreach (Cat cat in cats)
            {
                cat.Meow();
            }

            Console.ReadKey();
        }

        /*static bool IsNameValid(string name)
        {
            // Если имя пустое, то сразу возвращаем false
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            // Проверяем каждый символ
            foreach (char ch in name)
            {
                if (!char.IsLetter(ch))
                    return false;
            }
            return true;
        }*/
    }
}
