import { describe, expect, it } from 'vitest';
import { montarTelaDoHistorico, rotuloDoDia } from './historico';

/** 08/11/2026, 12h em Brasília. */
const agora = new Date('2026-11-08T15:00:00Z');

describe('montarTelaDoHistorico', () => {
  it('lista cada história com a fachada do tema, acertos, nota, XP e link para rejogar', () => {
    const html = montarTelaDoHistorico({
      temas: [{ codigo: 'cafe', nome: 'Café', historias: [
        { historiaId: 1, titulo: 'O primeiro café', concluidaEm: '2026-11-07T15:00:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 25 },
      ] }],
    }, agora);

    expect(html).toContain('O primeiro café');
    expect(html).toContain('Café · 3/4 acertos');
    expect(html).toContain('MAPLE CAFÉ');
    expect(html).toContain('75%');
    expect(html).toContain('+25 XP');
    expect(html).toContain('Jogar de novo');
    expect(html).toContain('href="/historia.html?id=1"');
    expect(html).toContain('aria-current="page"');
  });

  it('junta os temas, ordena da mais recente para a mais antiga e agrupa por dia', () => {
    const html = montarTelaDoHistorico({ temas: [
      { codigo: 'cafe', nome: 'Café', historias: [
        { historiaId: 1, titulo: 'Antiga', concluidaEm: '2026-11-04T15:00:00Z', acertos: 2, totalDeInteracoes: 4, xpGanho: 10 },
        { historiaId: 2, titulo: 'De hoje', concluidaEm: '2026-11-08T13:00:00Z', acertos: 4, totalDeInteracoes: 4, xpGanho: 30 },
      ] },
      { codigo: 'trabalho', nome: 'Trabalho', historias: [
        { historiaId: 3, titulo: 'De ontem', concluidaEm: '2026-11-07T20:00:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 20 },
      ] },
    ] }, agora);

    const ordem = ['>Hoje<', 'De hoje', '>Ontem<', 'De ontem', '>qua, 4 nov<', 'Antiga'].map(texto => html.indexOf(texto));
    expect(ordem.every(posicao => posicao >= 0)).toBe(true);
    expect([...ordem].sort((a, b) => a - b)).toEqual(ordem);
  });

  it('resume histórias, acerto médio (pelas interações) e XP', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'cafe', nome: 'Café', historias: [
      { historiaId: 1, titulo: 'A', concluidaEm: '2026-11-07T15:00:00Z', acertos: 3, totalDeInteracoes: 4, xpGanho: 25 },
      { historiaId: 2, titulo: 'B', concluidaEm: '2026-11-07T16:00:00Z', acertos: 4, totalDeInteracoes: 4, xpGanho: 30 },
    ] }] }, agora);

    expect(html).toContain('<dt>histórias</dt><dd>2</dd>');
    expect(html).toContain('<dt>acerto médio</dt><dd>88%</dd>');
    expect(html).toContain('<dt>XP</dt><dd>55</dd>');
  });

  it('mostra o dia no horário de Brasília (jogada às 22h30 de 07/11 chega como 01:30Z de 08/11)', () => {
    expect(rotuloDoDia(new Date('2026-11-08T01:30:00Z'), agora)).toBe('Ontem');
    expect(rotuloDoDia(new Date('2026-11-08T01:30:00Z'), new Date('2026-11-10T15:00:00Z'))).toBe('sáb, 7 nov');
    expect(rotuloDoDia(new Date('2025-11-08T01:30:00Z'), agora)).toBe('07/11/2025');
  });

  it('um tema sem fachada registrada usa a loja genérica', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'aeroporto', nome: 'Aeroporto', historias: [
      { historiaId: 9, titulo: 'Embarque', concluidaEm: '2026-11-07T15:00:00Z', acertos: 1, totalDeInteracoes: 2, xpGanho: 5 },
    ] }] }, agora);

    expect(html).toContain('Aeroporto · 1/2 acertos');
    expect(html).toContain('class="fachada"');
  });

  it('sem histórias, convida a jogar a primeira', () => {
    const html = montarTelaDoHistorico({ temas: [] }, agora);

    expect(html).toContain('Você ainda não jogou nenhuma história');
    expect(html).toContain('href="/"');
    expect(html).not.toContain('resumo-do-historico');
  });

  it('escapa o título e o nome do tema', () => {
    const html = montarTelaDoHistorico({ temas: [{ codigo: 'c', nome: '<u>C</u>', historias: [
      { historiaId: 2, titulo: '<i>x</i>', concluidaEm: '2026-11-07T15:00:00Z', acertos: 0, totalDeInteracoes: 4, xpGanho: 10 },
    ] }] }, agora);

    expect(html).not.toContain('<i>x</i>');
    expect(html).not.toContain('<u>C</u>');
    expect(html).toContain('&lt;i&gt;x&lt;/i&gt;');
  });
});
