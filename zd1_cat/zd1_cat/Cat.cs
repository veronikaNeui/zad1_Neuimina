using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1_cat
{
    class Cat
    {
        private string name;   // скрытое поле
        private double weight; // скрытое поле для веса

        public string Name // свойство, реализуем инкапсуляцию
        {
            // получение значения - просто возврат name
            get
            {
                return name;
            }
            // установка значения - используем проверку
            set
            {
                bool OnlyLetters = true;
                // ключ. слово value - это то, что хотят свойству присвоить
                foreach (var ch in value)
                {
                    if (!char.IsLetter(ch))
                    {
                        OnlyLetters = false;
                    }
                }

                if (OnlyLetters)
                {
                    name = value;
                }
                else
                {
                    Console.WriteLine($"{value} - неправильное имя!!!");
                }
            }
        }
        // Свойство для веса
        public double Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0 && value <=21.9)
                {
                    weight = value;
                }
                else if (value <=0)
                {
                    Console.WriteLine($"Вес {value} - некорректный вес! Вес должен быть положительным числом.");
                }
                else if (value>=21.9)
                {
                    Console.WriteLine($"{value} - неправильный вес!!! Максимальный вес кота не может превышать 21.9");
                }
            }
        }

        public Cat (string CatName, double CatWeight)
        {
            Name = CatName;
            Weight = CatWeight;
        }

        public static string InputName()
        {
            string name;
            do
            {
                Console.Write("Введите имя кота (только буквы): ");
                name = Console.ReadLine();


            } while (name == null || !IsOnlyLetters(name)); // Повторяем, пока имя пустое или содержит не буквы

            return name;
        }

        public static double InputWeight()
        {
            double weight;
            do
            {
                Console.Write("Введите вес кота (до 21.9 кг): ");

            } while (!double.TryParse(Console.ReadLine(), out weight) || weight <= 0 || weight > 21.9); // Повторяем, пока вес не число, не положительный или больше 21.9

            return weight;
        }

        private static bool IsOnlyLetters(string str)
        {
            foreach (char c in str)
            {
                // Если находим символ который не буквы
                if (!char.IsLetter(c))  
                {
                    return false;
                }
            }
            return true;
        }

        public void Meow()
        {
            Console.WriteLine($"{name} (вес: {weight} кг): МЯЯЯЯУ!!!!");
        
        }

        /*public void SetCatName(string CatName)
        {

            bool OnlyLetters = true;

            foreach (var ch in CatName)
            {
                if (!char.IsLetter(ch))
                {
                    OnlyLetters = false;
                }
            }

            if (OnlyLetters)
                name = CatName;
            else
                Console.WriteLine($"{CatName} - неправильное имя!!!");
        }
        public void SetCatWeight(double CatWeight)
        {
            if (CatWeight > 0)
                weight = CatWeight;
            else
                Console.WriteLine($"{CatWeight} - неправильный вес!!!");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Кот: {name}, Вес: {weight} кг");
        }*/

    }
}
