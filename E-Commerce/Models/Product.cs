using E_Commerce.İnterface;
using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Models
{
    public abstract class Product:IEntity
    {
        private static int _id = 0;
        public int Id { get; set; }

       
        public string Name { get; set; }
        
        private decimal _price;

        public decimal Price 
        {
            get { return _price; }
            set 
            {
                if (value < 0)
                    Console.WriteLine("Qiymet menfi oal bilmez");
                else
                    _price = value;
                
            }


        }

        public int StockCount { get; set; }

        public Product(string name, decimal price, int stockCount)
        {
            Id = ++_id;
            Name = name;
            Price = price;
            StockCount = stockCount;

        }

        public abstract void GetInfo();


    }
}
