import type { ConteudoDaHistoria, Fala, Passo } from '../api/tipos';

export type Interacao = Extract<Passo, { tipo: 'compreensao' | 'suaVez' | 'escuta' | 'completar' }>;

export type RespostaDoAluno = { tipo: 'opcao'; indice: number } | { tipo: 'texto'; valor: string };

export interface ResultadoDaResposta {
  correta: boolean;
  respostaCerta: string;
  falaSeguinte?: Fala;
}

export interface RespostaRegistrada {
  indiceDoPasso: number;
  termo: string;
  correta: boolean;
  resposta: RespostaDoAluno;
}

const TIPOS_DE_INTERACAO: ReadonlySet<Passo['tipo']> = new Set(['compreensao', 'suaVez', 'escuta', 'completar']);

export function ehInteracao(passo: Passo): passo is Interacao {
  return TIPOS_DE_INTERACAO.has(passo.tipo);
}

export function textoDaFala(fala: Fala): string {
  return fala.trechos.map(trecho => trecho.en).join(' ');
}

const APOSTROFOS_VARIANTES = /[‘’ʼ`´]/g;

export function normalizarResposta(texto: string): string {
  return texto
    .toLowerCase()
    .normalize('NFD')
    .replace(/[̀-ͯ]/g, '')
    .replace(APOSTROFOS_VARIANTES, "'")
    .replace(/[^a-z0-9' ]/g, ' ')
    .replace(/\s+/g, ' ')
    .trim();
}

/** Evita colar `textoDepois` numa letra ou dígito ao montar a frase completa (ex.: "are" + "today." -> "are today."). */
export function comEspacoSeNecessario(textoDepois: string): string {
  return /^[a-z0-9]/i.test(textoDepois) ? ` ${textoDepois}` : textoDepois;
}

export function verificarResposta(interacao: Interacao, resposta: RespostaDoAluno): ResultadoDaResposta {
  if (interacao.tipo === 'completar') {
    const normalizada = resposta.tipo === 'texto' ? normalizarResposta(resposta.valor) : '';
    const correta = normalizada !== '' && interacao.respostas.some(certa => normalizarResposta(certa) === normalizada);
    return {
      correta,
      respostaCerta: `${interacao.textoAntes} ${interacao.respostas[0]}${comEspacoSeNecessario(interacao.textoDepois)}`,
      falaSeguinte: interacao.falaSeguinte,
    };
  }
  return {
    correta: resposta.tipo === 'opcao' && resposta.indice === interacao.correta,
    respostaCerta: interacao.opcoes[interacao.correta],
    falaSeguinte: interacao.tipo === 'suaVez' ? interacao.falaSeguinte : undefined,
  };
}

/** Sequência de passos de uma história e o placar das respostas. Não conhece tela, voz nem animação. */
export class MotorDaHistoria {
  readonly conteudo: ConteudoDaHistoria;
  private indiceAtual = -1;
  private readonly registradas: RespostaRegistrada[] = [];
  /** Por passo com opções embaralhadas: a posição na tela → o índice no conteúdo original. */
  private readonly ordens = new Map<number, number[]>();

  /**
   * Com `sorteio` (ex.: `Math.random`), as opções de cada interação aparecem em ordem aleatória: nas histórias
   * a certa costuma vir primeiro, e sem embaralhar dava para acertar sem ler. A API continua recebendo o índice
   * do conteúdo original (`indiceOriginal`).
   */
  constructor(conteudo: ConteudoDaHistoria, sorteio?: () => number) {
    this.conteudo = sorteio ? { ...conteudo, passos: conteudo.passos.map((passo, indice) => this.embaralhar(passo, indice, sorteio)) } : conteudo;
  }

  /** O índice da opção no conteúdo original, para a opção mostrada em `indice` no passo `indiceDoPasso`. */
  indiceOriginal(indiceDoPasso: number, indice: number): number {
    return this.ordens.get(indiceDoPasso)?.[indice] ?? indice;
  }

  private embaralhar(passo: Passo, indiceDoPasso: number, sorteio: () => number): Passo {
    if (!('opcoes' in passo)) return passo;
    const ordem = passo.opcoes.map((_, indice) => indice);
    for (let i = ordem.length - 1; i > 0; i--) {
      const j = Math.floor(sorteio() * (i + 1));
      [ordem[i], ordem[j]] = [ordem[j], ordem[i]];
    }
    this.ordens.set(indiceDoPasso, ordem);
    return { ...passo, opcoes: ordem.map(original => passo.opcoes[original]), correta: ordem.indexOf(passo.correta) };
  }

  get passoAtual(): Passo | undefined {
    return this.conteudo.passos[this.indiceAtual];
  }

  get comecou(): boolean {
    return this.indiceAtual >= 0;
  }

  get terminou(): boolean {
    return this.indiceAtual >= this.conteudo.passos.length;
  }

  /** De 0 (antes do primeiro passo) a 1 (depois do último). */
  get progresso(): number {
    const total = this.conteudo.passos.length;
    return total === 0 ? 1 : Math.min(1, Math.max(0, this.indiceAtual) / total);
  }

  get totalDeInteracoes(): number {
    return this.conteudo.passos.filter(ehInteracao).length;
  }

  get acertos(): number {
    return this.registradas.filter(resposta => resposta.correta).length;
  }

  get respostas(): readonly RespostaRegistrada[] {
    return this.registradas;
  }

  get termosErrados(): string[] {
    return [...new Set(this.registradas.filter(resposta => !resposta.correta).map(resposta => resposta.termo))];
  }

  get aguardandoResposta(): boolean {
    const passo = this.passoAtual;
    return passo !== undefined && ehInteracao(passo)
      && !this.registradas.some(resposta => resposta.indiceDoPasso === this.indiceAtual);
  }

  avancar(): Passo | undefined {
    if (this.aguardandoResposta) {
      throw new Error('Responda a interação antes de avançar.');
    }
    if (!this.terminou) {
      this.indiceAtual++;
    }
    return this.passoAtual;
  }

  responder(resposta: RespostaDoAluno): ResultadoDaResposta {
    const passo = this.passoAtual;
    if (!passo || !ehInteracao(passo)) {
      throw new Error('O passo atual não é uma interação.');
    }
    if (!this.aguardandoResposta) {
      throw new Error('Esta interação já foi respondida.');
    }
    const resultado = verificarResposta(passo, resposta);
    this.registradas.push({ indiceDoPasso: this.indiceAtual, termo: passo.termo, correta: resultado.correta, resposta });
    return resultado;
  }
}
