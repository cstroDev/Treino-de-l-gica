namespace csharp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Informe o nome do livro, a quantidade de páginas e quantos segundos em média leva para ler uma página:");
        string nomeLivro = Console.ReadLine() ?? "";
        int qtdPaginas = int.Parse(Console.ReadLine() ?? "");
        int segundosPorPagina = int.Parse(Console.ReadLine() ?? "");

        double tempo = (double) qtdPaginas * segundosPorPagina / 3600;

        Console.WriteLine($"Você lerá {nomeLivro} em {tempo:F2} horas.");
    }
}