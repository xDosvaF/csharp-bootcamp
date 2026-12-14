namespace math_cli
{
    public class Math
    {
        public static void Sum(int num1, int num2)
        {
            int res = num1 + num2;
            Console.WriteLine($"Sum: {res}");
        }

        public static void Substract(int num1, int num2)
        {
            int res = num1 - num2;
            Console.WriteLine($"Substract: {res}");
        }

        public static void Multiply(int num1, int num2)
        {
            int res = num1 * num2;
            Console.WriteLine($"Multiply: {res}");
        }

        public static void Divide(int num1, int num2)
        {
            if (num2 == 0)
            {
                Console.WriteLine("Error: <num2> debe ser diferente a 0");
                return;
            }
            int res = num1 / num2;
            Console.WriteLine($"Divide: {res}");
        }
    }
}
