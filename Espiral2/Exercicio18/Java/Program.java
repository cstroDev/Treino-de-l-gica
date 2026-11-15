import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe o diâmetro e a altura de DOIS cilindros:");
        double diametroCilindro1 = sc.nextDouble();
        double alturaCilindro1 = sc.nextDouble();
        double diametroCilindro2 = sc.nextDouble();
        double alturaCilindro2 = sc.nextDouble();

        double volumeCilindro1 = 3.141592653 * (((diametroCilindro1 / 2) * (diametroCilindro1 / 2)) * alturaCilindro1);
        double volumeCilindro2 = 3.141592653 * (((diametroCilindro2 / 2) * (diametroCilindro2 / 2)) * alturaCilindro2);
        boolean transferencia = volumeCilindro2 > volumeCilindro1;

        System.out.printf("O primeiro cilindro tem volume de %f\nO segundo cilindro tem volume de %f\nÉ possível transferir o primeiro para o segundo? %b", volumeCilindro1, volumeCilindro2, transferencia);

        sc.close();
    }

}