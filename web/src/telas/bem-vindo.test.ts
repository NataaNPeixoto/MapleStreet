// @vitest-environment happy-dom
import { beforeEach, describe, expect, it } from 'vitest';
import { CADASTRO, ENTRAR, montarApresentacao, VIZINHOS } from './bem-vindo';

describe('montarApresentacao', () => {
  beforeEach(() => { document.body.innerHTML = montarApresentacao(); });

  it('chama para criar conta e para entrar', () => {
    const enderecos = [...document.querySelectorAll('a')].map(link => link.getAttribute('href'));
    expect(enderecos).toContain(CADASTRO);
    expect(enderecos).toContain(ENTRAR);
    expect(CADASTRO).toBe('/entrar.html?modo=cadastro');
    expect(ENTRAR).toBe('/entrar.html?modo=entrar');
  });

  it('a marca é a placa Maple Street e o topo tem o seletor de hora', () => {
    expect(document.querySelector('.marca')!.getAttribute('aria-label')).toBe('Maple Street');
    expect(document.querySelector('.marca')!.textContent).toContain('MAPLE');
    expect(document.querySelector('.botao-hora')).not.toBeNull();
    expect(document.querySelector('.botao-conta')).toBeNull();
  });

  it('monta a rua decorativa com as seis lojas, a obra e os vizinhos do kit', () => {
    expect(document.querySelectorAll('.predio-tema')).toHaveLength(6);
    expect(document.querySelector('.predio-obra')).not.toBeNull();
    expect(document.querySelector('button.predio')).toBeNull();
    expect(document.querySelector('.cena .rolagem')!.getAttribute('aria-label')).toContain('Maple Street');
    const moradores = [...document.querySelectorAll<SVGElement>('svg[data-personagem]')].map(svg => svg.dataset.personagem);
    expect(moradores).toEqual(expect.arrayContaining(['marcus', 'garcom', 'oliver']));
  });

  it('explica a rua em três passos, em ordem, e apresenta os vizinhos', () => {
    const titulos = [...document.querySelectorAll('.passo-card h3')].map(titulo => titulo.textContent);
    expect(titulos).toEqual(['Escolha uma porta', 'Ouça e responda', 'O que escapa, volta']);
    expect(document.querySelector('.passos')!.tagName).toBe('OL');
    expect([...document.querySelectorAll<SVGElement>('.vizinhos [data-avatar]')].map(s => s.dataset.avatar)).toEqual(VIZINHOS.map(v => v.codigo));
  });

  it('tem um único h1 e as falas em inglês marcadas com lang', () => {
    expect(document.querySelectorAll('h1')).toHaveLength(1);
    expect(document.querySelector('.mini-balao')!.getAttribute('lang')).toBe('en');
  });

  it('mostra os dois protagonistas lado a lado, com figura, nome e frase, e diz que a escolha é ao criar a conta', () => {
    const secao = document.querySelector<HTMLElement>('.protagonistas')!;
    expect(secao.getAttribute('aria-labelledby')).toBe('titulo-protagonistas');
    expect(document.querySelector('#titulo-protagonistas')!.textContent).toContain('Quem vai se mudar');
    const cartoes = [...secao.querySelectorAll<HTMLElement>('.protagonista')];
    expect(cartoes.map(c => c.querySelector('svg[data-personagem]')!.getAttribute('data-personagem'))).toEqual(['lia', 'noah']);
    expect(cartoes.map(c => c.querySelector('h3')!.textContent)).toEqual(['Lia', 'Noah']);
    expect(cartoes[1].textContent).toContain('chaves da casa nova');
    expect(secao.querySelector('a')!.getAttribute('href')).toBe(CADASTRO);
  });

  it('os protagonistas não entram na lista dos vizinhos', () => {
    expect(VIZINHOS.map(v => v.codigo)).not.toContain('lia');
    expect(VIZINHOS.map(v => v.codigo)).not.toContain('noah');
    expect(VIZINHOS).toHaveLength(6);
  });

  it('fala dos vizinhos na terceira pessoa (sem misturar "você" com um personagem)', () => {
    for (const v of VIZINHOS) expect(v.frase).not.toMatch(/você/i);
  });
});
