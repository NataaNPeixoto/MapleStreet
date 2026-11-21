import { describe, expect, it } from 'vitest';
import type { Inicio } from '../api/tipos';
import { descreverProgresso, juntarNomes, montarTelaInicial } from './inicio';

const lia = { codigo: 'lia', nome: 'Lia' };
const marcus = { codigo: 'marcus', nome: 'Marcus' };

const tema = (codigo: string, extra: Partial<Inicio['temas'][number]> = {}): Inicio['temas'][number] => ({
  codigo, nome: codigo, descricao: `Descrição ${codigo}`, minimoDeHistorias: 3, acertoMinimo: 0.8,
  historiasConcluidas: 0, acertoMedio: null, concluido: false, temHistoria: true, personagens: [lia], ...extra,
});

const exemplo: Inicio = {
  usuario: { nome: 'Natan' },
  nivel: { codigo: 'A2', nome: 'Básico', temasConcluidos: 1, totalDeTemas: 4 },
  xpTotal: 120,
  palavrasParaReforcar: 3,
  continuar: { codigoDoTema: 'cafe', nomeDoTema: 'Café', tituloDaHistoria: 'O primeiro café', personagens: [lia, marcus] },
  temas: [
    tema('cafe', { nome: 'Café', historiasConcluidas: 2, acertoMedio: 0.85, personagens: [lia, marcus] }),
    tema('restaurante', { temHistoria: false }),
    tema('saude'),
    tema('trabalho', { historiasConcluidas: 3, acertoMedio: 0.92, concluido: true }),
  ],
  proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: false },
};

describe('descreverProgresso', () => {
  it('cobre os quatro estados do tema', () => {
    expect(descreverProgresso(exemplo.temas[0])).toBe('2/3 · 85% de acerto');
    expect(descreverProgresso(exemplo.temas[1])).toBe('Em breve');
    expect(descreverProgresso(exemplo.temas[2])).toBe('Nenhuma ainda');
    expect(descreverProgresso(exemplo.temas[3])).toBe('Concluído · 92%');
  });
});

describe('montarTelaInicial', () => {
  it('mostra nível, XP e palavras para reforçar no cabeçalho', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('A2');
    expect(html).toContain('120 XP');
    expect(html).toContain('3 para reforçar');
  });

  it('tem o cartão continuar com a história e os avatares', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('O primeiro café');
    expect(html).toContain('href="/historia.html?tema=cafe"');
    expect(html).toContain('data-avatar="lia"');
    expect(html).toContain('data-avatar="marcus"');
  });

  it('junta os nomes do elenco com vírgula e "e" no último', () => {
    expect(juntarNomes(['Lia'])).toBe('Lia');
    expect(juntarNomes(['Lia', 'Marcus'])).toBe('Lia e Marcus');
    expect(juntarNomes(['Lia', 'Maya', 'Mrs. Carter'])).toBe('Lia, Maya e Mrs. Carter');
  });

  it('lista três personagens no cartão continuar sem repetir o "e"', () => {
    const maya = { codigo: 'colega', nome: 'Maya' };
    const carter = { codigo: 'chefe', nome: 'Mrs. Carter' };
    const html = montarTelaInicial({ ...exemplo, continuar: { ...exemplo.continuar!, personagens: [lia, maya, carter] } });

    expect(html).toContain('Lia, Maya e Mrs. Carter');
  });

  it('mostra o progresso do nível', () => {
    expect(montarTelaInicial(exemplo)).toContain('1 de 4 temas concluídos');
  });

  it('só os temas com história viram links', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('href="/historia.html?tema=saude"');
    expect(html).not.toContain('href="/historia.html?tema=restaurante"');
  });

  it('mostra o próximo nível bloqueado e a navegação com Início ativo', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('B1 · Intermediário — em breve · conclua os 4 temas do A2');
    expect(html).toContain('class="tema bloqueado"');
    expect(html).toContain('aria-current="page"');
  });

  it('com os temas concluídos, mostra o próximo nível liberado, mas ainda em breve e sem link', () => {
    const html = montarTelaInicial({ ...exemplo, proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: true } });
    const secao = html.slice(html.indexOf('Próximo nível'), html.indexOf('</main>'));

    expect(secao).toContain('B1 · Intermediário liberado — em breve');
    expect(secao).not.toContain('conclua os');
    expect(secao).toContain('class="tema liberado"');
    expect(secao).not.toContain('<a ');
  });

  it('sem próximo nível, não mostra a seção', () => {
    expect(montarTelaInicial({ ...exemplo, proximoNivel: null })).not.toContain('Próximo nível');
  });

  it('sem história sugerida, não mostra o cartão continuar', () => {
    expect(montarTelaInicial({ ...exemplo, continuar: null })).not.toContain('class="continuar"');
  });

  it('escapa o texto vindo da API', () => {
    const html = montarTelaInicial({ ...exemplo, usuario: { nome: '<script>' }, temas: [tema('x', { nome: '<b>X</b>' })] });

    expect(html).not.toContain('<b>X</b>');
    expect(html).toContain('&lt;b&gt;X&lt;/b&gt;');
  });
});
