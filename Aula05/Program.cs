namespace Aula05
{
    public class Program
    {
        public static void Main()
        {

            Console.WriteLine("=========Calculador simples =========");

            Console.WriteLine("Digite o numero 1");
            int number1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o numero 2");
            int number2 = Convert.ToInt32(Console.ReadLine());

            int sum = number1 + number2;
            int sub = number1 - number2;
            int mult = number1 * number2;
            int div = number1 / number2;
            int module = number1 % number2;

            Console.WriteLine("Soma: " + sum);
            Console.WriteLine("Subtração: " + sub);
            Console.WriteLine("Multiplicação: " + mult);
            Console.WriteLine("Dvisisão: " + div);
            Console.WriteLine("Resto: " + module);
        }
    }
}