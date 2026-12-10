// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { DegrauDoTema, Inicio } from '../api/tipos';
import css from './inicio.css?raw';
import {
  descreverDegrau, descreverProgresso, enderecoDoBairro, estiloDoNivel, juntarNomes, ligarTelaInicial, loteDoInicio, montarCartaoDaLoja, montarDegraus,
  montarSaudacao, montarTelaInicial, podeMudar, temaInicial, textoDoRelogio,
} from './inicio';
import { RelogioDaRua } from '../visual/hora';
import type { ResultadoDoAvanco } from '../api/cliente';
import { DURACAO_DA_MUDANCA, DURACAO_REDUZIDA } from './mudanca';

const lia = { codigo: 'lia', nome: 'Lia' };
const marcus = { codigo: 'marcus', nome: 'Marcus' };

/** Os três degraus de um lugar com o degrau `atual` (nulo: todos concluídos); `extra[i]` ajusta o degrau i + 1. */
const degraus = (atual: number | null, extra: Partial<DegrauDoTema>[] = []): DegrauDoTema[] =>
  ['Pedir', 'Escolher', 'Resolver'].map((nome, i) => ({
    ordem: i + 1, nome, historiasConcluidas: 0, minimoDeHistorias: 2, acertoMedio: null, acertoMinimo: 0.8,
    concluido: atual === null || i + 1 < atual, atual: i + 1 === atual, bloqueado: atual !== null && i + 1 > atual, ...extra[i],
  }));

const tema = (codigo: string, extra: Partial<Inicio['temas'][number]> = {}): Inicio['temas'][number] => ({
  codigo, nome: codigo, descricao: `Descrição ${codigo}`, concluido: false, temHistoria: true, personagens: [lia], preparandoHistoria: false,
  degraus: degraus(1), degrauAtual: 1, ...extra,
});

const semAjuda = { perguntasEmIngles: false, traducaoEscondida: false, devagarSoDepoisDeOuvir: false, escutaFraseInteira: false };

const feito = { historiasConcluidas: 2, acertoMedio: 0.9 };

