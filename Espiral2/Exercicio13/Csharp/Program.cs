namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe um número:");
        int n = int.Parse(Console.ReadLine() ?? "");
        
        bool par = n % 2 == 0;

        Console.WriteLine($"Número é par? {par}");
    }
}