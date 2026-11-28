using System;

namespace SistemaPedido
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hola Mundo");
        }
    }

    public class Product
    {
        private string? _Brand {get;set;}
        private string? _Category {get;set;}
        private decimal _Price {get;set;}
        private int _Stock {get;set;}

        public Product(string Brand, string Category, decimal Price, int Stock)
        {
            _Brand = Brand;
            _Category = Category;
            _Price = Price;
            _Stock = Stock;
        }

        public void ShowProduct()
        {
            Console.WriteLine("Marca: "+_Brand);
            Console.WriteLine("Categoría: "+_Category);
            Console.WriteLine("Precio: "+_Price);
            Console.WriteLine("Stock: "+_Stock);
        }

    }
}