namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(@"Informe o valor que cada pessoa possui.
Informe se vão de carona.
Informe se vão comer no cinema.
informe se possui VR.
informe se ganhou os ingressos.");

        double valorPessoa1 = double.Parse(Console.ReadLine() ?? "");
        double valorPessoa2 = double.Parse(Console.ReadLine() ?? "");
        string temCarona = Console.ReadLine() ?? "";
        string comerCinema = Console.ReadLine() ?? "";
        string temVR = Console.ReadLine() ?? "";
        string ganhouIngrasso = Console.ReadLine() ?? "";

        bool verificaCarona = temCarona == "Sim";
        bool verificaComerCinema = comerCinema == "Sim";
        bool verificaVR = temVR == "Sim";
        bool verificaGanhouIngresso = ganhouIngrasso == "Sim";

        int valorCarona = Convert.ToInt32(!verificaCarona);
        int valorComer = Convert.ToInt32(verificaComerCinema);
        int vr = Convert.ToInt32(!verificaVR);
        int ingresso = Convert.ToInt32(!verificaGanhouIngresso);

        int valorTotal = (30 * 1 * valorCarona) + (20 * 2 * valorComer * vr) + (30 *  2 * ingresso);
        bool vaiDar = (valorPessoa1 + valorPessoa2) >= valorTotal;
        
        Console.WriteLine($"Vai dar certo o cinema? {vaiDar}");
    }
}