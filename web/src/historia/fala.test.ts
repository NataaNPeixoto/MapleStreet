// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { Personagem } from '../personagens/personagem';
import { Narrador } from './fala';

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
