import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe o ano:")
let ano = Number(ler());

let bissexto = ano % 4 == 0;

console.log(`É bissexto? ${bissexto}`);