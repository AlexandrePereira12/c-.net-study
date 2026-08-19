namespace Aula04;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("--------------CADASTRO DE USUARIO--------------");

        //Solicitar o nome do usuario
        Console.WriteLine("Digite seu nome: ");
        string name = Console.ReadLine();

        //Solicitar a idade do usuario
        Console.WriteLine("Digite sua idade: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Nome do usuario: " + name);
        Console.WriteLine("Idade do usuario: " + age);
    }
}