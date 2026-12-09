import type { Ajuda, Fala } from '../api/tipos';
import { ICONES } from '../util/icones';
import type { Interacao, RespostaDoAluno, ResultadoDaResposta } from './motor';

let contadorDeTraducao = 0;

export type LadoDaFala = 'esquerda' | 'direita';

const ICONE_DE_SOM = ICONES.som;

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

/**
 * A dica da abertura, que muda com a ajuda do nível: tradução ao tocar (A2), escondida atrás do "ver tradução" (B1)
 * ou só no resumo (B2), e o Devagar travado até ouvir.
 */
export function dicaDaAbertura(ajuda?: Pick<Ajuda, 'traducaoEscondida' | 'devagarSoDepoisDeOuvir' | 'traducaoSoNoResumo'>): string {
  const devagar = ajuda?.devagarSoDepoisDeOuvir ? ' O Devagar libera depois de ouvir a fala uma vez.' : '';
  if (ajuda?.traducaoSoNoResumo) {
    return `Aqui é tudo em inglês: a tradução das falas fica guardada para o resumo, no fim. Toque no botão verde para ouvir de novo.${devagar}`;
  }
  const traducao = ajuda?.traducaoEscondida
    ? 'A tradução fica guardada: toque em “ver tradução” só se precisar,'
    : 'Toque nas palavras sublinhadas para ver a tradução';
  return `${traducao} e no botão verde para ouvir de novo.${devagar}`;
}

/** O começo da história: o bairro e o lugar, o título em português e a dica de como usar a ajuda. */
export function montarAbertura(tituloPt: string, nomeDoTema: string, bairro = 'Maple Street', ajuda?: Ajuda): HTMLElement {
  const abertura = criar('section', 'abertura');
  abertura.append(
    criar('span', 'abertura-rotulo', `${bairro} · ${nomeDoTema}`),
    criar('h1', '', tituloPt),
    criar('p', '', dicaDaAbertura(ajuda)),
  );
  return abertura;
}

/** O carimbo da interação respondida: "certo!" ou "quase!" (decorativo; o resultado é anunciado pelo rodapé). */
export function montarCarimbo(correta: boolean): HTMLElement {
  const carimbo = criar('span', `carimbo ${correta ? 'carimbo-ok' : 'carimbo-erro'}`, correta ? 'certo!' : 'quase!');
  carimbo.setAttribute('aria-hidden', 'true');
  return carimbo;
}

/** A narração da história; com `emIngles` (B2, ADR 019) ela vem em inglês e ganha `lang="en"`. */
export function montarNarracao(texto: string, emIngles = false): HTMLElement {
  const narracao = criar('p', 'narracao', texto);
  if (emIngles) narracao.lang = 'en';
  return narracao;
}

export interface FalaMontada {
  elemento: HTMLElement;
  botaoOuvir: HTMLButtonElement;
  /** Destaca o trecho que contém a posição (no texto da fala); -1 limpa o destaque. */
  marcarPalavraDita(posicao: number): void;
}

export interface OpcoesDaFala {
  /**
   * Tradução escondida (B1, ADR 018): tocar nos trechos não mostra mais a tradução; um botão "ver tradução" na fala
   * revela a frase inteira em português (e esconde de novo).
   */
  traducaoEscondida?: boolean;
  /** Tradução só no resumo (B2, ADR 019): nem tradução ao tocar nem o botão "ver tradução" — a fala é só inglês. */
  traducaoSoNoResumo?: boolean;
}

/** O botão "ver tradução" e a tradução da fala inteira, escondida até o aluno pedir. */
function montarTraducaoDaFala(fala: Fala): HTMLElement {
  const caixa = criar('div', 'fala-ajuda');
  const botao = criar('button', 'botao-traducao');
  botao.type = 'button';
  const traducao = criar('p', 'fala-traducao', fala.trechos.map(trecho => trecho.pt).join(' '));
  traducao.id = `traducao-da-fala-${++contadorDeTraducao}`;
  traducao.lang = 'pt-BR';
  traducao.hidden = true;
  botao.setAttribute('aria-controls', traducao.id);
  const atualizar = () => {
    botao.setAttribute('aria-expanded', String(!traducao.hidden));
    botao.innerHTML = `${traducao.hidden ? ICONES.olho : ICONES.olhoFechado}${traducao.hidden ? 'ver tradução' : 'esconder tradução'}`;
  };
  botao.addEventListener('click', () => {
    traducao.hidden = !traducao.hidden;
    atualizar();
  });
  atualizar();
  caixa.append(botao, traducao);
  return caixa;
}

