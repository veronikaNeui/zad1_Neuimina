using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd2_Shop
{
    class Product
    {
        private decimal price;
        private string name;

        public Product(string Name, decimal Price)
        {
            name = Name;
            price = Price;
        }

        // прим. можно упростить до выражения, используя =>
        public string GetInfo()
        {
            return $"Наименование: {name}; Цена: {price}";
        }

        // Свойства для доступа к полям
        public string Name
        {
            get { return name; }
        }

        public decimal Price
        {
            get { return price; }
        }
    }
}
