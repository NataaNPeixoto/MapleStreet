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
});
