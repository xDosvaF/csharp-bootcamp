using System;
using System.Threading;

namespace Hilo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Thread hilo = new Thread(() =>
            {
                Console.WriteLine("Proceso en ejecución");
                Thread.Sleep(2000);
                Console.WriteLine("Proceso terminado");
            });

            hilo.Start();
            Console.WriteLine("Soy otro hilo en ejecución");
            hilo.Join();
        }
    }
}
