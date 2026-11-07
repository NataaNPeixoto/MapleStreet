import { describe, expect, it } from 'vitest';
import type { Inicio } from '../api/tipos';
import { montarTelaInicial } from './inicio';

const lia = { codigo: 'lia', nome: 'Lia' };
const marcus = { codigo: 'marcus', nome: 'Marcus' };
const ben = { codigo: 'ben', nome: 'Ben' };
const oliver = { codigo: 'oliver', nome: 'Oliver' };

const exemplo: Inicio = {
  usuario: { nome: 'Natan' },
  nivel: { codigo: 'A2', nome: 'Básico', temasConcluidos: 0, totalDeTemas: 2 },
  xpTotal: 0,
  palavrasParaReforcar: 0,
  continuar: null,
  temas: [
    {
      codigo: 'cafe', nome: 'Café', descricao: 'Pedidos no balcão', minimoDeHistorias: 3, acertoMinimo: 0.8,
      historiasConcluidas: 0, acertoMedio: null, concluido: false, temHistoria: true, personagens: [lia, marcus],
    },
    {
      codigo: 'restaurante', nome: 'Restaurante', descricao: 'Jantar fora', minimoDeHistorias: 3, acertoMinimo: 0.8,
      historiasConcluidas: 0, acertoMedio: null, concluido: false, temHistoria: true, personagens: [lia, ben, oliver],
    },
  ],
};

describe('montarTelaInicial', () => {
  it('mostra o nome do usuário e o nível', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('Olá, Natan');
    expect(html).toContain('Nível A2 · Básico');
  });

  it('mostra um card por tema, na ordem recebida, com os personagens', () => {
    const html = montarTelaInicial(exemplo);

    const ordem = [...html.matchAll(/data-tema="([^"]+)"/g)].map(correspondencia => correspondencia[1]);
    expect(ordem).toEqual(['cafe', 'restaurante']);
    expect(html).toContain('Lia, Marcus');
  });

  it('escapa HTML vindo da API', () => {
    const html = montarTelaInicial({ ...exemplo, usuario: { nome: '<script>x</script>' } });

    expect(html).not.toContain('<script>');
    expect(html).toContain('&lt;script&gt;');
  });

  it('cada card leva à história do tema', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('href="/historia.html?tema=cafe"');
    expect(html).toContain('href="/historia.html?tema=restaurante"');
  });
});
