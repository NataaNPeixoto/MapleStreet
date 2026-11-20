// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { VozIndisponivelErro } from '../api/cliente';
import type { AudioPreparado } from '../api/tipos';
import type { Personagem } from '../personagens/personagem';
import { Narrador } from './fala';
import type { PrecargaDeAudios } from './precarga';

interface EventoDeLimite { name: string; charIndex: number }
interface EventoDeErro { error: string }

class SpeechSynthesisUtteranceFake {
  text: string;
  voice: unknown = null;
  lang = '';
  rate = 1;
  onstart: (() => void) | null = null;
  onboundary: ((evento: EventoDeLimite) => void) | null = null;
  onend: (() => void) | null = null;
  onerror: ((evento: EventoDeErro) => void) | null = null;

  constructor(text: string) {
    this.text = text;
  }
}

const VOZ_INGLESA = { name: 'Fake English Voice', lang: 'en-US' };

let speechSynthesisFake: {
  getVoices: ReturnType<typeof vi.fn>;
  addEventListener: ReturnType<typeof vi.fn>;
  cancel: ReturnType<typeof vi.fn>;
  speak: ReturnType<typeof vi.fn>;
};

function instalarSintesesFalsa(): void {
  speechSynthesisFake = {
    getVoices: vi.fn(() => [VOZ_INGLESA]),
    addEventListener: vi.fn(),
    cancel: vi.fn(),
    speak: vi.fn(),
  };
  (globalThis as unknown as Record<string, unknown>).speechSynthesis = speechSynthesisFake;
  (globalThis as unknown as Record<string, unknown>).SpeechSynthesisUtterance = SpeechSynthesisUtteranceFake;
  if (typeof window !== 'undefined') {
    (window as unknown as Record<string, unknown>).speechSynthesis = speechSynthesisFake;
    (window as unknown as Record<string, unknown>).SpeechSynthesisUtterance = SpeechSynthesisUtteranceFake;
  }
}

function ultimoEnunciado(): SpeechSynthesisUtteranceFake {
  const chamada = speechSynthesisFake.speak.mock.calls.at(-1);
  if (!chamada) throw new Error('speak não foi chamado');
  return chamada[0] as SpeechSynthesisUtteranceFake;
}

function criarPersonagemFalso() {
  return {
    ficha: { codigo: 'lia' },
    comecarAFalar: vi.fn(),
    animarPalavra: vi.fn(),
    pararDeFalar: vi.fn(),
    mostrarBoca: vi.fn(),
  } as unknown as Personagem;
}

beforeEach(() => {
  vi.useFakeTimers();
  instalarSintesesFalsa();
});

afterEach(() => {
  vi.useRealTimers();
});

