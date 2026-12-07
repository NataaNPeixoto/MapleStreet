import './visual/base.css';
import './vitrine.css';
import { NOMES_DAS_EXPRESSOES } from './personagens/expressoes';
import { ELENCO } from './personagens/fichas';
import { Personagem } from './personagens/personagem';
import type { NomeDaExpressao } from './personagens/tipos';
import { RelogioDaRua } from './visual/hora';

const ROTULOS: Record<NomeDaExpressao, string> = {
  neutra: 'Neutra', feliz: 'Feliz', triste: 'Triste', confusa: 'Confusa', surpresa: 'Surpresa',
};
const FRASE_DE_DEMONSTRACAO = 'Hello! Nice to meet you.';
const SEGUNDOS_POR_LETRA = 0.07;

new RelogioDaRua();

const palco = document.querySelector<SVGSVGElement>('#palco')!;
const elenco = document.querySelector<HTMLElement>('#elenco')!;
const expressoes = document.querySelector<HTMLElement>('#expressoes')!;
let atual: Personagem | null = null;

function criarBotao(texto: string, aoClicar: () => void): HTMLButtonElement {
  const botao = document.createElement('button');
  botao.type = 'button';
  botao.textContent = texto;
  botao.addEventListener('click', aoClicar);
  return botao;
}

function marcarAtivo(grupo: HTMLElement, indice: number): void {
  [...grupo.children].forEach((filho, posicao) => filho.classList.toggle('ativo', posicao === indice));
}

function carregar(indice: number): void {
  atual?.destruir();
  atual = new Personagem(palco, ELENCO[indice]);
  marcarAtivo(elenco, indice);
  marcarAtivo(expressoes, 0);
  palco.setAttribute('aria-label', ELENCO[indice].nome);
  document.querySelector<HTMLButtonElement>('#falar')!.disabled = false;
}

function demonstrarFala(): void {
  const personagem = atual;
  if (!personagem) return;
  const botao = document.querySelector<HTMLButtonElement>('#falar')!;
  botao.disabled = true;
  personagem.comecarAFalar();
  let inicio = 0;
  for (const palavra of FRASE_DE_DEMONSTRACAO.split(' ')) {
    setTimeout(() => { if (atual === personagem) personagem.animarPalavra(palavra, SEGUNDOS_POR_LETRA); }, inicio * 1000);
    inicio += palavra.replace(/[^a-z]/gi, '').length * SEGUNDOS_POR_LETRA + (/[.!?,]$/.test(palavra) ? 0.25 : 0.08);
  }
  setTimeout(() => {
    if (atual !== personagem) return;
    personagem.pararDeFalar();
    botao.disabled = false;
  }, inicio * 1000);
}

function reagir(reacao: (personagem: Personagem) => void): void {
  if (!atual) return;
  reacao(atual);
  marcarAtivo(expressoes, NOMES_DAS_EXPRESSOES.indexOf(atual.expressao));
}

ELENCO.forEach((ficha, indice) => elenco.append(criarBotao(ficha.nome, () => carregar(indice))));
NOMES_DAS_EXPRESSOES.forEach((nome, indice) => expressoes.append(criarBotao(ROTULOS[nome], () => {
  atual?.definirExpressao(nome);
  marcarAtivo(expressoes, indice);
})));
document.querySelector('#falar')!.addEventListener('click', demonstrarFala);
document.querySelector('#comemorar')!.addEventListener('click', () => reagir(personagem => personagem.comemorar()));
document.querySelector('#lamentar')!.addEventListener('click', () => reagir(personagem => personagem.lamentar()));

carregar(0);
