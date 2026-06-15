using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;
namespace zd1_KachalinSemen_2
{
    class Shop
    {
        private Dictionary<Product, int> products;
        public Dictionary<Product, int> Products { get { return products; } set { products = value; } }
        public Shop()
        {
            Products = new Dictionary<Product, int>();
        }
        public void AddProduct(Product product, int count)
        {
            products.Add(product, count);
        }
        public void WriteAllProducts()
        {
            Console.WriteLine("Список продуктов: ");
            foreach (var product in products)
            {
                MessageBox.Show($"{product.Key.GetInfo()}, Количество: {product.Value}");
            }
        }
        public void CreateProduct(string name, decimal price,int Count)
        {
            Product product = new Product(name, price);
            products.Add(product, Count);
        }
        public void Sell(Product product)
        {
            if (products.ContainsKey(product))
            {
                if (products[product] == 0)
                {
                    MessageBox.Show("Нет в наличии!");
                }
                else
                {
                    products[product]--;
                }
            }
            else
            {
                MessageBox.Show("Товар не найден!");
            }
           
        }
        public void Sell(string ProductName)
        {
            Product ToSell = FindByName(ProductName);
            if (ToSell != null)
            {
                this.Sell(ToSell);
                
            }
            else
            {
                MessageBox.Show("Товар не найден!");
            }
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
        public decimal MoneyShop(Product nameProducte,string moneyShop)
        {
            decimal money = nameProducte.Price;
            return Convert.ToDecimal(moneyShop) + money;
        }
        public decimal MoneyShop(string nameProducte, string moneyShop)
        {
            decimal money = FindByName(nameProducte).Price;
            return Convert.ToDecimal(moneyShop) + money;
        }
    }
}
