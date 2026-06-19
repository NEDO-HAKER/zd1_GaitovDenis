using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt_zadanie1_2_Gaitov
{
    class Shop
    {
        private Dictionary<Product, int> products;

        public Shop()
        {
            products = new Dictionary<Product, int>();
        }

        public void AddProduct(Product product, int count)
        {
            products.Add(product, count);
        }

        public string WriteAllProduct()
        {
            string rez = "список продуктов:";

            foreach (var product in products)
            {
                rez += product.Key.GetInfo() + "количество" + product.Value;
            }
            return rez;
        }


        public void CreateProduct(string name, decimal price, int count)
        {
            products.Add(new Product(name, price), count);
        }


        public string Sell(Product product)
        {
            if (products.ContainsKey(product))
            {
                if (products[product] == 0) return "Нет в наличии!";
                else
                {
                    products[product]--;
                    return "Купили";
                }
            }
            else return "Товар не найден!";
        }


        public Product FindByName(string name)
        {
            foreach (var product in products.Keys)
            {
                if (product.Name == name) return product;
            }
            return null;
        }



        public string Sell(string ProductName)
        {
            Product ToSell = FindByName(ProductName);
            if (ToSell != null) return this.Sell(ToSell);
            else return "Товар не найден!";
        }


        public decimal Sell(string ProductName, decimal Count)
        {
            Product product = FindByName(ProductName);

            return Count + product.Price;
        }
    }
}
