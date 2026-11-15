namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe o ano:");
        int ano = int.Parse(Console.ReadLine() ?? "");

        bool bissexto = ano % 4 == 0;

        Console.WriteLine($"É bissexto? {bissexto}");
    }
}