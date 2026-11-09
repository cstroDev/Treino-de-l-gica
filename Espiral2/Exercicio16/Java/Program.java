import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe o nome do livro, a quantidade de páginas e quantos segundos em média leva para ler uma página:");
        String nomeLivro = sc.nextLine();
        int qtdPaginas = sc.nextInt();
        int segundosPorPagina = sc.nextInt();

        double tempo = (double) qtdPaginas * (double) segundosPorPagina / 3600;

        System.out.printf("Você lerá %s em %.2f horas.", nomeLivro, tempo);
        
        sc.close();
    }

}