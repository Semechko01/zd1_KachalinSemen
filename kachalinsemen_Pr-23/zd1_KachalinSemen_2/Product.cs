using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd1_KachalinSemen_2
{
    class Product
    {
 
        private decimal price;
        private string name;
        public decimal Price { get { return price; } set { price = value; } }
        public string Name { get { return name; } set { name = value; } }
        public Product(string NameProducte, decimal PriceProducte)
        {
            Price = PriceProducte;
            Name = NameProducte;

        }
        public string GetInfo()
        {
            return $"Название: {name}, Цена: {price}";
        }

    }
}
