namespace Aula07
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("==========Operadores de atribuição==========");

            int x = 10;
            Console.WriteLine("Valor inical da variavel x = " + x);

            x = 20;
            Console.WriteLine("Novo valor da variavel x = " + x);

            x++;
            Console.WriteLine("Novo valor da variavel x = " + x);

            x+=10;
            Console.WriteLine("Novo valor da variavel x = " + x);

            x -= 10;
            Console.WriteLine("Novo valor da variavel x = " + x);
        }
    }
}