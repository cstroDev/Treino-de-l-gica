import prompt from 'prompt-sync';
let ler = prompt();

console.log(`Informe o valor que cada pessoa possui.
Informe se vão de carona.
Informe se vão comer no cinema.
informe se possui VR.
informe se ganhou os ingressos.`);

let valorPessoa1 = Number(ler());
let valorPessoa2 = Number(ler());
let temCarona = ler();
let comerCinema = ler();
let temVR = ler();
let ganhouIngresso = ler();

let verificaCarona = temCarona == "Sim";
let verificaComerCinema = comerCinema == "Sim";
let verificaVR = temVR == "Sim";
let verificaGanhouIngresso = ganhouIngresso == "Sim";

let valorCarona = 30 * 1 * (!verificaCarona);
let valorComida = 20 * 2 * (verificaComerCinema * (!verificaVR));
let valorIngresso = 30 * 2 * (!verificaGanhouIngresso);

let total = valorCarona + valorComida + valorIngresso;
let vaiDar = (valorPessoa1 + valorPessoa2) >= total;

console.log(`Vai dar certo o cinema? ${vaiDar}`);

