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