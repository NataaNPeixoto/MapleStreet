import { enderecoDoAudio } from '../api/cliente';
import type { AudioPreparado } from '../api/tipos';
import type { Personagem } from '../personagens/personagem';
import { alinharPalavras, inicioDasPalavras, linhaDosVisemas } from './fonemas';
import type { PrecargaDeAudios } from './precarga';
import { escolherVoz, PERFIS_DE_VOZ, planejarPalavras, SEGUNDOS_POR_LETRA, SEGUNDOS_POR_LETRA_LENTO, type PerfilDeVoz, type PalavraPlanejada } from './voz';

export interface OpcoesDaFala {
  lento: boolean;
  /** Código de quem fala, para o servidor escolher a voz. Sem ele, a fala usa a voz do navegador. */
  codigoDoFalante?: string;
  /** Recebe a posição da palavra sendo dita no texto, ou -1 quando a fala acaba. */
  aoMudarDePalavra?: (posicao: number) => void;
}

type CriarAudio = (endereco: string) => HTMLAudioElement;

const PERFIL_PADRAO: PerfilDeVoz = { preferencias: [], feminina: true };

/** Se o áudio não começar a tocar neste tempo (preparo + carga), a fala vai pela voz do navegador (o áudio continua sendo gerado e fica no cache). */
const MS_DE_ESPERA_PELO_AUDIO = 8000;
/** Folga do vigia além da duração do áudio, caso o `ended` nunca chegue. */
const MS_DE_FOLGA_DO_VIGIA = 3000;

/**
 * Faz um personagem falar, mexendo a boca. Uma fala por vez: uma nova interrompe a anterior.
 * Com a pré-carga, toca o áudio da voz Kokoro gerado no servidor e move a boca pelos fonemas desse áudio;
 * se o áudio não vier (voz desligada, ainda baixando, erro, demora ou autoplay bloqueado), usa a voz do navegador.
 */
export class Narrador {
  private vozes: SpeechSynthesisVoice[] = [];
  private idDaFala = 0;
  private encerrarAtual?: () => void;
  /** Mantém uma referência forte ao enunciado em andamento: no Chrome, sem essa referência, o enunciado pode ser coletado pelo GC e perder os eventos. */
  private enunciadoAtual?: SpeechSynthesisUtterance;
  private readonly temSintese = typeof window !== 'undefined' && 'speechSynthesis' in window;

  constructor(
    private readonly precarga?: PrecargaDeAudios,
    private readonly criarAudio: CriarAudio = endereco => new Audio(endereco),
  ) {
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
    if (this.precarga && opcoes.codigoDoFalante) {
      return this.falarComAudioDoServidor(this.precarga, opcoes.codigoDoFalante, personagem, texto, opcoes, id);
    }
    return this.falarComVozDoNavegador(personagem, texto, opcoes, id);
  }

  private falarComAudioDoServidor(
    precarga: PrecargaDeAudios,
    codigoDoFalante: string,
    personagem: Personagem,
    texto: string,
    opcoes: OpcoesDaFala,
    id: number,
  ): Promise<void> {
    return new Promise(resolver => {
      let terminou = false;
      let comecou = false;
      let audio: HTMLAudioElement | undefined;
      let quadro: number | undefined;
      let vigia: ReturnType<typeof setTimeout> | undefined;
      const tempoLimite = setTimeout(() => cairParaONavegador(), MS_DE_ESPERA_PELO_AUDIO);

      const aoTerminarOAudio = () => encerrar();
      const aoFalharOAudio = () => (comecou ? encerrar() : cairParaONavegador());

      /** Solta o áudio e os temporizadores desta tentativa. */
      const limpar = () => {
        terminou = true;
        clearTimeout(tempoLimite);
        clearTimeout(vigia);
        if (quadro !== undefined) cancelAnimationFrame(quadro);
        if (audio) {
          audio.removeEventListener('ended', aoTerminarOAudio);
          audio.removeEventListener('error', aoFalharOAudio);
          // Pausar rejeita um play() pendente (o áudio atrasado não começa a tocar por cima do fallback);
          // tirar o src e recarregar interrompe o download e solta o elemento.
          audio.pause();
          audio.removeAttribute('src');
          audio.load();
          audio = undefined;
        }
      };

      const encerrar = () => {
        if (terminou) return;
        limpar();
        personagem.pararDeFalar();
        opcoes.aoMudarDePalavra?.(-1);
        resolver();
      };
      this.encerrarAtual = encerrar;

      const cairParaONavegador = () => {
        if (terminou || id !== this.idDaFala) return;
        limpar();
        // A fala do navegador passa a ser a fala atual (ela registra o próprio encerramento).
        void this.falarComVozDoNavegador(personagem, texto, opcoes, id).then(resolver);
      };

      const tocar = (preparado: AudioPreparado) => {
        if (terminou || id !== this.idDaFala) return;
        // O tempo-limite continua valendo até o play() resolver: um áudio que não carrega também cai no navegador.
        const linha = linhaDosVisemas(preparado.fonemas);
        const inicios = inicioDasPalavras(preparado.fonemas);
        const palavras = planejarPalavras(texto, false).palavras;
        // As palavras faladas nem sempre batem uma a uma com as escritas (números, travessões): alinha antes.
        const escritaDaFalada = alinharPalavras(inicios.length, palavras.map(palavra => palavra.palavra));
        let visemaAtual = -1;
        let palavraAtual = -1;
        let escritaAtual = -1;

        const acompanhar = () => {
          if (terminou || !audio) return;
          const tempo = audio.currentTime;
          let indice = visemaAtual;
          while (indice + 1 < linha.length && linha[indice + 1].tempo <= tempo) indice++;
          if (indice !== visemaAtual) {
            visemaAtual = indice;
            personagem.mostrarBoca(`visema-${linha[indice].visema}`);
          }
          let palavra = palavraAtual;
          while (palavra + 1 < escritaDaFalada.length && inicios[palavra + 1] <= tempo) palavra++;
          if (palavra !== palavraAtual) {
            palavraAtual = palavra;
            const escrita = escritaDaFalada[palavra];
            if (escrita !== escritaAtual) {
              escritaAtual = escrita;
              opcoes.aoMudarDePalavra?.(palavras[escrita].posicao);
            }
          }
          quadro = requestAnimationFrame(acompanhar);
        };

        audio = this.criarAudio(enderecoDoAudio(preparado.hash));
        audio.addEventListener('ended', aoTerminarOAudio);
        audio.addEventListener('error', aoFalharOAudio);
        audio.play().then(() => {
          if (terminou || id !== this.idDaFala) return;
          clearTimeout(tempoLimite);
          comecou = true;
          personagem.comecarAFalar();
          vigia = setTimeout(encerrar, preparado.duracao * 1000 + MS_DE_FOLGA_DO_VIGIA);
          acompanhar();
        }, cairParaONavegador);
      };

      // O catch cobre também uma exceção dentro de `tocar` (ex.: resposta malformada): a fala nunca fica sem resolver.
      precarga.obter(texto, codigoDoFalante, opcoes.lento).then(tocar).catch(cairParaONavegador);
    });
  }

  /** A voz do navegador (Web Speech API), com a boca seguindo os limites de palavra ou um tempo estimado. */
  private falarComVozDoNavegador(personagem: Personagem, texto: string, opcoes: OpcoesDaFala, id: number): Promise<void> {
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
