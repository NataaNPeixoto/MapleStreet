// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import { inicialDoNome, ligarMenuDaConta, montarNavegacao } from './navegacao';

function montar(nome?: string) {
  document.body.innerHTML = montarNavegacao('inicio', nome);
  const aoSair = vi.fn(async () => {});
  ligarMenuDaConta(document.body, aoSair);
  return {
    aoSair,
    botao: document.querySelector<HTMLButtonElement>('.conta-botao')!,
    menu: document.querySelector<HTMLElement>('.conta-menu')!,
  };
}

describe('navegação com a conta', () => {
  it('sem nome, fica só com as duas abas', () => {
    document.body.innerHTML = montarNavegacao('historico');

    expect(document.querySelector('.conta')).toBeNull();
    expect(document.querySelector('.aba.ativa')!.getAttribute('href')).toBe('/historico.html');
  });

  it('mostra a inicial e o nome escapados', () => {
    montar('<i>natan</i>');

    expect(document.querySelector('.conta-nome')!.textContent).toBe('<i>natan</i>');
    expect(document.querySelector('.conta i')).toBeNull();
    expect(inicialDoNome(' natan')).toBe('N');
    expect(inicialDoNome('')).toBe('?');
  });

  it('abre o menu no botão e fecha com Esc, devolvendo o foco', () => {
    const { botao, menu } = montar('natan');
    expect(menu.hidden).toBe(true);

    botao.click();
    expect(menu.hidden).toBe(false);
    expect(botao.getAttribute('aria-expanded')).toBe('true');
    expect(document.activeElement).toBe(document.querySelector('[data-acao="sair"]'));

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(menu.hidden).toBe(true);
    expect(botao.getAttribute('aria-expanded')).toBe('false');
    expect(document.activeElement).toBe(botao);
  });

  it('fecha com clique fora', () => {
    const { botao, menu } = montar('natan');
    botao.click();

    document.body.dispatchEvent(new MouseEvent('click', { bubbles: true }));

    expect(menu.hidden).toBe(true);
  });

  it('"Sair" chama a saída uma vez e mostra que está saindo', () => {
    const { botao, aoSair } = montar('natan');
    botao.click();
    const sair = document.querySelector<HTMLButtonElement>('[data-acao="sair"]')!;

    sair.click();
    sair.click();

    expect(aoSair).toHaveBeenCalledTimes(1);
    expect(sair.disabled).toBe(true);
    expect(sair.textContent).toContain('Saindo…');
  });
});
