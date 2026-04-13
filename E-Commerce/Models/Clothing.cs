using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Models
{
    internal class Clothing:Product
    {
        public int Size { get; set; }

        public Clothing( string name, decimal price, int stockCount, int size):base(name,price,stockCount)
        {
            Size = size;
        }

        public override void GetInfo()
        {
            Console.WriteLine("$ Id: {Id}, Name: {Name}, Price: {Price}, Stock Count: {StockCount}, Size: {Size}");
            
        }
        
    }
}
