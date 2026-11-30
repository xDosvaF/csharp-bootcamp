using System;

namespace SistemaPedido
{
    public class Product
    {
        private int _IdProduct {get;set;}
        public string? _Brand {get;set;}
        private string? _Category {get;set;}
        private decimal _Price {get;set;}

        public Product(string Brand, string Category, decimal Price)
        {
            _Brand = Brand;
            _Category = Category;
            _Price = Price;
        }

        public void ShowProduct()
        {
            Console.WriteLine("Marca: "+_Brand);
            Console.WriteLine("Categoría: "+_Category);
            Console.WriteLine("Precio: "+_Price);
        }

        public decimal GetPrice() => _Price;
        public int GetIdProduct() => _IdProduct;
    }
}