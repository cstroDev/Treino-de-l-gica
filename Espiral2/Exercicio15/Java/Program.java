import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe a cor do semáforo e se os carros estão parados:");
        String corSemaforo = sc.nextLine();
        String carroParado = sc.nextLine();

        String verificaCor = "Verde";
        String verificaCarro = "Sim";
        boolean comparacao = corSemaforo.equals(verificaCor) && carroParado.equals(verificaCarro);
        
        System.out.printf("Pode atravessar? %s", comparacao);
        
        sc.close();
    }

}