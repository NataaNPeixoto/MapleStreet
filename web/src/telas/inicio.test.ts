import { describe, expect, it } from 'vitest';
import type { Inicio } from '../api/tipos';
import css from '../estilos.css?raw';
import { descreverProgresso, juntarNomes, montarTelaInicial } from './inicio';

const lia = { codigo: 'lia', nome: 'Lia' };
const marcus = { codigo: 'marcus', nome: 'Marcus' };

const tema = (codigo: string, extra: Partial<Inicio['temas'][number]> = {}): Inicio['temas'][number] => ({
  codigo, nome: codigo, descricao: `Descrição ${codigo}`, minimoDeHistorias: 3, acertoMinimo: 0.8,
  historiasConcluidas: 0, acertoMedio: null, concluido: false, temHistoria: true, personagens: [lia], preparandoHistoria: false, ...extra,
});

const exemplo: Inicio = {
  usuario: { nome: 'Natan' },
  nivel: { codigo: 'A2', nome: 'Básico', temasConcluidos: 1, totalDeTemas: 4 },
  xpTotal: 120,
  palavrasParaReforcar: 3,
  continuar: { codigoDoTema: 'cafe', nomeDoTema: 'Café', tituloDaHistoria: 'O primeiro café', personagens: [lia, marcus], preparandoHistoria: false },
  temas: [
    tema('cafe', { nome: 'Café', historiasConcluidas: 2, acertoMedio: 0.85, personagens: [lia, marcus] }),
    tema('restaurante', { temHistoria: false }),
    tema('saude'),
    tema('trabalho', { historiasConcluidas: 3, acertoMedio: 0.92, concluido: true }),
  ],
  proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: false },
};

/** O trecho do HTML que começa no primeiro `marcador` e termina no primeiro `fim` depois dele. */
function trecho(html: string, marcador: string, fim: string): string {
  const inicio = html.indexOf(marcador);
  if (inicio < 0) throw new Error(`"${marcador}" não encontrado.`);
  return html.slice(inicio, html.indexOf(fim, inicio));
}

