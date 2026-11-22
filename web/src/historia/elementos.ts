import type { Fala } from '../api/tipos';
import type { Interacao, RespostaDoAluno, ResultadoDaResposta } from './motor';

let contadorDeTraducao = 0;

export type LadoDaFala = 'esquerda' | 'direita';

const ICONE_DE_SOM = '<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true"><path d="M3 9v6h4l5 5V4L7 9H3zm13.5 3a4.5 4.5 0 0 0-2.5-4v8a4.5 4.5 0 0 0 2.5-4zM14 3.2v2.1a7 7 0 0 1 0 13.4v2.1a9 9 0 0 0 0-17.6z"/></svg>';

const ROTULOS_DAS_INTERACOES: Record<Interacao['tipo'], string> = {
  compreensao: 'Compreensão',
  suaVez: 'Sua vez',
  escuta: 'Escuta',
  completar: 'Complete',
};

function criar<K extends keyof HTMLElementTagNameMap>(tag: K, classe: string, texto?: string): HTMLElementTagNameMap[K] {
  const elemento = document.createElement(tag);
  elemento.className = classe;
  if (texto !== undefined) elemento.textContent = texto;
  return elemento;
}

export function montarAbertura(tituloPt: string, nomeDoTema: string): HTMLElement {
  const abertura = criar('section', 'abertura');
  abertura.append(
    criar('span', 'abertura-rotulo', `Maple Street · ${nomeDoTema}`),
    criar('h1', '', tituloPt),
    criar('p', '', 'Toque nas palavras sublinhadas para ver a tradução e no botão roxo para ouvir de novo.'),
  );
  return abertura;
}

export function montarNarracao(texto: string): HTMLElement {
  return criar('p', 'narracao', texto);
}

export interface FalaMontada {
  elemento: HTMLElement;
  botaoOuvir: HTMLButtonElement;
  /** Destaca o trecho que contém a posição (no texto da fala); -1 limpa o destaque. */
  marcarPalavraDita(posicao: number): void;
}

export function montarFala(fala: Fala, nomeDoFalante: string, lado: LadoDaFala): FalaMontada {
  const elemento = criar('div', `fala fala-${lado}`);
  const balao = criar('div', 'fala-balao');
  const texto = criar('p', '');
  const intervalos: { trecho: HTMLElement; inicio: number; fim: number }[] = [];
  let posicao = 0;
  fala.trechos.forEach((trecho, indice) => {
    if (indice > 0) {
      texto.append(' ');
      posicao += 1;
    }
    const elementoDoTrecho = criar('span', 'trecho', trecho.en);
    elementoDoTrecho.dataset.traducao = trecho.pt;
    elementoDoTrecho.tabIndex = 0;
    const idDaTraducao = `traducao-${++contadorDeTraducao}`;
    elementoDoTrecho.setAttribute('aria-describedby', idDaTraducao);
    const traducao = criar('span', 'sr-only', trecho.pt);
    traducao.id = idDaTraducao;
    texto.append(elementoDoTrecho, traducao);
    intervalos.push({ trecho: elementoDoTrecho, inicio: posicao, fim: posicao + trecho.en.length });
    posicao += trecho.en.length;
  });
  const botaoOuvir = criar('button', 'botao-ouvir');
  botaoOuvir.type = 'button';
  botaoOuvir.setAttribute('aria-label', 'Ouvir de novo');
  botaoOuvir.innerHTML = ICONE_DE_SOM;
  balao.append(texto, botaoOuvir);
  elemento.append(criar('span', 'fala-nome', nomeDoFalante), balao);
  return {
    elemento,
    botaoOuvir,
    marcarPalavraDita: alvo => intervalos.forEach(({ trecho, inicio, fim }) => trecho.classList.toggle('dito', alvo >= inicio && alvo < fim)),
  };
}

/** Opções com até este número de letras cabem numa linha mesmo numa coluna estreita (um terço da caixa no tablet). */
export const LETRAS_DA_OPCAO_CURTA = 18;

/** Três opções curtas vão lado a lado quando a caixa é larga (ver `.opcoes-tres` no CSS); frases mais longas ficam uma por linha, sem quebrar. */
export function cabemEmTresColunas(opcoes: string[]): boolean {
  return opcoes.length === 3 && opcoes.every(opcao => opcao.length <= LETRAS_DA_OPCAO_CURTA);
}

