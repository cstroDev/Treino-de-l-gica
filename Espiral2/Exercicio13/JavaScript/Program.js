import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe um número:");
let n = Number(ler());

let par = n % 2 == 0;

console.log(`Número é par? ${par}`);