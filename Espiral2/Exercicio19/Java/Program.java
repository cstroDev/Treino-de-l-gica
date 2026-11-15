import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe o ano:");
        int ano = sc.nextInt();

        boolean bissexto = ano % 4 == 0;

        System.out.printf("É bissexto? %b", bissexto);

        sc.close();
    }

}