int idade;

Console.WriteLine("---Validação de idade---");
Console.Write("Digite sua idade: ");
idade = int.Parse(Console.ReadLine());

if (idade >= 18)
{
    Console.WriteLine("ACESSO PERMITIDO!");
}
else
{
    Console.WriteLine("Acesso negado: Usuário menor de idade");
}