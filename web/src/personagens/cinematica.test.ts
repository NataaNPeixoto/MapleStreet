import { describe, expect, it } from 'vitest';
import { calcularPoseDoBraco, COMPRIMENTO_DO_ANTEBRACO, COMPRIMENTO_DO_BRACO, posicaoDaMao, type Ombro } from './cinematica';

const ombroEsquerdo: Ombro = { x: 118, y: 262, lado: 1 };
const ombroDireito: Ombro = { x: 242, y: 262, lado: -1 };

describe('posicaoDaMao', () => {
  it('com o braço reto a mão fica abaixo do ombro', () => {
    const mao = posicaoDaMao(ombroEsquerdo, { ombro: 0, cotovelo: 0 });

    expect(mao.x).toBeCloseTo(118);
    expect(mao.y).toBeCloseTo(262 + COMPRIMENTO_DO_BRACO + COMPRIMENTO_DO_ANTEBRACO);
  });
});

describe('calcularPoseDoBraco', () => {
  it('leva a mão esquerda até o queixo com o cotovelo para dentro', () => {
    const alvo = { x: 168, y: 238 };

    const mao = posicaoDaMao(ombroEsquerdo, calcularPoseDoBraco(ombroEsquerdo, alvo, true));

    expect(mao.x).toBeCloseTo(alvo.x, 1);
    expect(mao.y).toBeCloseTo(alvo.y, 1);
  });

  it('leva a mão direita até o rosto com o cotovelo para fora', () => {
    const alvo = { x: 218, y: 206 };

    const mao = posicaoDaMao(ombroDireito, calcularPoseDoBraco(ombroDireito, alvo, false));

    expect(mao.x).toBeCloseTo(alvo.x, 1);
    expect(mao.y).toBeCloseTo(alvo.y, 1);
  });

  it('com alvo fora de alcance estica o braço na direção dele', () => {
    const mao = posicaoDaMao(ombroEsquerdo, calcularPoseDoBraco(ombroEsquerdo, { x: 618, y: 262 }, true));

    expect(mao.y).toBeCloseTo(262, 0);
    expect(mao.x).toBeGreaterThan(118 + 115);
  });

  it('mantém cada braço numa faixa de ângulos que não cruza por trás do corpo', () => {
    const esquerdo = calcularPoseDoBraco(ombroEsquerdo, { x: 82, y: 166 }, false);
    const direito = calcularPoseDoBraco(ombroDireito, { x: 278, y: 166 }, false);

    expect(esquerdo.ombro).toBeGreaterThan(-120);
    expect(esquerdo.ombro).toBeLessThanOrEqual(240);
    expect(direito.ombro).toBeGreaterThan(-240);
    expect(direito.ombro).toBeLessThanOrEqual(120);
  });
});
