import { describe, expect, it } from 'vitest';
import type { Fonema } from '../api/tipos';
import { alinharPalavras, inicioDasPalavras, linhaDosVisemas, visemaDoFonema } from './fonemas';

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

describe('alinharPalavras', () => {
  const palavras = (texto: string) => texto.split(' ');

  it('contagens iguais: uma a uma', () => {
    expect(alinharPalavras(3, palavras("Hi! I'm Lia."))).toEqual([0, 1, 2]);
  });

  it('pula travessões e reticências soltos, que não viram som', () => {
    // Fonemas reais: "ˌI dˈOnt nˈO — mˈAbi ɐ lˈɑtˌA" (6 palavras faladas).
    expect(alinharPalavras(6, palavras('I don\'t know — maybe a latte?'))).toEqual([0, 1, 2, 4, 5, 6]);
  });

  it('número que vira duas palavras: o antes e o depois continuam no lugar', () => {
    // Fonemas reais: "wˌi ˈOpᵊn æt ˈAt θˈɜɹTi ˈɛvəɹi dˈA" (7 faladas, 6 escritas).
    expect(alinharPalavras(7, palavras('We open at 8:30 every day.'))).toEqual([0, 1, 2, 3, 3, 4, 5]);
  });

  it('vários números: o trecho do meio é distribuído sem passar das pontas', () => {
    // Fonemas reais: "ˌɪt kˈɔsts fˈIv dˈɑləɹ, ɔɹ θɹˈi pˈYnt fˈIv zˈɪɹO jˈʊɹOz" (10 faladas, 6 escritas).
    const alinhadas = alinharPalavras(10, palavras('It costs $5, or 3.50 euros.'));
    expect(alinhadas).toHaveLength(10);
    expect(alinhadas.slice(0, 2)).toEqual([0, 1]);
    expect(alinhadas.at(-1)).toBe(5);
    expect(alinhadas.slice(2, 9).every(indice => indice >= 2 && indice <= 4)).toBe(true);
    expect(alinhadas).toEqual([...alinhadas].sort((a, b) => a - b));
  });

  it('diferença sem número: distribui na proporção, do começo ao fim', () => {
    const alinhadas = alinharPalavras(2, palavras('one two three four'));
    expect(alinhadas).toEqual([0, 2]);
  });

  it('sem palavras faladas ou escritas devolve lista vazia', () => {
    expect(alinharPalavras(0, ['Hi'])).toEqual([]);
    expect(alinharPalavras(2, ['—'])).toEqual([]);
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
