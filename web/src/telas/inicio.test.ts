// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { Inicio } from '../api/tipos';
import css from './inicio.css?raw';
import {
  descreverProgresso, juntarNomes, ligarTelaInicial, montarCartaoDaLoja, montarSaudacao, montarTelaInicial, temaInicial, textoDoRelogio,
} from './inicio';
import { RelogioDaRua } from '../visual/hora';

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
    tema('restaurante', { nome: 'Restaurante', temHistoria: false }),
    tema('saude', { nome: 'Saúde e farmácia' }),
    tema('trabalho', { nome: 'Trabalho', historiasConcluidas: 3, acertoMedio: 0.92, concluido: true }),
  ],
  proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: false },
};

const montar = (dados: Inicio = exemplo) => {
  document.body.innerHTML = `<div id="app">${montarTelaInicial(dados, 'manha')}</div>`;
  return document.querySelector<HTMLElement>('#app')!;
};
const cartao = () => document.querySelector<HTMLElement>('[data-cartao-loja]')!;
const loja = (codigo: string) => document.querySelector<HTMLElement>(`.predio[data-lugar="${codigo}"]`)!;

describe('descreverProgresso e juntarNomes', () => {
  it('cobre os quatro estados do tema', () => {
    expect(descreverProgresso(exemplo.temas[0])).toBe('2/3 · 85% de acerto');
    expect(descreverProgresso(exemplo.temas[1])).toBe('Em breve');
    expect(descreverProgresso(exemplo.temas[2])).toBe('Nenhuma ainda');
    expect(descreverProgresso(exemplo.temas[3])).toBe('Concluído · 92%');
  });

  it('junta os nomes do elenco com vírgula e "e" no último', () => {
    expect(juntarNomes(['Lia'])).toBe('Lia');
    expect(juntarNomes(['Lia', 'Marcus'])).toBe('Lia e Marcus');
    expect(juntarNomes(['Lia', 'Maya', 'Mrs. Carter'])).toBe('Lia, Maya e Mrs. Carter');
  });
});

