using ED_Grouper.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ED_Grouper
{
    public class Product
    {
        public List<string> ListProduct = new List<string>();
        public int Count { get; set; }
        public string Name { get; set; }
        public TypeStation TypeStation { get; set; }
        public string Station { get; set; }
        public string System { get; set; }
        public Landing Landing { get; set; }
        public int? LS { get; set; }
        public double LY { get; set; }
        public int? ProductQuantity { get; set; }
        public int? Price { get; set; }
        public string LastUpdate { get; set; }
        public List<Product> Products { get; set; }
        public Product()
        {}
        public Product(string name,string station, TypeStation typeStation, string system, Landing landing, int? ls, double ly, int? productQuantity,int? price, string lastUpdate)
        {
            Name = name;
            TypeStation = typeStation;
            Station = station;
            System = system;
            Landing = landing;
            LS = ls;
            LY = ly;
            ProductQuantity = productQuantity;
            Price = price;
            LastUpdate = lastUpdate;
        }
        public void AddNewToList(Product p)
        {
            if(Products == null)
                Products = new List<Product>();
            Products.Add(p);
            foreach(Product p2 in this.Products)
            {
                if (ListProduct.Contains(p2.Name))
                    continue;
                else
                    ListProduct.Add(p2.Name);
            }
            Count = Products.Count;
        }
    }
}