const exemplo: Inicio = {
  usuario: { nome: 'Natan', protagonista: { codigo: 'lia', nome: 'Lia' }, escolheuProtagonista: true },
  protagonistas: [{ codigo: 'lia', nome: 'Lia' }, { codigo: 'noah', nome: 'Noah' }],
  nivel: { codigo: 'A2', nome: 'Básico', temasConcluidos: 1, totalDeTemas: 4, bairro: 'Maple Street', atual: true, ajuda: semAjuda },
  nivelAtual: 'A2',
  niveis: [{ codigo: 'A2', nome: 'Básico', bairro: 'Maple Street', atual: true, concluido: false }],
  xpTotal: 120,
  palavrasParaReforcar: 3,
  continuar: {
    codigoDoTema: 'cafe', nomeDoTema: 'Café', tituloDaHistoria: 'O primeiro café', personagens: [lia, marcus], preparandoHistoria: false,
    degrau: { ordem: 2, nome: 'Escolher' },
  },
  temas: [
    tema('cafe', { nome: 'Café', personagens: [lia, marcus], degrauAtual: 2, degraus: degraus(2, [feito, { historiasConcluidas: 1, acertoMedio: 0.85 }]) }),
    tema('restaurante', { nome: 'Restaurante', temHistoria: false }),
    tema('saude', { nome: 'Saúde e farmácia' }),
    tema('trabalho', {
      nome: 'Trabalho', concluido: true, degrauAtual: null,
      degraus: degraus(null, [{ ...feito, acertoMedio: 0.92 }, { ...feito, acertoMedio: 0.9 }, { ...feito, acertoMedio: 0.94 }]),
    }),
  ],
  proximoNivel: { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue', liberado: false, emBreve: false },
};

const montar = (dados: Inicio = exemplo) => {
  document.body.innerHTML = `<div id="app">${montarTelaInicial(dados, 'manha')}</div>`;
  return document.querySelector<HTMLElement>('#app')!;
};
const cartao = () => document.querySelector<HTMLElement>('[data-cartao-loja]')!;
const loja = (codigo: string) => document.querySelector<HTMLElement>(`.predio[data-lugar="${codigo}"]`)!;

describe('descreverProgresso e juntarNomes', () => {
  it('cobre os quatro estados do tema (o progresso é o do degrau atual; o concluído, a média dos degraus)', () => {
    expect(descreverProgresso(exemplo.temas[0])).toBe('1/2 · 85% de acerto');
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
    expect(loja('cafe').getAttribute('aria-label')).toBe('Café, Degrau 2 de 3 · Escolher: 1/2 · 85% de acerto. Mostrar no balcão');
    expect(loja('cafe').querySelector('.tabuleta')!.textContent).toBe('Café · degrau 2/3');
    expect(loja('trabalho').getAttribute('aria-label')).toBe('Trabalho, Os 3 degraus concluídos: Concluído · 92%. Mostrar no balcão');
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
    const trilho = c.querySelector('.trilho-progresso')!;
    expect(trilho.getAttribute('aria-label')).toBe('Progresso no degrau Escolher');
    expect(trilho.getAttribute('aria-valuenow')).toBe('50');
    expect(trilho.querySelectorAll('i')).toHaveLength(2);
    expect(trilho.querySelectorAll('i.cheio')).toHaveLength(1);
    expect(c.querySelector('.progresso-texto')!.textContent).toBe('1/2 · 85% de acerto');
    expect(c.querySelector('.subida-titulo')!.textContent).toBe('Degrau 2 de 3 · Escolher');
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
    // Café: degrau 1 inteiro + metade do 2 = 1,5 de 3 degraus.
    expect(nivel.innerHTML).toContain('--fracao:50%');
    expect(nivel.innerHTML).toContain('--fracao:100%');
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

    montar({ ...exemplo, proximoNivel: { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue', liberado: true, emBreve: true } });
    expect(document.querySelector('.cartao-obra')!.textContent).toContain('Liberado em breve');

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
      proximoNivel: { codigo: '<B1>', nome: '<i>', bairro: '<Av>', liberado: false, emBreve: false },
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

describe('protagonista da conta (entrega 20)', () => {
  const noah = { codigo: 'noah', nome: 'Noah' };
  const comNoah: Inicio = {
    ...exemplo,
    usuario: { ...exemplo.usuario, protagonista: noah },
    continuar: { ...exemplo.continuar!, personagens: [noah, marcus] },
    temas: exemplo.temas.map(t => ({ ...t, personagens: t.personagens.map(p => (p.codigo === 'lia' ? noah : p)) })),
  };

  it('o Noah fica diante da primeira casa, a Lia não aparece, e o café separou a xícara dele', () => {
    montar(comNoah);
    expect(document.querySelector('[data-morador="noah"]')).not.toBeNull();
    expect(document.querySelector('[data-morador="lia"]')).toBeNull();
    expect(cartao().querySelector('.voz')!.textContent).toBe('Cheirinho de café passado agora. O Marcus já separou a xícara do Noah.');
    expect(cartao().querySelector('.elenco-mini')!.textContent).toContain('Noah e Marcus');
    expect(document.body.textContent).not.toContain('Lia');
  });

  it('o menu da conta diz quem é o protagonista e "Trocar de protagonista" chama a troca', () => {
    const raiz = montar(comNoah);
    const aoTrocarProtagonista = vi.fn();
    ligarTelaInicial(raiz, comNoah, { relogio: new RelogioDaRua(document.documentElement, 'manha'), aoSair: async () => {}, movimentoReduzido: true, aoTrocarProtagonista });
    const trocar = document.querySelector<HTMLButtonElement>('[data-acao="trocar-protagonista"]')!;
    expect(trocar.textContent).toContain('Hoje: Noah');
    trocar.click();
    expect(aoTrocarProtagonista).toHaveBeenCalledTimes(1);
  });

  it('numa resposta antiga, sem o protagonista, vale a Lia', () => {
    montar({ ...exemplo, usuario: { nome: 'Natan' }, protagonistas: undefined });
    expect(document.querySelector('[data-morador="lia"]')).not.toBeNull();
    expect(cartao().querySelector('.voz')!.textContent).toContain('a xícara da Lia');
  });
});

describe('degraus no balcão', () => {
  const marcadores = (html: string) => {
    document.body.innerHTML = html;
    return [...document.querySelectorAll<HTMLElement>('.degraus > li')];
  };

  it('três marcadores: concluído (✓), atual (número, aria-current) e bloqueado (cadeado), com o estado em texto', () => {
    const [primeiro, segundo, terceiro] = marcadores(montarDegraus(exemplo.temas[0]));
    expect(document.querySelector('.degraus')!.getAttribute('aria-label')).toBe('Degraus do Café');
    expect(primeiro.className).toBe('degrau degrau-concluido');
    expect(primeiro.textContent).toBe('Degrau 1: Pedir, feito');
    expect(primeiro.querySelector('.degrau-marca svg')).not.toBeNull();
    expect(segundo.className).toBe('degrau degrau-atual');
    expect(segundo.getAttribute('aria-current')).toBe('step');
    expect(segundo.textContent).toBe('2Degrau 2: Escolher, agora');
    expect(segundo.querySelector('.degrau-marca')!.getAttribute('aria-hidden')).toBe('true');
    expect(terceiro.className).toBe('degrau degrau-bloqueado');
    expect(terceiro.textContent).toBe('Degrau 3: Resolver, fechado');
    expect(terceiro.querySelector('.degrau-marca svg')).not.toBeNull();
    expect(document.querySelectorAll('[aria-current]')).toHaveLength(1);
  });

  it('com o lugar concluído, os três ficam feitos e o título diz isso', () => {
    const concluido = exemplo.temas[3];
    expect(marcadores(montarDegraus(concluido)).map(li => li.className)).toEqual(Array(3).fill('degrau degrau-concluido'));
    expect(document.querySelector('[aria-current]')).toBeNull();
    expect(descreverDegrau(concluido)).toBe('Os 3 degraus concluídos');
    expect(montarCartaoDaLoja(concluido, exemplo, 'tarde')).toContain('Os 3 degraus concluídos');
  });

  it('o selo "Concluído" só com os três degraus: dois feitos ainda não bastam', () => {
    const quase = tema('cafe', { nome: 'Café', degrauAtual: 3, degraus: degraus(3, [feito, feito, { historiasConcluidas: 1, acertoMedio: 1 }]) });
    const html = montarCartaoDaLoja(quase, { ...exemplo, continuar: null }, 'manha');
    expect(html).not.toContain('selo-concluido');
    expect(html).toContain('Degrau 3 de 3 · Resolver');
    expect(descreverProgresso(quase)).toBe('1/2 · 100% de acerto');
  });

  it('um degrau recém-aberto ganha o selo "Degrau novo"; um lugar nunca jogado, "Nova"', () => {
    const aberto = tema('cafe', { nome: 'Café', degrauAtual: 2, degraus: degraus(2, [feito]) });
    expect(montarCartaoDaLoja(aberto, exemplo, 'manha')).toContain('<span class="selo selo-nova">Degrau novo</span>');
    expect(descreverProgresso(aberto)).toBe('Nenhuma ainda');
    expect(montarCartaoDaLoja(exemplo.temas[2], exemplo, 'manha')).toContain('<span class="selo selo-nova">Nova</span>');
  });

  it('um lugar em breve não mostra degraus', () => {
    expect(montarCartaoDaLoja(exemplo.temas[1], exemplo, 'manha')).not.toContain('class="degraus"');
  });

  it('escapa o nome do degrau', () => {
    const html = montarCartaoDaLoja(tema('cafe', { degraus: degraus(1, [{ nome: '<i>x</i>' }]) }), exemplo, 'manha');
    expect(html).not.toContain('<i>x</i>');
    expect(html).toContain('&lt;i&gt;x&lt;/i&gt;');
  });

  it('a escadinha tem as cores da noite', () => {
    expect(css).toMatch(/\.degrau-estado \{/);
    expect(css).toMatch(/html\[data-hora="noite"\] \.degrau-atual \{/);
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
    expect(document.querySelector('[data-relogio]')!.textContent).toBe('Maple Street · A2 · noite');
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

// ---------------------------------------------------------------- níveis (ADR 018)

const ajudaB1 = { perguntasEmIngles: true, traducaoEscondida: true, devagarSoDepoisDeOuvir: false, escutaFraseInteira: true };
const temasDoB1 = ['hotel', 'entrevista', 'consulta', 'apartamento'].map(codigo => tema(codigo, { nome: codigo }));

/** O usuário já no B1: a Maple Avenue, com o seletor de A2 (concluído) e B1, e o B2 em breve. */
const noB1: Inicio = {
  ...exemplo,
  nivel: { codigo: 'B1', nome: 'Intermediário', temasConcluidos: 0, totalDeTemas: 4, bairro: 'Maple Avenue', atual: true, ajuda: ajudaB1 },
  nivelAtual: 'B1',
  niveis: [
    { codigo: 'A2', nome: 'Básico', bairro: 'Maple Street', atual: false, concluido: true },
    { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue', atual: true, concluido: false },
  ],
  continuar: null,
  temas: temasDoB1,
  proximoNivel: { codigo: 'B2', nome: 'Avançado', bairro: 'Maple Heights', liberado: false, emBreve: true },
};

/** O A2 revisitado por quem já está no B1 (`?nivel=A2`). */
const revisitandoA2: Inicio = {
  ...exemplo,
  nivel: { ...exemplo.nivel, atual: false, temasConcluidos: 4 },
  nivelAtual: 'B1',
  niveis: noB1.niveis,
  proximoNivel: noB1.proximoNivel,
};

/** O A2 concluído, com a Maple Avenue pronta para receber o usuário. */
const comConvite: Inicio = { ...exemplo, proximoNivel: { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue', liberado: true, emBreve: false } };

describe('bairros e seletor', () => {
  it('com um bairro só, a pílula mostra o nível sem menu; o relógio diz o bairro e o nível', () => {
    montar();
    expect(document.querySelector('.pilula-nivel')!.textContent).toContain('A2');
    expect(document.querySelector('.menu-bairro')).toBeNull();
    expect(textoDoRelogio('auto', 'manha', new Date(2026, 11, 5, 7, 5), { bairro: 'Maple Avenue', codigo: 'B1' })).toBe('Maple Avenue · B1 · 7h05');
    expect(document.querySelector('[data-relogio]')!.textContent).toContain('Maple Street · A2 ·');
  });

  it('com dois bairros, o seletor lista A2 (concluído, com ?nivel=) e B1 (seu bairro, na raiz), marcando o exibido', () => {
    montar(noB1);
    const botao = document.querySelector<HTMLButtonElement>('.botao-bairro')!;
    expect(botao.getAttribute('aria-label')).toBe('Bairro: Maple Avenue, nível B1. Trocar de bairro');
    expect(botao.getAttribute('aria-expanded')).toBe('false');
    const itens = [...document.querySelectorAll<HTMLAnchorElement>('.menu-bairro a')];
    expect(itens.map(a => a.getAttribute('href'))).toEqual(['/?nivel=A2', '/']);
    expect(itens[0].textContent).toContain('Maple Street · A2');
    expect(itens[0].textContent).toContain('concluído');
    expect(itens[1].textContent).toContain('seu bairro');
    expect(itens[1].getAttribute('aria-current')).toBe('page');
    expect(itens[0].hasAttribute('aria-current')).toBe(false);
  });

  it('o seletor abre e fecha como os outros menus do topo', () => {
    vi.useFakeTimers();
    const raiz = montar(noB1);
    ligarTelaInicial(raiz, noB1, { relogio: new RelogioDaRua(document.documentElement, 'manha'), aoSair: async () => {}, movimentoReduzido: true });
    const botao = document.querySelector<HTMLButtonElement>('.botao-bairro')!;
    botao.click();
    expect(botao.getAttribute('aria-expanded')).toBe('true');
    expect(document.querySelector<HTMLElement>('.menu-bairro')!.hidden).toBe(false);
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    expect(document.querySelector<HTMLElement>('.menu-bairro')!.hidden).toBe(true);
    vi.useRealTimers();
  });

  it('revisitando o A2, o A2 fica marcado no seletor e o fim da rua vira a esquina de volta à Maple Avenue', () => {
    montar(revisitandoA2);
    expect(document.querySelector('.menu-bairro a[href="/?nivel=A2"]')!.getAttribute('aria-current')).toBe('page');
    expect(enderecoDoBairro(noB1.niveis[1])).toBe('/');
    expect(loteDoInicio(revisitandoA2)).toEqual({ estado: 'esquina', codigo: 'B1', bairro: 'Maple Avenue' });
    const esquina = document.querySelector<HTMLElement>('.predio-obra')!;
    expect(esquina.textContent).toContain('MAPLE AVENUE');
    expect(esquina.getAttribute('aria-label')).toContain('o seu bairro atual');
    expect(document.querySelector('.cartao-esquina a[href="/"]')!.textContent).toContain('Voltar para a Maple Avenue');
    expect(document.querySelector('.cartao-convite')).toBeNull();
    // as lojas do bairro anterior continuam abrindo a história normalmente
    expect(cartao().querySelector('a.botao')!.getAttribute('href')).toBe('/historia.html?tema=cafe');
  });

  it('revisitando o A2, tocar na esquina leva direto ao bairro atual (sem passar pelo cartão do balcão)', () => {
    const raiz = montar(revisitandoA2);
    const aoIrParaOBairroAtual = vi.fn();
    const { escolher } = ligarTelaInicial(raiz, revisitandoA2, {
      relogio: new RelogioDaRua(document.documentElement, 'manha'), aoSair: async () => {}, movimentoReduzido: true, aoIrParaOBairroAtual,
    });
    escolher('obra');
    expect(aoIrParaOBairroAtual).toHaveBeenCalledOnce();
  });

  it('a Maple Avenue tem o próprio estilo: fachadas do B1, sobrados, saudação da avenida e o B2 em obra', () => {
    montar(noB1);
    expect(document.querySelector('.tela-rua')!.classList.contains('tela-avenida')).toBe(true);
    expect([...document.querySelectorAll<HTMLElement>('.predio-tema')].map(p => p.dataset.lugar)).toEqual(['hotel', 'entrevista', 'consulta', 'apartamento']);
    expect(loja('hotel').textContent).toContain('AVENUE HOTEL');
    expect(document.querySelector('.predio-obra')!.textContent).toContain('B2');
    expect(document.querySelector('.rolagem')!.getAttribute('aria-label')).toContain('A Maple Avenue');
    expect(document.querySelector('[data-saudacao]')!.textContent).toContain('hotel');
    expect(montarSaudacao('Natan', 'manha', 'avenida')).not.toBe(montarSaudacao('Natan', 'manha'));
    expect(document.querySelector('.cartao-obra')!.textContent).toContain('Maple Heights');
  });

  it('as lojas do B1 têm cor, botão e voz próprios', () => {
    const html = montarCartaoDaLoja(noB1.temas[0], noB1, 'noite');
    expect(html).toContain('Entrar no hotel');
    expect(html).toContain('Sofia');
    expect(montarCartaoDaLoja(noB1.temas[3], noB1, 'manha')).toContain('Visitar o apartamento');
  });
});

describe('convite para o próximo bairro', () => {
  it('só aparece com o nível liberado e o seguinte com lugares, no bairro atual', () => {
    expect(podeMudar(comConvite.proximoNivel)).toBe(true);
    expect(podeMudar({ ...comConvite.proximoNivel!, emBreve: true })).toBe(false);
    expect(podeMudar({ ...comConvite.proximoNivel!, liberado: false })).toBe(false);
    expect(podeMudar(null)).toBe(false);

    montar(comConvite);
    const convite = document.querySelector<HTMLElement>('.cartao-convite')!;
    expect(convite.querySelector('h2')!.textContent).toBe('A Maple Avenue abriu!');
    expect(convite.querySelector('button[data-acao="mudar"]')!.textContent).toContain('Mudar para a Maple Avenue');
    expect(document.querySelector('.cartao-obra')).toBeNull();
    const portal = document.querySelector<HTMLElement>('.predio-obra')!;
    expect(portal.textContent).toContain('MAPLE AVENUE');
    expect(portal.querySelector('.caminhao')).not.toBeNull();
    expect(portal.getAttribute('aria-label')).toContain('abriu');
  });
});

describe('mudar de bairro', () => {
  beforeEach(() => { vi.useFakeTimers(); });
  afterEach(() => { vi.useRealTimers(); document.documentElement.removeAttribute('data-hora'); });

  const ligar = (avancar: () => Promise<ResultadoDoAvanco>, movimentoReduzido = false) => {
    const raiz = montar(comConvite);
    const relogio = new RelogioDaRua(document.documentElement, 'manha');
    const aoMudar = vi.fn();
    const tela = ligarTelaInicial(raiz, comConvite, { relogio, aoSair: async () => {}, movimentoReduzido, avancar, aoMudar });
    return { aoMudar, tela };
  };
  const botaoDoConvite = () => document.querySelector<HTMLButtonElement>('.cartao-convite button[data-acao="mudar"]')!;

  it('avança, toca a mudança (caminhão e placa do bairro novo) e só depois recarrega no bairro novo', async () => {
    const nivel = { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue' };
    const avancar = vi.fn(async () => ({ ok: true as const, nivel }));
    const { aoMudar, tela } = ligar(avancar);

    botaoDoConvite().click();
    botaoDoConvite().click();
    expect(avancar).toHaveBeenCalledTimes(1);
    expect(botaoDoConvite().disabled).toBe(true);
    expect(botaoDoConvite().textContent).toBe('Chamando o caminhão…');

    await vi.advanceTimersByTimeAsync(0);
    const mudanca = document.querySelector<HTMLElement>('.mudanca')!;
    expect(mudanca.getAttribute('role')).toBe('status');
    expect(mudanca.querySelector('.mudanca-caminhao')).not.toBeNull();
    expect(mudanca.textContent).toContain('Maple Avenue');
    expect(mudanca.textContent).toContain('B1 · Intermediário');
    expect(document.querySelector<HTMLElement>('.tela-rua')!.inert).toBe(true);
    expect(aoMudar).not.toHaveBeenCalled();

    await vi.advanceTimersByTimeAsync(DURACAO_DA_MUDANCA);
    expect(aoMudar).toHaveBeenCalledWith(nivel);
    expect(tela.mudando()).toBeNull();
  });

  it('com movimento reduzido, a mudança é só um fade curto', async () => {
    const nivel = { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue' };
    const { aoMudar } = ligar(async () => ({ ok: true, nivel }), true);
    botaoDoConvite().click();
    await vi.advanceTimersByTimeAsync(0);
    expect(document.querySelector('.mudanca')!.classList.contains('mudanca-reduzida')).toBe(true);
    await vi.advanceTimersByTimeAsync(DURACAO_REDUZIDA);
    expect(aoMudar).toHaveBeenCalled();
    const reduzido = css.slice(css.indexOf('@media (prefers-reduced-motion: reduce)'));
    expect(reduzido).toMatch(/\.mudanca/);
  });

  it('o 409 devolve o botão e mostra a mensagem da API ao lado dele e no aviso', async () => {
    const mensagem = 'Conclua todos os lugares do nível atual para avançar.';
    const { aoMudar } = ligar(async () => ({ ok: false, mensagem }));

    botaoDoConvite().click();
    await vi.advanceTimersByTimeAsync(0);
    expect(document.querySelector('.mudanca')).toBeNull();
    expect(aoMudar).not.toHaveBeenCalled();
    expect(botaoDoConvite().disabled).toBe(false);
    expect(botaoDoConvite().textContent).toContain('Mudar para a Maple Avenue');
    const erro = document.querySelector<HTMLElement>('.cartao-convite .convite-erro')!;
    expect(erro.hidden).toBe(false);
    expect(erro.getAttribute('role')).toBe('alert');
    expect(erro.textContent).toBe(mensagem);
    expect(document.querySelector('[data-aviso]')!.textContent).toBe(mensagem);
  });

  it('tocar no portal mostra o convite também no cartão da loja, com o mesmo botão', () => {
    ligar(async () => ({ ok: false, mensagem: 'x' }));
    document.querySelector<HTMLButtonElement>('.predio-obra')!.click();
    expect(cartao().textContent).toContain('A Maple Avenue abriu!');
    expect(cartao().querySelector('button[data-acao="mudar"]')).not.toBeNull();
  });
});

// ---------------------------------------------------------------- Maple Heights (ADR 019)

const ajudaB2 = {
  perguntasEmIngles: true, traducaoEscondida: true, devagarSoDepoisDeOuvir: true, escutaFraseInteira: true,
  traducaoSoNoResumo: true, escutaFalaInteira: true, narracaoEmIngles: true,
};
const temasDoB2 = ['jornal', 'assembleia', 'escritorio', 'cineclube'].map(codigo => tema(codigo, { nome: codigo }));

/** O usuário já no B2: a Maple Heights, com o seletor de três bairros e o C1 (Maple Park) em breve. */
const noB2: Inicio = {
  ...exemplo,
  nivel: { codigo: 'B2', nome: 'Intermediário superior', temasConcluidos: 0, totalDeTemas: 4, bairro: 'Maple Heights', atual: true, ajuda: ajudaB2 },
  nivelAtual: 'B2',
  niveis: [
    { codigo: 'A2', nome: 'Básico', bairro: 'Maple Street', atual: false, concluido: true },
    { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue', atual: false, concluido: true },
    { codigo: 'B2', nome: 'Intermediário superior', bairro: 'Maple Heights', atual: true, concluido: false },
  ],
  continuar: null,
  temas: temasDoB2,
  proximoNivel: { codigo: 'C1', nome: 'Avançado', bairro: 'Maple Park', liberado: false, emBreve: true },
};

/** O B1 concluído, com a Maple Heights pronta para receber o usuário. */
const b1Concluido: Inicio = {
  ...noB1,
  nivel: { ...noB1.nivel, temasConcluidos: 4 },
  proximoNivel: { codigo: 'B2', nome: 'Intermediário superior', bairro: 'Maple Heights', liberado: true, emBreve: false },
};

describe('Maple Heights (B2)', () => {
  afterEach(() => { vi.useRealTimers(); });

  it('a Heights tem o próprio estilo: fachadas do B2, saudação e relógio do bairro, seletor com três bairros e o C1 em obra', () => {
    montar(noB2);
    expect(estiloDoNivel('B2')).toBe('heights');
    expect(document.querySelector('.tela-rua')!.classList.contains('tela-heights')).toBe(true);
    expect([...document.querySelectorAll<HTMLElement>('.predio-tema')].map(p => p.dataset.lugar)).toEqual(['jornal', 'assembleia', 'escritorio', 'cineclube']);
    expect(loja('jornal').textContent).toContain('Gazette');
    expect(loja('cineclube').textContent).toContain('THE LETTER');
    expect(document.querySelector('[data-relogio]')!.textContent).toContain('Maple Heights · B2 ·');
    expect(montarSaudacao('Natan', 'noite', 'heights')).toContain('baía');
    expect([...document.querySelectorAll('.menu-bairro a')].map(a => a.getAttribute('href'))).toEqual(['/?nivel=A2', '/?nivel=B1', '/']);
    const obra = document.querySelector<HTMLElement>('.predio-obra')!;
    expect(obra.textContent).toContain('EM BREVE');
    expect(obra.textContent).toContain('C1');
    expect(obra.getAttribute('aria-label')).toBe('Obra do C1 · Maple Park, em breve');
    expect(document.querySelector('.cartao-obra')!.textContent).toContain('Maple Park');
    expect(document.querySelector('.cartao-convite')).toBeNull();
  });

  it('as lojas do B2 têm cor, botão e voz próprios', () => {
    expect(montarCartaoDaLoja(noB2.temas[0], noB2, 'manha')).toContain('Entrar na redação');
    expect(montarCartaoDaLoja(noB2.temas[1], noB2, 'manha')).toContain('Mr. Okafor');
    expect(montarCartaoDaLoja(noB2.temas[2], noB2, 'tarde')).toContain('Entrar no escritório');
    expect(montarCartaoDaLoja(noB2.temas[3], noB2, 'noite')).toContain('Entrar no cineclube');
    expect(montarDegraus({ ...noB2.temas[0], nome: 'Redação do jornal' })).toContain('Degraus da Redação do jornal');
  });

  it('com o B1 concluído, o convite e o portal levam à Maple Heights, com o que muda por lá', () => {
    montar(b1Concluido);
    const convite = document.querySelector<HTMLElement>('.cartao-convite')!;
    expect(convite.querySelector('h2')!.textContent).toBe('A Maple Heights abriu!');
    expect(convite.textContent).toContain('narração em inglês');
    expect(convite.querySelector('button[data-acao="mudar"]')!.textContent).toContain('Mudar para a Maple Heights');
    const portal = document.querySelector<HTMLElement>('.predio-obra')!;
    expect(portal.textContent).toContain('MAPLE HEIGHTS');
    expect(portal.querySelector('.caminhao')).not.toBeNull();
  });

  it('a mudança para a Heights mostra a placa do bairro novo e as torres da Heights entrando', async () => {
    vi.useFakeTimers();
    const raiz = montar(b1Concluido);
    const nivel = { codigo: 'B2', nome: 'Intermediário superior', bairro: 'Maple Heights' };
    const aoMudar = vi.fn();
    ligarTelaInicial(raiz, b1Concluido, {
      relogio: new RelogioDaRua(document.documentElement, 'manha'), aoSair: async () => {}, movimentoReduzido: false,
      avancar: async () => ({ ok: true, nivel }), aoMudar,
    });
    document.querySelector<HTMLButtonElement>('.cartao-convite button[data-acao="mudar"]')!.click();
    await vi.advanceTimersByTimeAsync(0);
    const mudanca = document.querySelector<HTMLElement>('.mudanca')!;
    expect(mudanca.classList.contains('mudanca-heights')).toBe(true);
    expect(mudanca.querySelector('.mudanca-placa')!.textContent).toContain('MAPLE HEIGHTS');
    expect(mudanca.textContent).toContain('B2 · Intermediário superior');
    await vi.advanceTimersByTimeAsync(DURACAO_DA_MUDANCA);
    expect(aoMudar).toHaveBeenCalledWith(nivel);
  });
});