/** O `<li>` da loja que leva ao tema. */
const loja = (html: string, codigo: string) => {
  const inicio = html.lastIndexOf('<li', html.indexOf(`tema=${codigo}"`));
  return html.slice(inicio, html.indexOf('</li>', inicio));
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
  it('mostra a placa da rua, a saudação e os chips de nível, XP e palavras para reforçar', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('MAPLE ST.');
    expect(html).toContain('Olá, Natan!');
    expect(html).toContain('A2 · Básico');
    expect(html).toContain('120 XP');
    expect(html).toContain('3 para reforçar');
  });

  it('tem o cartão continuar com a fachada do tema, a história, a descrição do tema e os avatares', () => {
    const html = montarTelaInicial(exemplo);
    const cartao = trecho(html, 'class="continuar"', '</a>');

    expect(cartao).toContain('href="/historia.html?tema=cafe"');
    expect(cartao).toContain('Continuar · Café');
    expect(cartao).toContain('MAPLE CAFÉ');
    expect(cartao).toContain('Descrição cafe');
    expect(cartao).toContain('--cor-do-tema:#C8553D');
    expect(cartao).toContain('O primeiro café');
    expect(cartao).toContain('data-avatar="lia"');
    expect(cartao).toContain('data-avatar="marcus"');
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

  it('mostra o progresso do nível em segmentos, um por tema, na cor de cada tema', () => {
    const html = montarTelaInicial(exemplo);
    const segmentos = trecho(html, 'class="segmentos"', '</div>');

    expect(html).toContain('1 de 4 lugares concluídos');
    expect(segmentos).toContain('aria-label="Progresso no nível A2" aria-valuemin="0" aria-valuemax="100" aria-valuenow="25"');
    expect(segmentos.match(/<i /g)).toHaveLength(4);
    expect(segmentos).toContain('--fracao:67%;--cor-do-tema:#C8553D');
    expect(segmentos).toContain('--fracao:100%;--cor-do-tema:#3E5578');
  });

  it('cada tema é uma loja da rua com a fachada e os selos Nova e Concluído', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('A rua do A2');
    expect(loja(html, 'saude')).toContain('PHARMACY');
    expect(loja(html, 'saude')).toContain('selo-nova');
    expect(loja(html, 'trabalho')).toContain('selo-concluido');
    expect(loja(html, 'trabalho')).toContain('class="loja concluido"');
    expect(loja(html, 'cafe')).not.toContain('class="selo');
  });

  it('só os temas com história viram links', () => {
    const html = montarTelaInicial(exemplo);

    expect(html).toContain('href="/historia.html?tema=saude"');
    expect(html).not.toContain('href="/historia.html?tema=restaurante"');
    expect(html).toMatch(/<li class="loja em-breve"[^>]*aria-disabled="true"/);
  });

  it('um tema sem fachada registrada usa a loja genérica', () => {
    const html = montarTelaInicial({ ...exemplo, continuar: null, temas: [tema('aeroporto', { nome: 'Aeroporto' })] });

    expect(loja(html, 'aeroporto')).toContain('Aeroporto');
    expect(loja(html, 'aeroporto')).toContain('class="fachada"');
    expect(html).toContain('A rua do A2</h2><span>1 lugar</span>');
  });

  it('mostra o próximo nível em obra, bloqueado, e a navegação com Início ativo', () => {
    const html = montarTelaInicial(exemplo);
    const secao = trecho(html, 'class="proximo-nivel', '</section>');

    expect(secao).toContain('Próximo nível');
    expect(secao).toContain('B1 · Intermediário');
    expect(secao).toContain('Em breve · conclua os 4 lugares do A2');
    expect(secao).toContain('EM BREVE');
    expect(html).toContain('class="proximo-nivel bloqueado" aria-disabled="true"');
    expect(trecho(html, 'class="aba ativa"', '</a>')).toContain('aria-current="page"');
    expect(trecho(html, 'class="aba ativa"', '</a>')).toContain('Início');
  });

  it('com os temas concluídos, mostra o próximo nível liberado, mas ainda em breve e sem link', () => {
    const html = montarTelaInicial({ ...exemplo, proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: true } });
    const secao = trecho(html, 'class="proximo-nivel', '</section>');

    expect(secao).toContain('B1 · Intermediário');
    expect(secao).toContain('Liberado — em breve');
    expect(secao).not.toContain('conclua os');
    expect(secao).toContain('proximo-nivel liberado');
    expect(secao).not.toContain('<a ');
  });

  it('sem próximo nível, não mostra a seção', () => {
    expect(montarTelaInicial({ ...exemplo, proximoNivel: null })).not.toContain('Próximo nível');
  });

  it('sem história sugerida, não mostra o cartão continuar', () => {
    expect(montarTelaInicial({ ...exemplo, continuar: null })).not.toContain('class="continuar"');
  });

  it('escapa o texto vindo da API', () => {
    const html = montarTelaInicial({
      ...exemplo,
      usuario: { nome: '<script>' },
      continuar: { ...exemplo.continuar!, tituloDaHistoria: '<img src=x>' },
      temas: [tema('x', { nome: '<b>X</b>', descricao: '"><i>' })],
    });

    expect(html).not.toContain('<script>');
    expect(html).not.toContain('<img src=x>');
    expect(html).not.toContain('<b>X</b>');
    expect(html).not.toContain('"><i>');
    expect(html).toContain('&lt;b&gt;X&lt;/b&gt;');
  });
});

describe('aviso de história nova em preparo', () => {
  const comPreparo: Inicio = {
    ...exemplo,
    continuar: { ...exemplo.continuar!, preparandoHistoria: true },
    temas: exemplo.temas.map(t => (t.codigo === 'cafe' ? { ...t, preparandoHistoria: true } : t)),
  };

  it('mostra o selo animado só na loja do tema em preparo', () => {
    const html = montarTelaInicial({ ...comPreparo, continuar: null });

    expect(loja(html, 'cafe')).toContain('class="preparando"');
    expect(loja(html, 'cafe')).toContain('Preparando uma história nova…');
    expect(loja(html, 'cafe')).toMatch(/class="preparando-pontos" aria-hidden="true"/);
    expect(loja(html, 'saude')).not.toContain('Preparando');
    expect(loja(html, 'trabalho')).not.toContain('Preparando');
  });

  it('mostra o aviso também no cartão Continuar do tema sugerido', () => {
    const continuar = trecho(montarTelaInicial(comPreparo), 'class="continuar"', '</a>');

    expect(continuar).toContain('Preparando uma história nova…');
  });

  it('sem preparo, nenhum aviso aparece', () => {
    expect(montarTelaInicial(exemplo)).not.toContain('Preparando uma história nova');
  });

  it('o selo para de pular com movimento reduzido', () => {
    const reduzido = css.slice(css.indexOf('@media (prefers-reduced-motion: reduce)'));

    expect(css).toMatch(/\.preparando-pontos i \{[^}]*animation: preparando/);
    expect(reduzido).toMatch(/\.preparando-pontos i \{ animation: none/);
  });
});
