// @vitest-environment happy-dom
import { beforeEach, describe, expect, it } from 'vitest';
import { CADASTRO, ENTRAR, montarApresentacao } from './bem-vindo';

describe('montarApresentacao', () => {
  beforeEach(() => { document.body.innerHTML = montarApresentacao(); });

  it('chama para criar conta e para entrar', () => {
    const enderecos = [...document.querySelectorAll('a')].map(link => link.getAttribute('href'));
    expect(enderecos).toContain(CADASTRO);
    expect(enderecos).toContain(ENTRAR);
    expect(CADASTRO).toBe('/entrar.html?modo=cadastro');
    expect(ENTRAR).toBe('/entrar.html?modo=entrar');
  });

  it('monta a rua com as quatro fachadas, a placa e a Lia e o Marcus', () => {
    expect(document.querySelectorAll('.cena-rua .fachada')).toHaveLength(4);
    expect(document.querySelector('.cena .placa')!.textContent).toBe('MAPLE ST.');
    expect([...document.querySelectorAll<SVGElement>('svg[data-personagem]')].map(svg => svg.dataset.personagem)).toEqual(['lia', 'marcus']);
    expect(document.querySelector('.cena')!.getAttribute('aria-label')).toContain('Maple Street');
  });

  it('explica o app em três passos, em ordem', () => {
    const titulos = [...document.querySelectorAll('.passo h3')].map(titulo => titulo.textContent);
    expect(titulos).toEqual(['Escolha um lugar', 'Ouça e responda', 'O que você erra, volta']);
    expect(document.querySelector('.passos')!.tagName).toBe('OL');
  });

  it('tem um único h1 e as falas em inglês marcadas com lang', () => {
    expect(document.querySelectorAll('h1')).toHaveLength(1);
    expect(document.querySelector('.balao-lia [lang="en"]')!.textContent).toBe('Hi, Marcus! Coffee?');
  });
});
