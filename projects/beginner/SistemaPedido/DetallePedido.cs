using System;

namespace SistemaPedido
{
    public class DetallePedido
    {
        private int _IdDetallePedido {get;set;}
        private Product _IdProduct {get;set;}
        private Pedido _IdPedido {get;set;}
        private int _Cantidad {get;set;}
        private int _Total {get;set;}

        public DetallePedido(int IdDetallePedido, Product IdProduct, Pedido IdPedido, int Cantidad, int Total)
        {
            _IdDetallePedido = IdDetallePedido;
            _IdProduct = IdProduct;
            _IdPedido = IdPedido;
            _Cantidad = Cantidad;
            _Total = Total;
        }


    }
}