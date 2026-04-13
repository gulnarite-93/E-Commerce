using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Models
{
    public class Electronics:Product
    {
        public int WarrantyMonth { get; set; }

        public Electronics( string name, decimal price, int stockCount, int warrantyMonth):base(name,price,stockCount)
        {
            WarrantyMonth = warrantyMonth;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Id: {Id},Name:{Name}, Price: {Price}, Stock Count: {StockCount}, Warranty Month: {WarrantyMonth}");

            
            
        }

    }
}
