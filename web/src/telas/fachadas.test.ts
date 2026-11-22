import { describe, expect, it } from 'vitest';
import { aparenciaDoTema, FACHADAS, montarFachada, montarObra, temFachadaPropria } from './fachadas';

describe('registro de fachadas', () => {
  it('os quatro temas do A2 têm fachada, cor e céu próprios', () => {
    for (const codigo of ['cafe', 'restaurante', 'saude', 'trabalho']) {
      expect(temFachadaPropria(codigo)).toBe(true);
      expect(aparenciaDoTema(codigo)).toBe(FACHADAS[codigo]);
      expect(aparenciaDoTema(codigo).cor).toMatch(/^#[0-9A-F]{6}$/i);
    }
    expect(new Set(Object.values(FACHADAS).map(aparencia => aparencia.cor)).size).toBe(4);
  });

  it('cada fachada mostra a placa da loja', () => {
    expect(montarFachada('cafe')).toContain('MAPLE CAFÉ');
    expect(montarFachada('restaurante')).toContain('Bistro');
    expect(montarFachada('saude')).toContain('PHARMACY');
    expect(montarFachada('trabalho')).toContain('STUDIO 5');
  });

  it('um tema desconhecido (ex.: um tema futuro do B1) cai na loja genérica, sem texto na placa', () => {
    expect(temFachadaPropria('aeroporto')).toBe(false);
    const generica = aparenciaDoTema('aeroporto');
    expect(generica).toBe(aparenciaDoTema('outro-tema'));
    expect(Object.values(FACHADAS)).not.toContain(generica);
    const svg = montarFachada('aeroporto');
    expect(svg).toContain('<svg');
    expect(svg).not.toContain('<text');
  });

  it('não confunde propriedades do objeto com temas', () => {
    expect(temFachadaPropria('toString')).toBe(false);
    expect(typeof aparenciaDoTema('constructor').desenho).toBe('function');
  });

  it('as fachadas são decorativas e os padrões de listras têm id único por desenho', () => {
    const primeira = montarFachada('cafe');
    const segunda = montarFachada('cafe');
    expect(primeira).toContain('aria-hidden="true"');
    const id = (svg: string) => /pattern id="([^"]+)"/.exec(svg)![1];
    expect(id(primeira)).not.toBe(id(segunda));
    expect(primeira).toContain(`url(#${id(primeira)})`);
  });

  it('o prédio em obra leva a faixa EM BREVE', () => {
    expect(montarObra()).toContain('EM BREVE');
  });
});
