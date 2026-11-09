import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe a cor do semáforo e se os carros estão parados:");
let corSemaforo = ler();
let carroParado = ler();

let verificacaoCor = "Verde";
let verificacaoCarro = "Sim";
let comparacao = corSemaforo == verificacaoCor && carroParado == verificacaoCarro;

console.log(`Pode atravessar? ${comparacao}`);