import type { Expressao, FichaDePersonagem, NomeDaExpressao } from './tipos';

export const NOMES_DAS_EXPRESSOES: NomeDaExpressao[] = ['neutra', 'feliz', 'triste', 'confusa', 'surpresa'];

export const EXPRESSOES_BASE: Record<NomeDaExpressao, Expressao> = {
  neutra: {
    sobrancelhaEsquerda: { y: 0, rotacao: 0 }, sobrancelhaDireita: { y: 0, rotacao: 0 },
    escalaDosOlhos: 1, palpebra: 0, boca: 'repouso', inclinacao: 0, olhar: null, gesto: null, efeito: null,
  },
  feliz: {
    sobrancelhaEsquerda: { y: -4, rotacao: -3 }, sobrancelhaDireita: { y: -4, rotacao: 3 },
    escalaDosOlhos: 1, palpebra: 0, boca: 'sorriso', inclinacao: -3, olhar: null, gesto: null, efeito: null,
  },
  triste: {
    sobrancelhaEsquerda: { y: 2, rotacao: -13 }, sobrancelhaDireita: { y: 2, rotacao: 13 },
    escalaDosOlhos: 1, palpebra: 0.35, boca: 'tristeza', inclinacao: 4, olhar: [0, 3], gesto: null, efeito: null,
  },
  confusa: {
    sobrancelhaEsquerda: { y: 2, rotacao: 6 }, sobrancelhaDireita: { y: -8, rotacao: -8 },
    escalaDosOlhos: 1, palpebra: 0.12, boca: 'duvida', inclinacao: 7, olhar: [4, -5], gesto: 'queixo', efeito: 'duvida',
  },
  surpresa: {
    sobrancelhaEsquerda: { y: -9, rotacao: 0 }, sobrancelhaDireita: { y: -9, rotacao: 0 },
    escalaDosOlhos: 1.15, palpebra: 0, boca: 'espanto', inclinacao: 0, olhar: [0, 0], gesto: 'rosto', efeito: 'espanto',
  },
};

export function resolverExpressoes(ficha: FichaDePersonagem): Record<NomeDaExpressao, Expressao> {
  const resultado = {} as Record<NomeDaExpressao, Expressao>;
  for (const nome of NOMES_DAS_EXPRESSOES) {
    resultado[nome] = { ...EXPRESSOES_BASE[nome], ...ficha.expressoesProprias?.[nome] };
  }
  return resultado;
}
