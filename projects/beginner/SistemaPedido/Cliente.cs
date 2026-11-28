using System;

namespace SistemaPedido
{
    public class Cliente
    {
        private string? _Name {get;set;}
        private int _Nit {get;set;}

        public Cliente(string Name, int Nit)
        {
            _Name = Name;
            _Nit = Nit;
        }
    }
}