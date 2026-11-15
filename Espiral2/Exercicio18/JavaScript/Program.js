import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe o diâmetro e a altura de DOIS cilindros:")
let diametroCilindro1 = Number(ler());
let alturaCilindro1 = Number(ler());
let diametroCilindro2 = Number(ler());
let alturaCilindro2 = Number(ler());

let volumeCilindro1 = 3.141592653 * (((diametroCilindro1 / 2) * (diametroCilindro1 / 2)) * alturaCilindro1);
let volumeCilindro2 = 3.141592653 * (((diametroCilindro2 / 2) * (diametroCilindro2 / 2)) * alturaCilindro2);
let transferencia = volumeCilindro2 > volumeCilindro1;

console.log(`O primeiro cilindro tem volume de ${volumeCilindro1} 
O segundo cilindro tem volume de ${volumeCilindro2} 
É possível transferir o primeiro para o segundo? ${transferencia}`);