// @vitest-environment happy-dom
import { afterEach, describe, expect, it, vi } from 'vitest';
import { inicialDoNome, ligarControles, montarControles } from './controles';
import { RelogioDaRua } from './hora';

function montar(nome?: string) {
  document.body.innerHTML = montarControles({ pagina: 'rua', nome });
  const relogio = new RelogioDaRua(document.documentElement, 'manha');
  const aoSair = vi.fn(async () => {});
  ligarControles(document.body, { relogio, aoSair });
  return { relogio, aoSair, botaoHora: document.querySelector<HTMLButtonElement>('.botao-hora')!, menuHora: document.querySelector<HTMLElement>('.menu-hora')! };
}

describe('controles do topo', () => {
  afterEach(() => { localStorage.clear(); document.documentElement.removeAttribute('data-hora'); });

  it('o seletor mostra a hora atual e marca a opção escolhida', () => {
    const { botaoHora } = montar();
    expect(botaoHora.getAttribute('aria-label')).toBe('Hora do dia na rua: Manhã. Trocar');
    expect(document.querySelector('.menu-hora [data-hora="manha"]')!.getAttribute('aria-checked')).toBe('true');
    expect(document.querySelectorAll('.menu-hora [role="radio"]')).toHaveLength(5);
  });

  it('abre o menu da hora, escolhe com clique e fecha devolvendo o foco', () => {
    const { botaoHora, menuHora } = montar();
    botaoHora.click();
    expect(menuHora.hidden).toBe(false);
    expect(document.activeElement).toBe(document.querySelector('.menu-hora [data-hora="manha"]'));
    document.querySelector<HTMLButtonElement>('.menu-hora [data-hora="noite"]')!.click();
    expect(document.documentElement.dataset.hora).toBe('noite');
    expect(menuHora.hidden).toBe(true);
    expect(document.activeElement).toBe(botaoHora);
    expect(botaoHora.textContent).toContain('Noite');
  });

  it('setas andam entre as opções da hora', () => {
    const { botaoHora } = montar();
    botaoHora.click();
    document.activeElement!.dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowDown', bubbles: true }));
    expect(document.activeElement).toBe(document.querySelector('.menu-hora [data-hora="tarde"]'));
  });

  it('sem nome, não há conta; com nome, mostra a inicial e escapa o nome', () => {
    montar();
    expect(document.querySelector('.botao-conta')).toBeNull();
    montar('<i>natan</i>');
    expect(document.querySelector('.botao-conta')!.getAttribute('aria-label')).toBe('Conta de <i>natan</i>');
    expect(document.querySelector('.menu-conta i')).toBeNull();
    expect(inicialDoNome(' natan')).toBe('N');
    expect(inicialDoNome('')).toBe('?');
  });

  it('o menu da conta fecha com Esc (devolvendo o foco) e com clique fora', () => {
    montar('natan');
    const botao = document.querySelector<HTMLButtonElement>('.botao-conta')!;
    const menu = document.querySelector<HTMLElement>('.menu-conta')!;
    botao.click();
    expect(menu.hidden).toBe(false);
    expect(botao.getAttribute('aria-expanded')).toBe('true');
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(menu.hidden).toBe(true);
    expect(document.activeElement).toBe(botao);
    botao.click();
    document.body.dispatchEvent(new MouseEvent('click', { bubbles: true }));
    expect(menu.hidden).toBe(true);
  });

  it('"Sair" chama a saída uma vez e mostra que está saindo', () => {
    const { aoSair } = montar('natan');
    document.querySelector<HTMLButtonElement>('.botao-conta')!.click();
    const sair = document.querySelector<HTMLButtonElement>('[data-acao="sair"]')!;
    sair.click();
    sair.click();
    expect(aoSair).toHaveBeenCalledTimes(1);
    expect(sair.disabled).toBe(true);
    expect(sair.textContent).toContain('Saindo…');
  });
});
