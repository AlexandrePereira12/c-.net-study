namespace Aula06
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("=====================Verificador de par e impar=====================");
            Console.WriteLine("Digite um numero");
            int number = Convert.ToInt32(Console.ReadLine());

            int result = number % 2;

            if(result == 0)
            {
                Console.WriteLine("O numero é par");
            }
            else
            {
                Console.WriteLine("Impar");
            }
        }
    }
}