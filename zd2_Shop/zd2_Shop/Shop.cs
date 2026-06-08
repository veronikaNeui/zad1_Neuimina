using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Shop
{
    class Shop
    {
        private Dictionary<Product, int> products;
        private decimal profit; // Добавляем прибыль магазина

        public Shop()
        {
            products = new Dictionary<Product, int>();
            profit = 0; // при создании прибыль равна нулю
        }

        public void AddProduct(Product product, int count)
        {
            if (products.ContainsKey(product))
            {
                products[product] += count;
            }
            else
            {
                products.Add(product, count);
            }
        }

        public void CreateProduct(string name, decimal price, int count)
        {
            products.Add(new Product(name, price), count);
        }

        public void WriteAllProducts()
        {
            Console.WriteLine("Список продуктов: ");
            foreach (var product in products)
            {
                Console.WriteLine(product.Key.GetInfo() + "; Количество: " + product.Value);
            }
            Console.WriteLine($"Прибыль магазина: {profit} руб.");
        }

        public Product FindByName(string name)
        {
            foreach (var product in products.Keys)
            {
                if (product.Name == name)
                {
                    return product;
                }
            }
            return null;
        }

        // Продажа товара
        public void Sell(Product product)
        {
            if (products.ContainsKey(product))
            {
                if (products[product] == 0)
                {
                    Console.WriteLine("Нет в наличии!");
                }
                else
                {
                    products[product]--;
                    profit += product.Price; // прибыль увеличивается на стоимость товара
                    Console.WriteLine($"Товар \"{product.Name}\" продан за {product.Price} руб.");
                }
            }
            else
            {
                Console.WriteLine("Товар не найден!");
            }
        }

        // Перегрузка: продажа товара по имени
        public void Sell(string ProductName)
        {
            Product ToSell = FindByName(ProductName);
            if (ToSell != null)
            {
                this.Sell(ToSell);
            }
            else
            {
                Console.WriteLine("Товар не найден!");
            }
        }

        // Перегрузка: продажа нескольких товаров
        public void Sell(string ProductName, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше 0!");
                return;
            }

            Product ToSell = FindByName(ProductName);
            if (ToSell != null)
            {
                if (products.ContainsKey(ToSell))
                {
                    if (products[ToSell] < count)
                    {
                        Console.WriteLine($"Недостаточно товара! В наличии: {products[ToSell]}, запрошено: {count}");
                    }
                    else
                    {
                        products[ToSell] -= count;
                        profit += ToSell.Price * count;
                        Console.WriteLine($"Продано {count} шт. товара \"{ProductName}\" на сумму {ToSell.Price * count} руб.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Товар не найден!");
            }
        }

        // Перегрузка метода для расчета прибыли магазина
        public decimal GetProfit()
        {
            return profit;
        }

        // Перегрузка с округлением
        public decimal GetProfit(int roundingDigits)
        {
            return Math.Round(profit, roundingDigits);
        }

        // Перегрузка с выводом сообщения
        public void GetProfit(bool showMessage)
        {
            if (showMessage)
            {
                Console.WriteLine($"Текущая прибыль магазина: {profit} руб.");
            }
        }

        public Dictionary<Product, int> GetAllProducts()
        {
            return products;
        }
        // подсчитывается общее кол-во товаров
        public int GetTotalItems()
        {
            int total = 0;
            foreach (var item in products.Values)
            {
                total += item;
            }
            return total;
        }
    }
}
