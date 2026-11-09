namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe a cor do semáforo e se os carros estão parados:");
        string corSemaforo = Console.ReadLine() ?? "";
        string carroParado = Console.ReadLine() ?? "";

        string verificacaoCor = "Verde";
        string verificacaoCarro = "Sim";
        bool comparacao = corSemaforo == verificacaoCor && carroParado == verificacaoCarro;

        Console.WriteLine($"Pode atravessar? {comparacao}");
    }
}