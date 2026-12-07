// @vitest-environment happy-dom
import { afterEach, describe, expect, it, vi } from 'vitest';
import { CHAVE_DA_HORA, formatarRelogio, horaDoRelogio, lerModoDaHora, RelogioDaRua, resolverHora } from './hora';

const as = (h: number, m = 0) => new Date(2026, 11, 5, h, m);

describe('horaDoRelogio', () => {
  it.each([
    [4, 59, 'noite'], [5, 0, 'manha'], [11, 29, 'manha'], [11, 30, 'tarde'], [16, 59, 'tarde'],
    [17, 0, 'entardecer'], [18, 59, 'entardecer'], [19, 0, 'noite'], [23, 30, 'noite'], [0, 0, 'noite'],
  ])('%sh%s → %s', (h, m, esperado) => {
    expect(horaDoRelogio(as(h, m))).toBe(esperado);
  });
});

describe('lerModoDaHora', () => {
  it('?hora= vence a escolha guardada, que vence o automático', () => {
    expect(lerModoDaHora('?hora=noite', 'manha')).toBe('noite');
    expect(lerModoDaHora('', 'tarde')).toBe('tarde');
    expect(lerModoDaHora('', null)).toBe('auto');
    expect(lerModoDaHora('?hora=auto', 'tarde')).toBe('auto');
  });

  it('ignora valores inválidos (inclusive nomes de propriedades do objeto)', () => {
    expect(lerModoDaHora('?hora=meia-noite', 'entardecer')).toBe('entardecer');
    expect(lerModoDaHora('?hora=toString', 'constructor')).toBe('auto');
  });

  it('resolve o automático pelo relógio e formata o relógio da saudação', () => {
    expect(resolverHora('auto', as(20))).toBe('noite');
    expect(resolverHora('manha', as(20))).toBe('manha');
    expect(formatarRelogio(as(7, 5))).toBe('7h05');
  });
});

describe('RelogioDaRua', () => {
  afterEach(() => { vi.useRealTimers(); localStorage.clear(); history.replaceState(null, '', '/'); });

  it('aplica a hora em html[data-hora] e avisa os ouvintes', () => {
    const elemento = document.createElement('html');
    const relogio = new RelogioDaRua(elemento, 'auto', () => as(8));
    const ouvinte = vi.fn();
    relogio.aoMudar(ouvinte);
    expect(elemento.dataset.hora).toBe('manha');
    expect(ouvinte).toHaveBeenCalledWith('manha', 'auto');
  });

  it('a escolha do seletor é guardada e tira o ?hora= da URL', () => {
    history.replaceState(null, '', '/?hora=tarde&modo=entrar');
    const elemento = document.createElement('html');
    const relogio = new RelogioDaRua(elemento, lerModoDaHora(location.search, null), () => as(8));
    expect(relogio.hora).toBe('tarde');
    relogio.escolher('noite');
    expect(elemento.dataset.hora).toBe('noite');
    expect(localStorage.getItem(CHAVE_DA_HORA)).toBe('noite');
    expect(location.search).toBe('?modo=entrar');
  });

  it('no automático, troca de hora sozinho quando o relógio passa do limite', () => {
    vi.useFakeTimers();
    let agora = as(16, 59);
    const elemento = document.createElement('html');
    const relogio = new RelogioDaRua(elemento, 'auto', () => agora).iniciar();
    expect(elemento.dataset.hora).toBe('tarde');
    agora = as(17, 0);
    vi.advanceTimersByTime(60_000);
    expect(elemento.dataset.hora).toBe('entardecer');
    relogio.parar();
  });
});