describe('montarTelaInicial', () => {
  it('saúda pelo nome conforme a hora e mostra o relógio da rua', () => {
    montar();
    expect(document.querySelector('h1#saudacao')!.textContent).toContain('Bom dia, Natan!');
    expect(montarSaudacao('Natan', 'noite')).toContain('Boa noite, Natan.');
    expect(montarSaudacao('natan', 'noite')).toContain('Boa noite, Natan.');
    expect(montarSaudacao('<b>x', 'manha')).toContain('&lt;b&gt;x');
    expect(textoDoRelogio('auto', 'manha', new Date(2026, 11, 5, 7, 5))).toBe('Maple Street · 7h05');
    expect(textoDoRelogio('noite', 'noite', new Date())).toBe('Maple Street · noite');
  });

  it('desenha uma fachada por tema, a obra do próximo nível e casas entre elas', () => {
    montar();
    expect([...document.querySelectorAll<HTMLElement>('.predio-tema')].map(p => p.dataset.lugar)).toEqual(['cafe', 'restaurante', 'saude', 'trabalho']);
    expect(loja('cafe').textContent).toContain('Maple Café');
    expect(loja('saude').textContent).toContain('PHARMACY');
    expect(document.querySelector('.predio-obra')!.textContent).toContain('EM BREVE');
    expect(document.querySelectorAll('.predio-casa').length).toBeGreaterThanOrEqual(4);
  });

  it('as lojas são botões com o progresso no nome acessível; as casas não', () => {
    montar();
    expect(loja('cafe').tagName).toBe('BUTTON');
    expect(loja('cafe').getAttribute('aria-label')).toBe('Café: 2/3 · 85% de acerto. Mostrar no balcão');
    expect(loja('restaurante').getAttribute('aria-label')).toContain('Em breve');
    expect(document.querySelector('.predio-casa')!.tagName).toBe('DIV');
    expect(document.querySelector('.predio-obra')!.getAttribute('aria-label')).toContain('Obra do B1');
  });

  it('o balcão abre no tema sugerido, com o título da história, o progresso e o link para jogar', () => {
    montar();
    const c = cartao();
    expect(c.dataset.tema).toBe('cafe');
    expect(c.querySelector('h2')!.textContent).toBe('O primeiro café');
    expect(c.querySelector('a.botao')!.getAttribute('href')).toBe('/historia.html?tema=cafe');
    expect(c.querySelector('a.botao')!.textContent).toContain('Entrar no café');
    expect(c.querySelector('[role="progressbar"]')!.getAttribute('aria-valuenow')).toBe('67');
    expect(c.querySelectorAll('.trilho-progresso i.cheio')).toHaveLength(2);
    expect(c.textContent).toContain('Lia e Marcus');
    expect(c.querySelector('[data-avatar="marcus"]')).not.toBeNull();
  });

  it('sem sugestão, abre no primeiro tema com história', () => {
    expect(temaInicial({ ...exemplo, continuar: null, temas: [exemplo.temas[1], exemplo.temas[2]] })?.codigo).toBe('saude');
  });

  it('tema concluído tem selo e "Rever"; tema sem história não tem link', () => {
    const concluido = montarCartaoDaLoja(exemplo.temas[3], exemplo, 'tarde');
    expect(concluido).toContain('selo-concluido');
    expect(concluido).toContain('Rever uma história');
    const novo = montarCartaoDaLoja(exemplo.temas[2], exemplo, 'tarde');
    expect(novo).toContain('selo-nova');
    expect(novo).toContain('href="/historia.html?tema=saude"');
    const emBreve = montarCartaoDaLoja(exemplo.temas[1], exemplo, 'tarde');
    expect(emBreve).not.toContain('<a ');
    expect(emBreve).toContain('aria-disabled="true"');
  });

  it('a voz da loja muda com a hora e fala dos moradores na terceira pessoa', () => {
    const manha = montarCartaoDaLoja(exemplo.temas[0], exemplo, 'manha');
    const noite = montarCartaoDaLoja(exemplo.temas[0], exemplo, 'noite');
    expect(manha).not.toBe(noite);
    expect(manha).toContain('O Marcus');
    expect(`${manha}${noite}`).not.toMatch(/você/i);
  });

  it('um tema desconhecido (futuro B1) usa a fachada genérica e a descrição como voz', () => {
    montar({ ...exemplo, continuar: null, temas: [tema('aeroporto', { nome: 'Aeroporto', descricao: 'Pegar um voo' })] });
    expect(loja('aeroporto')).not.toBeNull();
    expect(cartao().querySelector('.voz')!.textContent).toBe('Pegar um voo');
    expect(cartao().querySelector('a.botao')!.getAttribute('href')).toBe('/historia.html?tema=aeroporto');
  });

  it('mostra o nível em segmentos, um por tema, o XP e as palavras para reforçar', () => {
    montar();
    const nivel = document.querySelector('.cartao-nivel')!;
    expect(nivel.textContent).toContain('A2 · Básico');
    expect(nivel.textContent).toContain('1 de 4 lugares concluídos.');
    expect(nivel.querySelector('[role="progressbar"]')!.getAttribute('aria-valuenow')).toBe('25');
    expect(nivel.querySelectorAll('.lugares-nivel span')).toHaveLength(4);
    expect(nivel.innerHTML).toContain('--fracao:67%');
    expect(nivel.textContent).toContain('120 XP');
    expect(nivel.textContent).toContain('3 palavras para reforçar');
  });

  it('o próximo nível aparece em obra, bloqueado ou liberado, sempre sem link', () => {
    montar();
    const obra = document.querySelector('.cartao-obra')!;
    expect(obra.textContent).toContain('B1 · Intermediário');
    expect(obra.textContent).toContain('conclua os 4 lugares do A2');
    expect(obra.getAttribute('aria-disabled')).toBe('true');
    expect(obra.querySelector('a')).toBeNull();

    montar({ ...exemplo, proximoNivel: { codigo: 'B1', nome: 'Intermediário', liberado: true } });
    expect(document.querySelector('.cartao-obra')!.textContent).toContain('Liberado — em breve');

    montar({ ...exemplo, proximoNivel: null });
    expect(document.querySelector('.cartao-obra')).toBeNull();
    expect(document.querySelector('.predio-obra')).toBeNull();
  });

  it('tem o atalho dos passeios e a conta com o nome', () => {
    montar();
    expect(document.querySelector('a.pilula[href="/historico.html"]')).not.toBeNull();
    expect(document.querySelector('.botao-conta')!.getAttribute('aria-label')).toBe('Conta de Natan');
    expect(document.querySelector('.menu-conta a[href="/"]')!.getAttribute('aria-current')).toBe('page');
  });

  it('escapa o texto vindo da API', () => {
    const html = montarTelaInicial({
      ...exemplo,
      usuario: { nome: '<script>' },
      continuar: { ...exemplo.continuar!, codigoDoTema: 'x', tituloDaHistoria: '<img src=x>' },
      temas: [tema('x', { nome: '<b>X</b>', descricao: '"><em data-x>', personagens: [{ codigo: 'lia', nome: '<u>' }] })],
      proximoNivel: { codigo: '<B1>', nome: '<i>', liberado: false },
    }, 'manha');

    expect(html).not.toContain('<script>');
    expect(html).not.toContain('<img src=x>');
    expect(html).not.toContain('<b>X</b>');
    expect(html).not.toContain('<em data-x>');
    expect(html).toContain('&quot;&gt;&lt;em data-x&gt;');
    expect(html).not.toContain('<u>');
    expect(html).toContain('&lt;b&gt;X&lt;/b&gt;');
  });
});

