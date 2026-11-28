using System;

namespace SistemaPedido
{
    public class Pedido
    {
        private List<Product> _listProduct {get;set;}
        private decimal _Total {get;set;}
        private readonly DateTime DateNow = DateTime.Today();

        public void AddProduct(Product product)
        {
            _listProduct.Add(product);
            _Total += product.GetPrice();
            Console.WriteLine("\nSe ha añadido correctamente!\n");   
        }

        public void RemoveProduct(string Brand)
        {
            var remove = _listProduct.Find(p => p.Brand == Brand);
            if(remove != null)
            {
                _listProduct.Remove(remove);
                _Total -= remove.GetPrice();
                Console.WriteLine("\nProducto removido completamente \n");
                return;
            }
            Console.WriteLine("No se ha encontrado el producto");
            return;
        }
    }
}