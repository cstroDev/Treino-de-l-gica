import java.util.Scanner;

class Program {

    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Informe a capacidade do tanque (em litros), a quantidade atual de combustível (em litros):");
        double capacidadeTanque = sc.nextDouble();
        double combustivelAtual = sc.nextDouble();

        double umQuartoTanque = capacidadeTanque / 4;
        boolean precisaAbastecer = combustivelAtual <= umQuartoTanque;

        System.out.printf("O carro precisa ser reabastecido? %b", precisaAbastecer);

        sc.close();
    }

}