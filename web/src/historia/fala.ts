import type { Personagem } from '../personagens/personagem';
import { escolherVoz, PERFIS_DE_VOZ, planejarPalavras, SEGUNDOS_POR_LETRA, SEGUNDOS_POR_LETRA_LENTO, type PerfilDeVoz, type PalavraPlanejada } from './voz';

export interface OpcoesDaFala {
  lento: boolean;
  /** Recebe a posição da palavra sendo dita no texto, ou -1 quando a fala acaba. */
  aoMudarDePalavra?: (posicao: number) => void;
}

const PERFIL_PADRAO: PerfilDeVoz = { preferencias: [], feminina: true };

/** Faz um personagem falar com a voz do navegador, mexendo a boca. Uma fala por vez: uma nova interrompe a anterior. */
export class Narrador {
  private vozes: SpeechSynthesisVoice[] = [];
  private idDaFala = 0;
  private encerrarAtual?: () => void;
  /** Mantém uma referência forte ao enunciado em andamento: no Chrome, sem essa referência, o enunciado pode ser coletado pelo GC e perder os eventos. */
  private enunciadoAtual?: SpeechSynthesisUtterance;
  private readonly temSintese = typeof window !== 'undefined' && 'speechSynthesis' in window;

  constructor() {
    if (!this.temSintese) return;
    const carregar = () => { this.vozes = speechSynthesis.getVoices(); };
    carregar();
    speechSynthesis.addEventListener('voiceschanged', carregar);
  }

  interromper(): void {
    this.idDaFala++;
    if (this.temSintese) speechSynthesis.cancel();
    this.encerrarAtual?.();
    this.encerrarAtual = undefined;
  }

  falar(personagem: Personagem, texto: string, opcoes: OpcoesDaFala): Promise<void> {
    this.interromper();
    const id = this.idDaFala;
    const plano = planejarPalavras(texto, opcoes.lento);
    const segundosPorLetra = opcoes.lento ? SEGUNDOS_POR_LETRA_LENTO : SEGUNDOS_POR_LETRA;

    if (this.temSintese && this.vozes.length === 0) {
      this.vozes = speechSynthesis.getVoices();
    }

    return new Promise(resolver => {
      const temporizadores: ReturnType<typeof setTimeout>[] = [];
      let terminou = false;
      let recebeuLimites = false;
      let comecou = false;
      let simulando = false;
      let temporizadorDeFimDaSimulacao: ReturnType<typeof setTimeout> | undefined;

      const encerrar = () => {
        if (terminou) return;
        terminou = true;
        temporizadores.forEach(clearTimeout);
        // A fala nunca chegou a começar de verdade: cancela para não deixar áudio sem dono.
        if (!comecou && this.temSintese) speechSynthesis.cancel();
        personagem.pararDeFalar();
        opcoes.aoMudarDePalavra?.(-1);
        resolver();
      };
      this.encerrarAtual = encerrar;

      const animar = (palavra: PalavraPlanejada) => {
        opcoes.aoMudarDePalavra?.(palavra.posicao);
        personagem.animarPalavra(palavra.palavra, segundosPorLetra);
      };

      // Sem os limites de palavra do navegador, a boca segue o tempo estimado.
      const simular = (encerrarNoFim: boolean) => {
        if (simulando) return;
        simulando = true;
        for (const palavra of plano.palavras) {
          temporizadores.push(setTimeout(() => { if (!recebeuLimites) animar(palavra); }, palavra.inicio * 1000));
        }
        if (encerrarNoFim) {
          temporizadorDeFimDaSimulacao = setTimeout(encerrar, plano.duracao * 1000 + 150);
          temporizadores.push(temporizadorDeFimDaSimulacao);
        }
      };

      personagem.comecarAFalar();
      const voz = escolherVoz(this.vozes, PERFIS_DE_VOZ[personagem.ficha.codigo] ?? PERFIL_PADRAO);
      if (!this.temSintese || !voz) {
        simular(true);
        return;
      }

      const enunciado = new SpeechSynthesisUtterance(texto);
      enunciado.voice = voz;
      enunciado.lang = voz.lang;
      enunciado.rate = opcoes.lento ? 0.7 : 1;
      this.enunciadoAtual = enunciado;
      enunciado.onstart = () => {
        if (terminou || id !== this.idDaFala) return;
        comecou = true;
        // A voz começou de verdade (ainda que atrasada): a simulação não encerra mais a fala, só o onend.
        if (temporizadorDeFimDaSimulacao !== undefined) {
          clearTimeout(temporizadorDeFimDaSimulacao);
          temporizadorDeFimDaSimulacao = undefined;
        }
        temporizadores.push(setTimeout(() => { if (!recebeuLimites) simular(false); }, 250));
        // Vigia: se onend/onerror nunca chegarem, encerra mesmo assim.
        temporizadores.push(setTimeout(() => {
          if (terminou || id !== this.idDaFala) return;
          encerrar();
        }, (plano.duracao / enunciado.rate) * 2000 + 3000));
      };
      enunciado.onboundary = evento => {
        if (terminou || id !== this.idDaFala || (evento.name && evento.name !== 'word')) return;
        recebeuLimites = true;
        const palavra = plano.palavras.find(p => evento.charIndex >= p.posicao && evento.charIndex < p.posicao + p.palavra.length)
          ?? plano.palavras.find(p => p.posicao >= evento.charIndex);
        if (palavra) animar(palavra);
      };
      enunciado.onend = () => {
        if (terminou || id !== this.idDaFala) return;
        encerrar();
      };
      enunciado.onerror = evento => {
        if (terminou || id !== this.idDaFala) return;
        if (!comecou && evento.error !== 'interrupted' && evento.error !== 'canceled') {
          // Erro antes de começar (ex.: voz indisponível no momento): cai para a simulação em vez de travar a fala.
          simular(true);
        } else {
          encerrar();
        }
      };
      speechSynthesis.speak(enunciado);
      temporizadores.push(setTimeout(() => { if (!comecou && id === this.idDaFala) simular(true); }, 1500));
    });
  }
}
