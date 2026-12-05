// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('gsap', () => {
  const criarAnimacao = () => {
    const animacao: Record<string, unknown> = { kill: vi.fn() };
    animacao.to = vi.fn(() => animacao);
    animacao.call = vi.fn(() => animacao);
    return animacao;
  };
  return {
    gsap: {
      set: vi.fn(),
      to: vi.fn(criarAnimacao),
      fromTo: vi.fn(criarAnimacao),
      timeline: vi.fn(criarAnimacao),
      killTweensOf: vi.fn(),
    },
  };
});

import { gsap } from 'gsap';
import { lia } from './fichas/lia';
import { Personagem } from './personagem';

function criarSvg(): SVGSVGElement {
  const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
  document.body.append(svg);
  return svg;
}

function bocasVisiveis(svg: SVGSVGElement): (string | null)[] {
  return [...svg.querySelectorAll<SVGElement>('[data-boca]')]
    .filter(elemento => elemento.style.opacity === '1')
    .map(elemento => elemento.getAttribute('data-boca'));
}

/** As linhas do tempo de gesto de fala são criadas com `{ repeat: -1, yoyo: true }`, o que as distingue das demais. */
function linhasDeGesto(): ReturnType<typeof gsap.timeline>[] {
  return vi.mocked(gsap.timeline).mock.calls
    .map((args, indice) => ({ args, indice }))
    .filter(({ args }) => args[0]?.repeat === -1)
    .map(({ indice }) => vi.mocked(gsap.timeline).mock.results[indice].value);
}

describe('Personagem', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    document.body.innerHTML = '';
  });

  it('monta o esqueleto da ficha dentro do svg', () => {
    const svg = criarSvg();

    new Personagem(svg, lia);

    expect(svg.querySelector('[data-parte="cabeca"]')).not.toBeNull();
    expect(svg.querySelectorAll('[data-parte="palpebra"]')).toHaveLength(2);
    expect(svg.getAttribute('viewBox')).toBe('0 0 360 570');
  });

  it('começa neutro, com a boca de repouso', () => {
    const svg = criarSvg();

    const personagem = new Personagem(svg, lia);

    expect(personagem.expressao).toBe('neutra');
    expect(bocasVisiveis(svg)).toEqual(['repouso']);
  });

  it('mostra a boca da expressão escolhida', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.definirExpressao('feliz');

    expect(personagem.expressao).toBe('feliz');
    expect(bocasVisiveis(svg)).toEqual(['sorriso']);
  });

  it('enquanto fala, a troca de expressão não tira a boca de fala', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.comecarAFalar();
    personagem.mostrarBoca('visema-A');
    personagem.definirExpressao('triste');

    expect(bocasVisiveis(svg)).toEqual(['visema-A']);

    personagem.pararDeFalar();

    expect(bocasVisiveis(svg)).toEqual(['tristeza']);
  });

  it('para de piscar e limpa o svg ao ser destruído', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.destruir();
    const chamadasAntes = vi.mocked(gsap.timeline).mock.calls.length;
    vi.advanceTimersByTime(20000);

    expect(vi.mocked(gsap.timeline).mock.calls.length).toBe(chamadasAntes);
    expect(svg.innerHTML).toBe('');
  });

  it('interrompe o gesto de fala ao comemorar', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.comecarAFalar();
    const [linha] = linhasDeGesto();
    personagem.comemorar();

    expect(linha.kill).toHaveBeenCalled();
  });

  it('não acumula gestos ao começar a falar de novo', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.comecarAFalar();
    const [primeira] = linhasDeGesto();
    personagem.comecarAFalar();

    expect(primeira.kill).toHaveBeenCalled();
  });

  it('acena com uma linha do tempo própria, que um novo aceno interrompe', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);
    const antes = vi.mocked(gsap.timeline).mock.calls.length;

    personagem.acenar('direito');
    const primeiro = vi.mocked(gsap.timeline).mock.results[antes].value;
    personagem.acenar('direito');

    expect(vi.mocked(gsap.timeline).mock.calls.length).toBe(antes + 2);
    expect(primeiro.kill).toHaveBeenCalled();
    expect(primeiro.to).toHaveBeenCalledTimes(2);
  });

  it('não acena enquanto fala nem depois de destruído', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);
    personagem.comecarAFalar();
    const antes = vi.mocked(gsap.timeline).mock.calls.length;

    personagem.acenar();
    personagem.pararDeFalar();
    personagem.destruir();
    personagem.acenar();

    expect(vi.mocked(gsap.timeline).mock.calls.length).toBe(antes);
  });

  it('ignora chamadas depois de destruído', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.destruir();

    expect(() => personagem.definirExpressao('feliz')).not.toThrow();
    expect(() => personagem.comemorar()).not.toThrow();
    expect(() => personagem.comecarAFalar()).not.toThrow();
  });

  it('não sobrepõe pulos ao comemorar duas vezes', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    const indiceAntes = vi.mocked(gsap.timeline).mock.results.length;
    personagem.comemorar();
    const chamadaDoPulo = vi.mocked(gsap.timeline).mock.calls
      .map((args, indice) => ({ args, indice }))
      .find(({ args, indice }) => indice >= indiceAntes && args[0] === undefined);
    const linhaDoPrimeiroPulo = vi.mocked(gsap.timeline).mock.results[chamadaDoPulo!.indice].value;

    personagem.comemorar();

    expect(linhaDoPrimeiroPulo.kill).toHaveBeenCalled();
  });

  it('não refaz o efeito quando a expressão se repete', () => {
    const svg = criarSvg();
    const personagem = new Personagem(svg, lia);

    personagem.definirExpressao('confusa');
    personagem.definirExpressao('confusa');

    const elementoDuvida = svg.querySelector('[data-parte="efeito-duvida"]');
    const chamadas = vi.mocked(gsap.fromTo).mock.calls.filter(([elemento]) => elemento === elementoDuvida);

    expect(chamadas).toHaveLength(1);
  });
});
