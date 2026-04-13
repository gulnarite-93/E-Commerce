using E_Commerce.Models;
using System.Collections.Specialized;

namespace E_Commerce
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Store-un limitini daxil edin: ");

            int limit = int.Parse(Console.ReadLine());

            Store store = new Store(limit);

            store.Products = new List<Product>();

            string deyer;

            bool isexit = true;


            do
            {
                Console.WriteLine("---Menyu---");
                Console.WriteLine("1.Mehsul elave et");
                Console.WriteLine("2.Mehsula bax");
                Console.WriteLine("3.Ada gore axtaris et");
                Console.WriteLine("4.Qiymet araligina gore filtrle");
                Console.WriteLine("5.Mehsulu sil");
                Console.WriteLine("6.Endirim tetbiq et");
                Console.WriteLine("7.Cixis");

                deyer = Console.ReadLine();

                switch (deyer)
                {
                    case "1":
                        Console.WriteLine("1.Elektronika, 2-Geyim");
                        string secim = Console.ReadLine();
                        Console.WriteLine("Mehsul adi daxil edin: ");
                        string ad = Console.ReadLine();
                        Console.WriteLine("Qiymet: ");
                        decimal qiymet = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Stok: ");
                        int stock = int.Parse(Console.ReadLine());
                        
                        if(secim=="1")
                        {
                            Console.WriteLine("Zemanet: ");
                            int warranty = int.Parse(Console.ReadLine());
                            Electronics electronics = new Electronics(ad, qiymet, stock, warranty);
                            store.AddProduct(electronics);
                            
                        }

                        else
                        {
                            Console.WriteLine("Olcu: ");
                            int size = int.Parse(Console.ReadLine());
                            Clothing clothing = new Clothing(ad, qiymet, stock, size);
                            store.AddProduct(clothing);
                        }

                        break;




                    case "2":
                        store.Products.ForEach(p => p.GetInfo());

                        break;

                    case "3":
                        Console.WriteLine("Axtarilan ad: ");
                        string searchName = Console.ReadLine();
                        var found = store.FilterProductsByName(searchName);
                        if (found != null)
                            found.GetInfo();
                        else
                            Console.WriteLine("Tapilmadi");

                            break;

                    case "4":
                        Console.WriteLine("Minimum: ");
                        decimal min = decimal.Parse(Console.ReadLine());
                        Console.WriteLine("Maximum: ");
                        decimal max = decimal.Parse(Console.ReadLine());
                        store.FilterByPriceRange(min, max).ForEach(p => p.GetInfo());

                        break;

                    case "5":
                        Console.WriteLine("Silinecek Id: ");
                        int id = int.Parse(Console.ReadLine());
                        store.Products.RemoveAll(p => p.Id == id);
                        Console.WriteLine("Silindi.");

                        break;


                    case "6":
                        store.Products.ForEach(p => p.Price -= p.Price * 0.10m);
                        Console.WriteLine("Endirim tetbiq olundu.");

                        break;

                    case "7":
                        isexit = false;
                        Console.WriteLine("Cixis");
                        break;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;


                }







            }

            while (isexit);

























        }
    }
}
