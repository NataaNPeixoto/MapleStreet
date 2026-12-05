import { describe, expect, it } from 'vitest';
import { alvoParaCentralizar, deveConsumirRoda, escalaDaCena, limitarRolagem, maximoDaRolagem, passoDaSeta, setasVisiveis } from './rolagem';

describe('rolagem da rua', () => {
  it('a escala nunca deixa o mundo mais estreito que a janela (sem fundo vazio)', () => {
    for (const [largura, altura] of [[360, 474], [390, 540], [540, 390], [768, 655], [1366, 538], [2560, 600]]) {
      const e = escalaDaCena(largura, altura, 0.54, 3124);
      expect(3124 * e).toBeGreaterThanOrEqual(largura);
      expect(e).toBeGreaterThanOrEqual((0.54 * altura) / 560);
    }
    expect(escalaDaCena(0, 400, 0.5, 3000)).toBe(0);
  });

  it('a rolagem fica presa entre 0 e o máximo', () => {
    expect(maximoDaRolagem(2000, 390)).toBe(1610);
    expect(maximoDaRolagem(300, 390)).toBe(0);
    expect(limitarRolagem(-50, 1610)).toBe(0);
    expect(limitarRolagem(9999, 1610)).toBe(1610);
    expect(limitarRolagem(800, 1610)).toBe(800);
    expect(limitarRolagem(10, 0)).toBe(0);
  });

  it('a seta some na ponta para onde não dá mais para andar', () => {
    expect(setasVisiveis(0, 1610)).toEqual({ esquerda: false, direita: true });
    expect(setasVisiveis(800, 1610)).toEqual({ esquerda: true, direita: true });
    expect(setasVisiveis(1610, 1610)).toEqual({ esquerda: true, direita: false });
    expect(setasVisiveis(1605, 1610)).toEqual({ esquerda: true, direita: false });
    expect(setasVisiveis(0, 0)).toEqual({ esquerda: false, direita: false });
    expect(passoDaSeta(390)).toBe(234);
  });

  it('a roda só é usada pela rua enquanto ela pode andar naquele sentido', () => {
    expect(deveConsumirRoda(0, 1610, 100)).toBe(true);
    expect(deveConsumirRoda(0, 1610, -100)).toBe(false);
    expect(deveConsumirRoda(1610, 1610, 100)).toBe(false);
    expect(deveConsumirRoda(1610, 1610, -100)).toBe(true);
    expect(deveConsumirRoda(500, 0, 100)).toBe(false);
  });

  it('centralizar um lugar respeita as pontas', () => {
    expect(alvoParaCentralizar(1000, 0.5, 400, 1200)).toBe(300);
    expect(alvoParaCentralizar(100, 0.5, 400, 1200)).toBe(0);
    expect(alvoParaCentralizar(3000, 0.5, 400, 1200)).toBe(1200);
  });
});
