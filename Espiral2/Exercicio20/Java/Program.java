import java.io.Console;
import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe o valor que cada pessoa possui.\nInforme se vão de carona.\nInforme se vão comer no cinema.\nInforme se possui VR.\nInforme se ganhou os ingressos.");

        double valorPessoa1 = sc.nextDouble();
        double valorPessoa2 = sc.nextDouble();
        sc.nextLine();
        String temCarona = sc.nextLine();
        String comerCinema = sc.nextLine();
        String temVR = sc.nextLine();
        String ganhouIngresso = sc.nextLine();

        boolean verificaCarona = temCarona.equals("Sim");
        boolean verificaComerCinema = comerCinema.equals("Sim");
        boolean verificaVR = temVR.equals("Sim");
        boolean verificaGanhouIngresso = ganhouIngresso.equals("Sim");

        int valorCarona = !verificaCarona ? 1 : 0;
        int valorComer = verificaComerCinema ? 1 : 0;
        int vr = !verificaVR ? 1 : 0;
        int ingresso = !verificaGanhouIngresso ? 1 : 0;      

        int valorTotal = (30 * 1 * valorCarona) + (20 * 2 * valorComer * vr) + (30 * 2 * ingresso);
        boolean vaiDar = (valorPessoa1 + valorPessoa2) >= valorTotal;

        System.out.printf("Vai dar certo o cinema? %b", vaiDar);

        sc.close();
    }

}