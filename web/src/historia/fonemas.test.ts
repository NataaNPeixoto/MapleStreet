import { describe, expect, it } from 'vitest';
import type { Fonema } from '../api/tipos';
import { inicioDasPalavras, linhaDosVisemas, visemaDoFonema } from './fonemas';

/** Monta fonemas a partir de pares [símbolo, duração], começando em `inicio`. */
function montar(pares: [string, number][], inicio = 0): Fonema[] {
  let tempo = inicio;
  return pares.map(([simbolo, duracao]) => {
    // Arredonda como o servidor (milissegundos) para não acumular erro de ponto flutuante.
    const fim = Math.round((tempo + duracao) * 1000) / 1000;
    const fonema = { simbolo, inicio: tempo, fim };
    tempo = fim;
    return fonema;
  });
}

/** Fonemas reais (Misaki) de "Hi! I'm Lia." com tempos parecidos com os do servidor. */
const OI_EU_SOU_A_LIA = montar([
  ['h', 0.05], ['ˈ', 0.1], ['I', 0.05], ['!', 0.2], [' ', 0.05], ['ˌ', 0.05], ['I', 0.05], ['m', 0.03],
  [' ', 0.05], ['l', 0.05], ['ˈ', 0.05], ['i', 0.08], ['ə', 0.07], ['.', 0.18],
], 0.14);

describe('visemaDoFonema', () => {
  it.each([
    ['a', 'A'], ['ɑ', 'A'], ['æ', 'A'], ['ʌ', 'A'], ['ɐ', 'A'],
    ['e', 'E'], ['ɛ', 'E'], ['ə', 'E'], ['ɪ', 'E'], ['i', 'E'], ['ɚ', 'E'], ['ɜ', 'E'], ['ᵻ', 'E'], ['ᵊ', 'E'],
    ['o', 'O'], ['ɔ', 'O'], ['ɒ', 'O'],
    ['u', 'U'], ['ʊ', 'U'], ['w', 'U'],
    ['m', 'X'], ['b', 'X'], ['p', 'X'],
    ['f', 'F'], ['v', 'F'],
  ])('vogais e consoantes marcantes: %s -> %s', (simbolo, visema) => {
    expect(visemaDoFonema(simbolo)).toBe(visema);
  });

  it.each([
    ['I', 'A'], ['W', 'A'], ['A', 'E'], ['O', 'O'], ['Y', 'O'],
  ])('ditongos do Misaki (maiúsculas): %s -> %s', (simbolo, visema) => {
    expect(visemaDoFonema(simbolo)).toBe(visema);
  });

  it.each(['l', 't', 'd', 'n', 's', 'z', 'ʃ', 'ʒ', 'θ', 'ð', 'k', 'ɡ', 'g', 'h', 'ɹ', 'j', 'ʤ', 'ʧ', 'ɾ', 'ʔ', 'ŋ', 'ɫ'])(
    'consoantes restantes: %s -> L',
    simbolo => {
      expect(visemaDoFonema(simbolo)).toBe('L');
    },
  );

  it.each(['ˈ', 'ˌ', 'ː', ' ', '.', ',', '!', '?', ';', ':', '—', '…', '"', '“', '”', '(', ')'])(
    'marcas, espaço e pontuação não mudam a boca: "%s"',
    simbolo => {
      expect(visemaDoFonema(simbolo)).toBeNull();
    },
  );

  it('letra desconhecida vira L', () => {
    expect(visemaDoFonema('x')).toBe('L');
  });
});

describe('linhaDosVisemas', () => {
  it('devolve só as mudanças, na ordem, e termina com X no fim do último fonema', () => {
    const linha = linhaDosVisemas(montar([['h', 0.1], ['ˈ', 0.1], ['I', 0.1], ['t', 0.1], ['d', 0.1]]));
    expect(linha).toEqual([
      { tempo: 0, visema: 'L' },
      { tempo: 0.2, visema: 'A' },
      { tempo: 0.3, visema: 'L' },
      { tempo: 0.5, visema: 'X' },
    ]);
  });

  it('pausas longas (espaço ou pontuação >= 0,15 s) fecham a boca; pausas curtas não', () => {
    const linha = linhaDosVisemas(montar([['l', 0.1], [' ', 0.05], ['t', 0.1], ['.', 0.2], [' ', 0.05], ['d', 0.1]]));
    expect(linha).toEqual([
      { tempo: 0, visema: 'L' },
      { tempo: 0.25, visema: 'X' },
      { tempo: 0.5, visema: 'L' },
      { tempo: 0.6, visema: 'X' },
    ]);
  });

  it('não repete X no fim quando a última pausa já fechou a boca', () => {
    const linha = linhaDosVisemas(OI_EU_SOU_A_LIA);
    expect(linha.at(-1)?.visema).toBe('X');
    expect(linha.filter((m, i) => i > 0 && linha[i - 1].visema === m.visema)).toEqual([]);
    expect(linha[0]).toEqual({ tempo: 0.14, visema: 'L' });
  });

  it('sem fonemas devolve lista vazia', () => {
    expect(linhaDosVisemas([])).toEqual([]);
  });
});

describe('inicioDasPalavras', () => {
  it('para "Hi! I\'m Lia." devolve 3 inícios', () => {
    const inicios = inicioDasPalavras(OI_EU_SOU_A_LIA);
    expect(inicios).toHaveLength(3);
    expect(inicios[0]).toBeCloseTo(0.14);
    // A palavra começa no primeiro som depois do espaço ("I"), não na marca de tonicidade "ˌ".
    expect(inicios[1]).toBeCloseTo(OI_EU_SOU_A_LIA[6].inicio);
    expect(inicios[2]).toBeCloseTo(OI_EU_SOU_A_LIA[9].inicio);
  });

  it('pontuação sem espaço não abre palavra nova', () => {
    expect(inicioDasPalavras(montar([['h', 0.1], ['I', 0.1], ['!', 0.1], ['h', 0.1]]))).toHaveLength(1);
  });

  it('sem fonemas devolve lista vazia', () => {
    expect(inicioDasPalavras([])).toEqual([]);
  });
});
