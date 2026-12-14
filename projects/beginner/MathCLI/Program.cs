namespace math_cli
{
    public class Program
    {
        private static int N1;
        private static int N2;

        public static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Debes ingresar un comando");
                return;
            }

            switch (args[0])
            {
                case "sum":
                    if (args.Length < 3)
                    {
                        Console.WriteLine("Uso: sum <numero1> <numero2>");
                        return;
                    }

                    if (int.TryParse(args[1], out N1) && int.TryParse(args[2], out N2))
                    {
                        Math.Sum(N1, N2);
                    }
                    else
                    {
                        Console.WriteLine("Ingrese números válidso");
                    }
                    break;

                case "substract":
                    if (args.Length < 3)
                    {
                        Console.WriteLine("Uso: substract <numero1> <numero2>");
                        return;
                    }

                    if (int.TryParse(args[1], out N1) && int.TryParse(args[2], out N2))
                    {
                        Math.Substract(N1, N2);
                    }
                    else
                    {
                        Console.WriteLine("Ingrese números válidso");
                    }
                    break;

                case "multiply":
                    if (args.Length < 3)
                    {
                        Console.WriteLine("Uso: multiply <numero1> <numero2>");
                        return;
                    }

                    if (int.TryParse(args[1], out N1) && int.TryParse(args[2], out N2))
                    {
                        Math.Multiply(N1, N2);
                    }
                    else
                    {
                        Console.WriteLine("Ingrese números válidso");
                    }
                    break;

                case "divide":
                    if (args.Length < 3)
                    {
                        Console.WriteLine("Uso: divide <numero1> <numero2>");
                        return;
                    }

                    if (int.TryParse(args[1], out N1) && int.TryParse(args[2], out N2))
                    {
                        Math.Divide(N1, N2);
                    }
                    else
                    {
                        Console.WriteLine("Ingrese números válidso");
                    }
                    break;

                case "help":
                    Console.WriteLine("Uso: MathCLI <operación> [...]");
                    Console.WriteLine("MathCLI {help}");
                    Console.WriteLine("MathCLI {version}");
                    Console.WriteLine("MathCLI {sum} <opciones>");
                    Console.WriteLine("MathCLI {substract} <opciones>");
                    Console.WriteLine("MathCLI {multiply} <opciones>");
                    Console.WriteLine("MathCLI {divide} <opciones>");
                    break;

                case "version":
                    Console.WriteLine("MathCLI v1.1.0");
                    break;

                default:
                    Console.WriteLine(
                        "Error: no se especificó una operación (utilice {help} para ayuda)"
                    );
                    break;
            }
        }
    }
}