describe('Narrador', () => {
  it('fala normal: onstart, onboundary e onend resolvem a promessa e terminam com -1', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();
    const aoMudarDePalavra = vi.fn();

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, aoMudarDePalavra });
    const enunciado = ultimoEnunciado();

    enunciado.onstart?.();
    enunciado.onboundary?.({ name: 'word', charIndex: 0 });
    enunciado.onend?.();
    await promessa;

    expect(personagem.comecarAFalar).toHaveBeenCalled();
    expect(personagem.pararDeFalar).toHaveBeenCalled();
    expect(aoMudarDePalavra).toHaveBeenLastCalledWith(-1);
  });

  it('interromper durante a fala resolve a promessa anterior e a nova continua', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();

    const primeira = narrador.falar(personagem, 'First', { lento: false });
    const primeiroEnunciado = ultimoEnunciado();
    primeiroEnunciado.onstart?.();

    const segunda = narrador.falar(personagem, 'Second', { lento: false });
    await expect(primeira).resolves.toBeUndefined();

    const segundoEnunciado = ultimoEnunciado();
    expect(segundoEnunciado).not.toBe(primeiroEnunciado);
    segundoEnunciado.onstart?.();
    segundoEnunciado.onend?.();
    await expect(segunda).resolves.toBeUndefined();
  });

  it('início atrasado (mais de 1,5s) não resolve antes do onend chegar', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();
    let resolvida = false;

    const promessa = narrador.falar(personagem, 'Hello there friend', { lento: false }).then(() => { resolvida = true; });
    const enunciado = ultimoEnunciado();

    // Passa do temporizador de 1,5s que dispararia a simulação com encerramento.
    await vi.advanceTimersByTimeAsync(1600);
    expect(resolvida).toBe(false);

    // A voz começa de verdade, ainda que atrasada: cancela o fim simulado e espera o onend real.
    enunciado.onstart?.();
    await vi.advanceTimersByTimeAsync(2000);
    expect(resolvida).toBe(false);

    enunciado.onend?.();
    await promessa;
    expect(resolvida).toBe(true);
  });

  it('fala que nunca começa resolve pela simulação e cancela a síntese ao encerrar', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();

    const promessa = narrador.falar(personagem, 'Hi', { lento: false });
    const chamadasDeCancelAntes = speechSynthesisFake.cancel.mock.calls.length;

    await vi.advanceTimersByTimeAsync(10000);
    await promessa;

    expect(personagem.pararDeFalar).toHaveBeenCalled();
    expect(speechSynthesisFake.cancel.mock.calls.length).toBeGreaterThan(chamadasDeCancelAntes);
  });

  it('onend que não chega é resolvido pelo vigia armado no onstart', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();

    const promessa = narrador.falar(personagem, 'Hello there friend', { lento: false });
    const enunciado = ultimoEnunciado();
    enunciado.onstart?.();

    await vi.advanceTimersByTimeAsync(20000);
    await promessa;

    expect(personagem.pararDeFalar).toHaveBeenCalled();
  });

  it('erro antes de começar (diferente de interrupted/canceled) cai para a simulação', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();
    const aoMudarDePalavra = vi.fn();

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, aoMudarDePalavra });
    const enunciado = ultimoEnunciado();

    enunciado.onerror?.({ error: 'synthesis-failed' });
    await vi.advanceTimersByTimeAsync(10000);
    await promessa;

    expect(personagem.animarPalavra).toHaveBeenCalled();
    expect(aoMudarDePalavra).toHaveBeenLastCalledWith(-1);
  });

  it('erro "interrupted" encerra direto, sem simular', async () => {
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false });
    const enunciado = ultimoEnunciado();

    enunciado.onerror?.({ error: 'interrupted' });
    await promessa;

    expect(personagem.pararDeFalar).toHaveBeenCalled();
  });

  it('sem voz em inglês, cai para a simulação sem chamar speak', async () => {
    speechSynthesisFake.getVoices.mockReturnValueOnce([{ name: 'Only Portuguese', lang: 'pt-BR' }]);
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();

    const promessa = narrador.falar(personagem, 'Hi', { lento: false });

    await vi.advanceTimersByTimeAsync(5000);
    await promessa;

    expect(speechSynthesisFake.speak).not.toHaveBeenCalled();
    expect(personagem.pararDeFalar).toHaveBeenCalled();
  });

  it('recarrega as vozes em falar() quando a lista estava vazia', async () => {
    speechSynthesisFake.getVoices.mockReturnValueOnce([]);
    const personagem = criarPersonagemFalso();
    const narrador = new Narrador();
    speechSynthesisFake.getVoices.mockReturnValue([VOZ_INGLESA]);

    const promessa = narrador.falar(personagem, 'Hi', { lento: false });
    const enunciado = ultimoEnunciado();
    enunciado.onstart?.();
    enunciado.onend?.();
    await promessa;

    expect(speechSynthesisFake.speak).toHaveBeenCalled();
  });
});

