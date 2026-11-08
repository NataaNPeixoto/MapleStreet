import { describe, expect, it } from 'vitest';
import { montarTelaDoHistorico } from './historico';

describe('montarTelaDoHistorico', () => {
  it('lista as histórias por tema com data, acertos e link para rejogar', () => {
    const html = montarTelaDoHistorico({
      temas: [{ codigo: 'cafe', nome: 'Café', historias: [
        { historiaId: 1, titulo: 'O primeiro café', concluidaEm: '2026-11-07T15:00:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 25 },
      ] }],
    });

    expect(html).toContain('Café');
    expect(html).toContain('O primeiro café');
    expect(html).toContain('3/4 acertos');
    expect(html).toContain('+25 XP');
    expect(html).toContain('07/11/2026');
    expect(html).toContain('href="/historia.html?id=1"');
    expect(html).toContain('aria-current="page"');
  });

  it('mostra o dia no horário de Brasília (jogada às 22h30 de 07/11 chega como 01:30Z de 08/11)', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'cafe', nome: 'Café', historias: [
      { historiaId: 1, titulo: 'T', concluidaEm: '2026-11-08T01:30:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 25 },
    ] }] });

    expect(html).toContain('07/11/2026');
  });

  it('sem histórias, convida a jogar a primeira', () => {
    const html = montarTelaDoHistorico({ temas: [] });

    expect(html).toContain('Você ainda não jogou nenhuma história');
    expect(html).toContain('href="/"');
  });

  it('escapa o título', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'c', nome: 'C', historias: [
      { historiaId: 2, titulo: '<i>x</i>', concluidaEm: '2026-11-07T15:00:00Z', acertos: 0, totalDeInteracoes: 4, xpGanho: 10 },
    ] }] });

    expect(html).not.toContain('<i>x</i>');
  });
});