export interface InteracaoMontada {
  elemento: HTMLElement;
  obterResposta(): RespostaDoAluno | null;
  mostrarResultado(resultado: ResultadoDaResposta, resposta: RespostaDoAluno): void;
  focar(): void;
}

export function montarInteracao(interacao: Interacao, aoMudarResposta: () => void, aoPedirAudio?: () => void): InteracaoMontada {
  const elemento = criar('section', 'interacao');
  elemento.append(criar('span', 'interacao-tipo', ROTULOS_DAS_INTERACOES[interacao.tipo]), criar('h3', '', interacao.pergunta));

  if (interacao.tipo === 'escuta' && aoPedirAudio) {
    const botao = criar('button', 'botao-escutar');
    botao.type = 'button';
    botao.innerHTML = `${ICONE_DE_SOM} Ouvir`;
    botao.addEventListener('click', aoPedirAudio);
    const linha = criar('div', 'escuta');
    linha.append(botao);
    elemento.append(linha);
  }

  if (interacao.tipo === 'completar') {
    const lacuna = criar('p', 'lacuna');
    const campo = criar('input', '');
    campo.type = 'text';
    campo.autocomplete = 'off';
    campo.spellcheck = false;
    campo.setAttribute('autocapitalize', 'none');
    campo.setAttribute('enterkeyhint', 'done');
    campo.setAttribute('aria-label', 'Palavra que falta');
    campo.addEventListener('input', aoMudarResposta);
    lacuna.append(`${interacao.textoAntes} `, campo, interacao.textoDepois);
    elemento.append(lacuna, criar('span', 'dica', interacao.dica));
    return {
      elemento,
      obterResposta: () => (campo.value.trim() ? { tipo: 'texto', valor: campo.value.trim() } : null),
      mostrarResultado: resultado => {
        campo.disabled = true;
        campo.classList.add(resultado.correta ? 'certa' : 'errada');
        if (!resultado.correta) campo.value = interacao.respostas[0];
      },
      focar: () => campo.focus({ preventScroll: true }),
    };
  }

  const opcoes = criar('div', `opcoes${cabemEmTresColunas(interacao.opcoes) ? ' opcoes-tres' : ''}`);
  let escolhida = -1;
  const botoes = interacao.opcoes.map((texto, indice) => {
    const botao = criar('button', 'opcao', texto);
    botao.type = 'button';
    botao.setAttribute('aria-pressed', 'false');
    botao.addEventListener('click', () => {
      escolhida = indice;
      botoes.forEach((outro, posicao) => {
        const selecionada = posicao === indice;
        outro.classList.toggle('selecionada', selecionada);
        outro.setAttribute('aria-pressed', String(selecionada));
      });
      aoMudarResposta();
    });
    return botao;
  });
  opcoes.append(...botoes);
  elemento.append(opcoes);
  return {
    elemento,
    obterResposta: () => (escolhida >= 0 ? { tipo: 'opcao', indice: escolhida } : null),
    mostrarResultado: resultado => {
      botoes.forEach((botao, indice) => {
        botao.disabled = true;
        botao.classList.remove('selecionada');
        botao.setAttribute('aria-pressed', 'false');
        if (indice === interacao.correta) botao.classList.add('certa');
        else if (indice === escolhida && !resultado.correta) botao.classList.add('errada');
      });
    },
    focar: () => botoes[0]?.focus({ preventScroll: true }),
  };
}

export function montarResumo(acertos: number, total: number, termosErrados: string[], xpGanho?: number): HTMLElement {
  const resumo = criar('section', 'resumo');
  const numero = criar('div', 'numero');
  numero.append(criar('b', '', `${acertos}/${total}`), criar('span', '', 'Acertos'));
  const numeros = criar('div', 'numeros');
  numeros.append(numero);
  if (xpGanho !== undefined) {
    const numeroDeXp = criar('div', 'numero');
    numeroDeXp.append(criar('b', '', `+${xpGanho}`), criar('span', '', 'XP'));
    numeros.append(numeroDeXp);
  }
  const revisao = termosErrados.length > 0
    ? criar('p', 'resumo-texto', `Vão voltar nas próximas histórias: ${termosErrados.join(', ')}`)
    : criar('p', 'resumo-texto', 'Nenhum erro: nada para revisar desta vez.');
  resumo.append(criar('h2', '', 'História concluída!'), numeros, revisao);
  return resumo;
}
