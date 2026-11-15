import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe a capacidade do tanque (em litros), a quantidade atual de combustível (em litros):");
let capacidadeTanque = Number(ler());
let combustivelAtual = Number(ler());

let umQuartoTanque = capacidadeTanque / 4;
let precisaAbastecer = combustivelAtual <= umQuartoTanque;

console.log(`O carro precisa ser reabastecido? ${precisaAbastecer}`);