export function montarFala(fala: Fala, nomeDoFalante: string, lado: LadoDaFala, opcoes: OpcoesDaFala = {}): FalaMontada {
  const elemento = criar('div', `fala fala-${lado}`);
  const balao = criar('div', 'fala-balao');
  const texto = criar('p', 'fala-texto');
  texto.lang = 'en';
  const intervalos: { trecho: HTMLElement; inicio: number; fim: number }[] = [];
  let posicao = 0;
  fala.trechos.forEach((trecho, indice) => {
    if (indice > 0) {
      texto.append(' ');
      posicao += 1;
    }
    // Com a tradução escondida (ou só no resumo), o trecho só serve ao destaque da palavra dita: sem foco, sem tradução ao tocar.
    const semTraducao = opcoes.traducaoEscondida || opcoes.traducaoSoNoResumo;
    const elementoDoTrecho = criar('span', semTraducao ? 'trecho trecho-sem-traducao' : 'trecho', trecho.en);
    texto.append(elementoDoTrecho);
    if (!semTraducao) {
      elementoDoTrecho.dataset.traducao = trecho.pt;
      elementoDoTrecho.tabIndex = 0;
      const idDaTraducao = `traducao-${++contadorDeTraducao}`;
      elementoDoTrecho.setAttribute('aria-describedby', idDaTraducao);
      const traducao = criar('span', 'sr-only', trecho.pt);
      traducao.id = idDaTraducao;
      texto.append(traducao);
    }
    intervalos.push({ trecho: elementoDoTrecho, inicio: posicao, fim: posicao + trecho.en.length });
    posicao += trecho.en.length;
  });
  const botaoOuvir = criar('button', 'botao-ouvir');
  botaoOuvir.type = 'button';
  botaoOuvir.setAttribute('aria-label', 'Ouvir de novo');
  botaoOuvir.innerHTML = ICONE_DE_SOM;
  balao.append(criar('span', 'fala-nome', nomeDoFalante), texto);
  if (opcoes.traducaoEscondida && !opcoes.traducaoSoNoResumo) balao.append(montarTraducaoDaFala(fala));
  elemento.append(balao, botaoOuvir);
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

/**
 * A ajuda do nível que muda a interação: com `perguntasEmIngles`, a pergunta, as opções da compreensão e a dica vêm
 * em inglês do servidor (aqui só ganham `lang="en"`, para o leitor de tela pronunciar certo); com
 * `escutaFraseInteira`, as opções da escuta são frases inteiras, uma por linha (`.opcoes-frases`); com
 * `escutaFalaInteira` (B2), falas inteiras de até duas frases, uma por linha e quebrando linha (`.opcoes-falas`), e o
 * botão diz "Ouvir a fala".
 */
export type AjudaDaInteracao = Pick<Ajuda, 'perguntasEmIngles' | 'escutaFraseInteira' | 'escutaFalaInteira'>;

export function montarInteracao(interacao: Interacao, aoMudarResposta: () => void, aoPedirAudio?: () => void, ajuda?: AjudaDaInteracao): InteracaoMontada {
  const elemento = criar('section', `interacao interacao-${interacao.tipo}`);
  const tipo = criar('span', 'interacao-tipo');
  tipo.innerHTML = ICONES.brilho;
  tipo.append(ROTULOS_DAS_INTERACOES[interacao.tipo]);
  const pergunta = criar('h3', '', interacao.pergunta);
  if (ajuda?.perguntasEmIngles) pergunta.lang = 'en';
  elemento.append(tipo, pergunta);

  if (interacao.tipo === 'escuta' && aoPedirAudio) {
    const botao = criar('button', 'botao-escutar');
    botao.type = 'button';
    botao.innerHTML = `${ICONE_DE_SOM} ${ajuda?.escutaFalaInteira ? 'Ouvir a fala' : 'Ouvir'}`;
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
    lacuna.lang = 'en';
    lacuna.append(`${interacao.textoAntes} `, campo, interacao.textoDepois);
    const dica = criar('span', 'dica', interacao.dica);
    if (ajuda?.perguntasEmIngles) dica.lang = 'en';
    elemento.append(lacuna, dica);
    return {
      elemento,
      obterResposta: () => (campo.value.trim() ? { tipo: 'texto', valor: campo.value.trim() } : null),
      mostrarResultado: resultado => {
        elemento.append(montarCarimbo(resultado.correta));
        campo.disabled = true;
        campo.classList.add(resultado.correta ? 'certa' : 'errada');
        if (!resultado.correta) campo.value = interacao.respostas[0];
      },
      focar: () => campo.focus({ preventScroll: true }),
    };
  }

  const falas = interacao.tipo === 'escuta' && ajuda?.escutaFalaInteira;
  const frases = interacao.tipo === 'escuta' && (ajuda?.escutaFraseInteira || falas);
  const opcoes = criar('div', `opcoes${frases ? ' opcoes-frases' : cabemEmTresColunas(interacao.opcoes) ? ' opcoes-tres' : ''}${falas ? ' opcoes-falas' : ''}`);
  let escolhida = -1;
  const botoes = interacao.opcoes.map((texto, indice) => {
    // A letra (A, B, C…) é decorativa: o nome acessível do botão continua sendo só o texto da opção.
    const botao = criar('button', 'opcao');
    const letra = criar('span', 'opcao-letra', String.fromCharCode(65 + indice));
    letra.setAttribute('aria-hidden', 'true');
    const textoDaOpcao = criar('span', 'opcao-texto', texto);
    // Em "Sua vez" e "Escuta" as opções são frases em inglês (leitor de tela com a pronúncia certa); no B1, a compreensão também.
    if (interacao.tipo !== 'compreensao' || ajuda?.perguntasEmIngles) textoDaOpcao.lang = 'en';
    botao.append(letra, textoDaOpcao);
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
      elemento.append(montarCarimbo(resultado.correta));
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
