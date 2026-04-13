using System;
using System.Collections.Generic;
using System.Text;

namespace E_Commerce.Helper
{
    static class Helper
    {
        public static void CheckPrice(decimal price)
        {
            if(price<0)
            {
                Console.WriteLine("Qiymet menfi ola bilmez!");
            }

            


        }

        public static void CheckStock(int count)
        {
            if(count<0)
            {
                Console.WriteLine("Stock menfi ola bilmez!");
            }

        }

        public static void ProductIdCounter()
        {
            int id = 0;
            id++;

        }

    }
}
