import prompt from 'prompt-sync';
let ler = prompt();

console.log("Informe o nome do livro, a quantidade de páginas e quantos segundos em média leva para ler uma página:");
let nomeLivro = ler();
let qtdPaginas = Number(ler());
let segundosPorPagina = Number(ler());

let tempo = qtdPaginas * segundosPorPagina / 3600;

console.log(`Você lerá ${nomeLivro} em ${tempo} horas.`);