/** Elemento de áudio falso: o teste decide quando o play resolve, quanto tempo passou e quando acaba. */
class AudioFalso {
  currentTime = 0;
  src: string;
  /** Como no navegador: pausar com um play() pendente rejeita esse play(). */
  readonly pause = vi.fn(() => this.rejeitarPlay(new DOMException('interrompido', 'AbortError')));
  readonly removeAttribute = vi.fn((nome: string) => { if (nome === 'src') this.src = ''; });
  readonly load = vi.fn();
  private readonly ouvintes = new Map<string, (() => void)[]>();
  private resolverPlay!: () => void;
  private rejeitarPlay!: (erro: unknown) => void;
  private readonly promessaDoPlay = new Promise<void>((resolver, rejeitar) => { this.resolverPlay = resolver; this.rejeitarPlay = rejeitar; });
  readonly play = vi.fn(() => this.promessaDoPlay);

  constructor(src: string) {
    this.src = src;
  }

  addEventListener(nome: string, ouvinte: () => void): void {
    this.ouvintes.set(nome, [...(this.ouvintes.get(nome) ?? []), ouvinte]);
  }

  removeEventListener(nome: string, ouvinte: () => void): void {
    this.ouvintes.set(nome, (this.ouvintes.get(nome) ?? []).filter(o => o !== ouvinte));
  }

  disparar(nome: string): void {
    (this.ouvintes.get(nome) ?? []).forEach(ouvinte => ouvinte());
  }

  comecar(): Promise<unknown> {
    this.resolverPlay();
    return vi.advanceTimersByTimeAsync(0);
  }

  bloquear(): Promise<unknown> {
    this.rejeitarPlay(new Error('NotAllowedError'));
    return vi.advanceTimersByTimeAsync(0);
  }
}

/** "Hi there": h ˈ I (espaço) ð ˈ ɛ ɹ */
const AUDIO_HI_THERE: AudioPreparado = {
  hash: 'a'.repeat(64),
  duracao: 1,
  fonemas: [
    { simbolo: 'h', inicio: 0.1, fim: 0.2 },
    { simbolo: 'ˈ', inicio: 0.2, fim: 0.25 },
    { simbolo: 'I', inicio: 0.25, fim: 0.4 },
    { simbolo: ' ', inicio: 0.4, fim: 0.45 },
    { simbolo: 'ð', inicio: 0.45, fim: 0.5 },
    { simbolo: 'ˈ', inicio: 0.5, fim: 0.55 },
    { simbolo: 'ɛ', inicio: 0.55, fim: 0.7 },
    { simbolo: 'ɹ', inicio: 0.7, fim: 0.8 },
  ],
};

