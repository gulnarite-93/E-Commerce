using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Models
{
    public class Store
    {
        public List<Product> Products { get; set; }

        public int ProductLimit { get; set; }

        public Store(int productLimit)
        {
            ProductLimit = productLimit;

        }

        public void AddProduct(Product product)
        {
            Products.Add(product);


        }

        public Product GetProductById(int id)
        {
            return Products.Find(p => p.Id == id);
        }

       
        

        public List <Product> FilterByPriceRange(decimal min, decimal max)
        {
            return Products.FindAll(p => p.Price >= min && p.Price <= max);
        }

        public Product FilterProductsByName(string name)
        {
            return Products.Find(p => p.Name == name);

        }

    }
}
