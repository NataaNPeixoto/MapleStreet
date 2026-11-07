import { describe, expect, it } from 'vitest';
import { escolherVoz, planejarPalavras, SEGUNDOS_POR_LETRA } from './voz';

const vozes = [
  { name: 'Microsoft Maria - Portuguese (Brazil)', lang: 'pt-BR' },
  { name: 'Microsoft David - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Zira - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Ava Online (Natural) - English (United States)', lang: 'en-US' },
  { name: 'Microsoft Guy Online (Natural) - English (United States)', lang: 'en-US' },
  { name: 'Google UK English Female', lang: 'en-GB' },
];

describe('escolherVoz', () => {
  it('prefere a voz natural com o nome preferido', () => {
    expect(escolherVoz(vozes, { preferencias: ['ava'], feminina: true })?.name).toContain('Ava');
    expect(escolherVoz(vozes, { preferencias: ['guy'], feminina: false })?.name).toContain('Guy');
  });

  it('sem a preferida, escolhe uma natural do mesmo gênero', () => {
    expect(escolherVoz(vozes, { preferencias: ['jenny'], feminina: true })?.name).toContain('Ava');
    expect(escolherVoz(vozes, { preferencias: ['brian'], feminina: false })?.name).toContain('Guy');
  });

  it('não confunde "female" com "male"', () => {
    const comFemaleAntesDoDavid = [
      { name: 'Google UK English Female', lang: 'en-GB' },
      { name: 'Microsoft David - English (United States)', lang: 'en-US' },
      { name: 'Microsoft Zira - English (United States)', lang: 'en-US' },
    ];

    expect(escolherVoz(comFemaleAntesDoDavid, { preferencias: [], feminina: false })?.name).toContain('David');
  });

  it('casa a preferência só no nome da voz, com fronteira de palavra, nunca no idioma/país', () => {
    const vozesComPaisParecido = [
      { name: 'Microsoft Clara Online (Natural) - English (Canada)', lang: 'en-CA' },
      { name: 'Microsoft Guy Online (Natural) - English (United States)', lang: 'en-US' },
    ];

    expect(escolherVoz(vozesComPaisParecido, { preferencias: ['ana'], feminina: false })?.name).toContain('Guy');
  });

  it('ignora vozes que não são em inglês e devolve nulo sem nenhuma', () => {
    expect(escolherVoz([vozes[0]], { preferencias: [], feminina: true })).toBeNull();
  });
});

describe('planejarPalavras', () => {
  it('guarda a posição de cada palavra no texto', () => {
    const { palavras } = planejarPalavras("Hi! I'm Lia.", false);

    expect(palavras.map(p => [p.palavra, p.posicao])).toEqual([['Hi!', 0], ["I'm", 4], ['Lia.', 8]]);
  });

  it('dá mais tempo depois de pontuação', () => {
    const { palavras } = planejarPalavras('Hi! Hi', false);

    expect(palavras[0].inicio).toBe(0);
    expect(palavras[1].inicio).toBeCloseTo(2 * SEGUNDOS_POR_LETRA + 0.25);
  });

  it('no modo lento a fala dura mais', () => {
    expect(planejarPalavras('Good morning!', true).duracao).toBeGreaterThan(planejarPalavras('Good morning!', false).duracao);
  });

  it('texto vazio não tem palavras', () => {
    expect(planejarPalavras('   ', false)).toEqual({ palavras: [], duracao: 0 });
  });
});