describe('Narrador com o áudio do servidor', () => {
  let quadros: FrameRequestCallback[];
  let audios: AudioFalso[];

  beforeEach(() => {
    quadros = [];
    audios = [];
    vi.stubGlobal('requestAnimationFrame', (quadro: FrameRequestCallback) => quadros.push(quadro));
    vi.stubGlobal('cancelAnimationFrame', vi.fn());
  });

  afterEach(() => {
    vi.unstubAllGlobals();
  });

  function rodarQuadro(): void {
    const pendentes = quadros;
    quadros = [];
    pendentes.forEach(quadro => quadro(0));
  }

  function criarNarrador(obter: PrecargaDeAudios['obter']) {
    const precarga = { obter: vi.fn(obter) } as unknown as PrecargaDeAudios;
    const narrador = new Narrador(precarga, src => {
      const audio = new AudioFalso(src);
      audios.push(audio);
      return audio as unknown as HTMLAudioElement;
    });
    return { narrador, precarga };
  }

  it('toca o áudio do servidor, aplica os visemas na ordem e marca as palavras', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador, precarga } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));
    const aoMudarDePalavra = vi.fn();

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia', aoMudarDePalavra });
    await vi.advanceTimersByTimeAsync(0);
    expect(precarga.obter).toHaveBeenCalledWith('Hi there', 'lia', false);
    expect(audios).toHaveLength(1);
    expect(audios[0].src).toBe(`/api/audios/${AUDIO_HI_THERE.hash}`);
    expect(personagem.comecarAFalar).not.toHaveBeenCalled();

    await audios[0].comecar();
    expect(personagem.comecarAFalar).toHaveBeenCalled();

    for (const tempo of [0.05, 0.15, 0.3, 0.42, 0.47, 0.6, 0.75, 0.85]) {
      audios[0].currentTime = tempo;
      rodarQuadro();
    }
    const bocas = vi.mocked(personagem.mostrarBoca).mock.calls.map(chamada => chamada[0]);
    expect(bocas).toEqual(['visema-L', 'visema-A', 'visema-L', 'visema-E', 'visema-L', 'visema-X']);
    expect(aoMudarDePalavra.mock.calls.map(chamada => chamada[0])).toEqual([0, 3]);
    expect(speechSynthesisFake.speak).not.toHaveBeenCalled();

    audios[0].disparar('ended');
    await promessa;
    expect(personagem.pararDeFalar).toHaveBeenCalled();
    expect(aoMudarDePalavra).toHaveBeenLastCalledWith(-1);
    // O laço parou: o quadro cancelado, se ainda rodar, não mexe na boca nem pede outro.
    expect(cancelAnimationFrame).toHaveBeenCalled();
    const bocasAntes = vi.mocked(personagem.mostrarBoca).mock.calls.length;
    rodarQuadro();
    expect(quadros).toHaveLength(0);
    expect(vi.mocked(personagem.mostrarBoca).mock.calls.length).toBe(bocasAntes);
  });

  it('não resolve antes do ended', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));
    let resolvida = false;

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' }).then(() => { resolvida = true; });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();
    await vi.advanceTimersByTimeAsync(2000);
    expect(resolvida).toBe(false);

    audios[0].disparar('ended');
    await promessa;
    expect(resolvida).toBe(true);
  });

  it('pede a versão lenta quando a opção lento está ligada', async () => {
    const { narrador, precarga } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));
    void narrador.falar(criarPersonagemFalso(), 'Hi there', { lento: true, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    expect(precarga.obter).toHaveBeenCalledWith('Hi there', 'lia', true);
  });

  it('o vigia encerra se o ended nunca chegar', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();
    await vi.advanceTimersByTimeAsync(AUDIO_HI_THERE.duracao * 1000 + 3000);
    await promessa;
    expect(personagem.pararDeFalar).toHaveBeenCalled();
    expect(audios[0].pause).toHaveBeenCalled();
  });

  it('erro ao preparar o áudio cai na voz do navegador', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.reject(new VozIndisponivelErro('preparando')));

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    expect(audios).toHaveLength(0);
    const enunciado = ultimoEnunciado();
    expect(enunciado.text).toBe('Hi there');
    enunciado.onstart?.();
    enunciado.onend?.();
    await promessa;
    expect(personagem.pararDeFalar).toHaveBeenCalled();
  });

  it('preparo que passa de 8 s cai na voz do navegador', async () => {
    const { narrador } = criarNarrador(() => new Promise<AudioPreparado>(() => {}));

    void narrador.falar(criarPersonagemFalso(), 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(7900);
    expect(speechSynthesisFake.speak).not.toHaveBeenCalled();
    await vi.advanceTimersByTimeAsync(200);
    expect(speechSynthesisFake.speak).toHaveBeenCalled();
  });

  it('play() rejeitado (autoplay bloqueado) cai na voz do navegador', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].bloquear();
    const enunciado = ultimoEnunciado();
    enunciado.onstart?.();
    enunciado.onend?.();
    await promessa;
    expect(personagem.comecarAFalar).toHaveBeenCalledTimes(1);
  });

  it('erro do elemento de áudio depois de começar encerra a fala', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();
    audios[0].disparar('error');
    await promessa;
    expect(personagem.pararDeFalar).toHaveBeenCalled();
    expect(speechSynthesisFake.speak).not.toHaveBeenCalled();
  });

  it('interromper resolve a fala anterior, pausa o áudio e a nova continua', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const primeira = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();

    const segunda = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await expect(primeira).resolves.toBeUndefined();
    expect(audios[0].pause).toHaveBeenCalled();

    await vi.advanceTimersByTimeAsync(0);
    expect(audios).toHaveLength(2);
    await audios[1].comecar();
    audios[0].disparar('ended'); // evento atrasado do áudio antigo não encerra o novo
    let segundaResolvida = false;
    void segunda.then(() => { segundaResolvida = true; });
    await vi.advanceTimersByTimeAsync(0);
    expect(segundaResolvida).toBe(false);

    audios[1].disparar('ended');
    await expect(segunda).resolves.toBeUndefined();
  });

  it('ended solta o elemento de áudio (tira o src)', async () => {
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const promessa = narrador.falar(criarPersonagemFalso(), 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();
    audios[0].disparar('ended');
    await promessa;
    expect(audios[0].removeAttribute).toHaveBeenCalledWith('src');
    expect(audios[0].load).toHaveBeenCalled();
  });

  it('play() que não resolve em 8 s cai na voz do navegador e o áudio atrasado não toca junto', async () => {
    const personagem = criarPersonagemFalso();
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));

    const promessa = narrador.falar(personagem, 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    expect(audios).toHaveLength(1);
    await vi.advanceTimersByTimeAsync(8100);

    expect(audios[0].pause).toHaveBeenCalled();
    expect(audios[0].src).toBe('');
    const enunciado = ultimoEnunciado();
    enunciado.onstart?.();
    enunciado.onend?.();
    await promessa;
    // Só a voz do navegador começou: a boca não foi movida pelo áudio do servidor.
    expect(personagem.comecarAFalar).toHaveBeenCalledTimes(1);
    expect(personagem.mostrarBoca).not.toHaveBeenCalled();
    expect(quadros).toHaveLength(0);
  });

  it('resposta malformada do servidor cai na voz do navegador em vez de travar', async () => {
    const { narrador } = criarNarrador(() => Promise.resolve({ hash: 'x', duracao: 1 } as unknown as AudioPreparado));

    const promessa = narrador.falar(criarPersonagemFalso(), 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    expect(speechSynthesisFake.speak).toHaveBeenCalled();
    const enunciado = ultimoEnunciado();
    enunciado.onstart?.();
    enunciado.onend?.();
    await expect(promessa).resolves.toBeUndefined();
  });

  it('travessão no texto (sem som) não desloca o destaque das palavras seguintes', async () => {
    // "Hi — there": o fonemizador fala só "Hi" e "there".
    const { narrador } = criarNarrador(() => Promise.resolve(AUDIO_HI_THERE));
    const aoMudarDePalavra = vi.fn();

    void narrador.falar(criarPersonagemFalso(), 'Hi — there', { lento: false, codigoDoFalante: 'lia', aoMudarDePalavra });
    await vi.advanceTimersByTimeAsync(0);
    await audios[0].comecar();
    for (const tempo of [0.15, 0.6]) {
      audios[0].currentTime = tempo;
      rodarQuadro();
    }
    expect(aoMudarDePalavra.mock.calls.map(chamada => chamada[0])).toEqual([0, 5]);
  });

  it('interromper enquanto o áudio ainda está sendo preparado resolve sem tocar', async () => {
    let entregar!: (audio: AudioPreparado) => void;
    const { narrador } = criarNarrador(() => new Promise<AudioPreparado>(resolver => { entregar = resolver; }));

    const primeira = narrador.falar(criarPersonagemFalso(), 'Hi there', { lento: false, codigoDoFalante: 'lia' });
    await vi.advanceTimersByTimeAsync(0);
    narrador.interromper();
    await expect(primeira).resolves.toBeUndefined();

    entregar(AUDIO_HI_THERE);
    await vi.advanceTimersByTimeAsync(10000);
    expect(audios).toHaveLength(0);
    expect(speechSynthesisFake.speak).not.toHaveBeenCalled();
  });
});
