using System;

namespace SistemaPedido
{
    public class Pedido
    {
        private List<DetallePedido> _ListDetallePedido {get;set;}
        private Cliente _IdCliente {get;set;}
        private decimal _Total {get;set;}
        private readonly DateTime DateNow = DateTime.Today;
        private bool State {get;set;}

        public void AddProduct(DetallePedido product)
        {
            _ListDetallePedido.Add(product);
            Console.WriteLine("\nSe ha añadido correctamente!\n");   
        }

        public void RemoveProduct(string Brand)
        {
            
        }
    }
}