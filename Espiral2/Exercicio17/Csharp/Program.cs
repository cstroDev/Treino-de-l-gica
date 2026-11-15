namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe a capacidade do tanque (em litros), a quantidade atual de combustível (em litros):");
        double capacidadeTanque = double.Parse(Console.ReadLine() ?? "");
        double combustivelAtual = double.Parse(Console.ReadLine() ?? "");

        double umQuartoTanque = capacidadeTanque / 4;
        bool precisaAbastecer = combustivelAtual <= umQuartoTanque;

        Console.WriteLine($"O carro precisa ser reabastecido? {precisaAbastecer}");
    }
}