describe('aviso de história nova em preparo', () => {
  const comPreparo: Inicio = { ...exemplo, temas: exemplo.temas.map(t => (t.codigo === 'saude' ? { ...t, preparandoHistoria: true } : t)) };

  it('aparece no cartão e no nome acessível só da loja em preparo', () => {
    const html = montarCartaoDaLoja(comPreparo.temas[2], comPreparo, 'manha');
    expect(html).toContain('class="preparando"');
    expect(html).toContain('Preparando uma história nova…');
    expect(html).toMatch(/class="preparando-pontos" aria-hidden="true"/);
    montar(comPreparo);
    expect(loja('saude').getAttribute('aria-label')).toContain('preparando uma história nova');
    expect(loja('cafe').getAttribute('aria-label')).not.toContain('preparando');
    expect(cartao().textContent).not.toContain('Preparando');
  });

  it('vale também para o tema sugerido (Continuar)', () => {
    const dados = { ...exemplo, continuar: { ...exemplo.continuar!, preparandoHistoria: true } };
    expect(montarCartaoDaLoja(dados.temas[0], dados, 'manha')).toContain('Preparando uma história nova…');
  });

  it('os pontos param de pular com movimento reduzido', () => {
    const reduzido = css.slice(css.indexOf('@media (prefers-reduced-motion: reduce)'));
    expect(css).toMatch(/\.preparando-pontos i \{[^}]*animation: preparando/);
    expect(reduzido).toMatch(/\.preparando-pontos i \{ animation: none/);
  });
});

describe('ligarTelaInicial', () => {
  beforeEach(() => { vi.useFakeTimers(); });
  afterEach(() => { vi.useRealTimers(); document.documentElement.removeAttribute('data-hora'); });

  const ligar = (dados = exemplo) => {
    const raiz = montar(dados);
    const relogio = new RelogioDaRua(document.documentElement, 'manha');
    const aoSair = vi.fn(async () => {});
    ligarTelaInicial(raiz, dados, { relogio, aoSair, movimentoReduzido: true });
    return { relogio, aoSair };
  };

  it('tocar numa loja abre a fachada e troca o cartão do balcão', () => {
    ligar();
    loja('saude').click();
    expect(loja('saude').classList.contains('aberta')).toBe(true);
    expect(loja('cafe').classList.contains('aberta')).toBe(false);
    expect(cartao().dataset.tema).toBe('saude');
    expect(cartao().querySelector('a.botao')!.getAttribute('href')).toBe('/historia.html?tema=saude');
  });

  it('tocar na obra mostra o B1 no balcão, sem link, e um aviso', () => {
    ligar();
    document.querySelector<HTMLButtonElement>('.predio-obra')!.click();
    expect(cartao().textContent).toContain('B1 · Intermediário');
    expect(cartao().querySelector('a')).toBeNull();
    expect(document.querySelector('[data-aviso]')!.textContent).toContain('Conclua os 4 lugares do A2');
  });

  it('a saudação e a voz da loja acompanham a troca de hora', () => {
    const { relogio } = ligar();
    const vozDaManha = cartao().querySelector('.voz')!.textContent;
    relogio.escolher('noite');
    expect(document.documentElement.dataset.hora).toBe('noite');
    expect(document.querySelector('[data-saudacao]')!.textContent).toContain('Boa noite');
    expect(document.querySelector('[data-relogio]')!.textContent).toBe('Maple Street · noite');
    expect(cartao().querySelector('.voz')!.textContent).not.toBe(vozDaManha);
  });

  it('o "Sair" do menu da conta chama a saída uma vez', () => {
    const { aoSair } = ligar();
    document.querySelector<HTMLButtonElement>('.botao-conta')!.click();
    const sair = document.querySelector<HTMLButtonElement>('[data-acao="sair"]')!;
    sair.click();
    sair.click();
    expect(aoSair).toHaveBeenCalledTimes(1);
  });
});
