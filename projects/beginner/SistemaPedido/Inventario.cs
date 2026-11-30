using System;
using System.Collections.Generic;

namespace SistemaPedido
{
    public class Inventario
    {
        private int _IdInventario {get;}
        private Product _IdProduct {get;set;}
        private int _Stock {get;set;}

        public Inventario(int IdInventario, Product IdProduct, int Stock)
        {
            _IdInventario = IdInventario;
            _IdProduct = IdProduct;
            _Stock = Stock;
        }

        public void ReadInventario()
        {
            Console.WriteLine("Id: "+_IdProduct);
            Console.WriteLine("Producto: "+_IdProduct.GetIdProduct());
            Console.WriteLine("Stock: "+_Stock);            
        }

        public void UpdateStock(int newStock) => _Stock = newStock;

    }
}