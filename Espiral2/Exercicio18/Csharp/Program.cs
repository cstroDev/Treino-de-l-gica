namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe o diâmetro e a altura de DOIS cilindros:");
        double diametroCilindro1 = double.Parse(Console.ReadLine() ?? "");
        double alturaCilindro1 = double.Parse(Console.ReadLine() ?? "");
        double diametroCilindro2 = double.Parse(Console.ReadLine() ?? "");
        double alturaCilindro2 = double.Parse(Console.ReadLine() ?? "");

        double volumeCilindro1 = 3.141592653 * (((diametroCilindro1 / 2) * (diametroCilindro1 / 2)) * alturaCilindro1);
        double volumeCilindro2 = 3.141592653 * (((diametroCilindro2 / 2) * (diametroCilindro2 / 2)) * alturaCilindro2);
        bool transferencia = volumeCilindro2 > volumeCilindro1;

        Console.WriteLine($@"O primeiro cilindro tem volume de {volumeCilindro1}
O segundo cilindro tem volume de {volumeCilindro2}
É possível transferir o primeiro para o segundo? {transferencia}");
    }
}