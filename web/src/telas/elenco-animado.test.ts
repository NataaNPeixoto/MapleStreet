// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';

const { pausar, acenar } = vi.hoisted(() => ({ pausar: vi.fn(), acenar: vi.fn() }));
vi.mock('gsap', () => ({ gsap: { globalTimeline: { getChildren: () => [], pause: pausar } } }));
vi.mock('../personagens/personagem', () => ({
  Personagem: vi.fn(function (this: Record<string, unknown>) {
    this.definirOlharPadrao = vi.fn();
    this.acenar = acenar;
  }),
}));

import { montarElencoAnimado } from './elenco-animado';

describe('montarElencoAnimado', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    vi.clearAllMocks();
    document.body.innerHTML = '<svg data-personagem="lia"></svg><svg data-personagem="ninguem"></svg><svg data-personagem="marcus"></svg>';
  });

  it('monta só os personagens conhecidos e acena depois da espera', () => {
    const elenco = montarElencoAnimado(document.body, { olhar: { lia: [3, 0] }, movimentoReduzido: false });

    expect(elenco).toHaveLength(2);
    expect(elenco[0].personagem.definirOlharPadrao).toHaveBeenCalledWith([3, 0]);
    elenco[0].acenarDepoisDe(500, 'direito');
    vi.advanceTimersByTime(499);
    expect(acenar).not.toHaveBeenCalled();
    vi.advanceTimersByTime(1);
    expect(acenar).toHaveBeenCalledWith('direito');
    expect(pausar).not.toHaveBeenCalled();
  });

  it('com movimento reduzido, congela as animações e não acena', () => {
    const elenco = montarElencoAnimado(document.body, { movimentoReduzido: true });

    elenco[0].acenarDepoisDe(0);
    vi.runAllTimers();

    expect(pausar).toHaveBeenCalled();
    expect(acenar).not.toHaveBeenCalled();
  });
});
