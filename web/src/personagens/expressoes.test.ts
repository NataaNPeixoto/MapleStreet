import { describe, expect, it } from 'vitest';
import { EXPRESSOES_BASE, NOMES_DAS_EXPRESSOES, resolverExpressoes } from './expressoes';
import type { FichaDePersonagem } from './tipos';

const fichaDeTeste = (extra: Partial<FichaDePersonagem> = {}): FichaDePersonagem => ({
  codigo: 'teste',
  nome: 'Teste',
  pele: { base: '#000', palpebra: '#000', orelha: '#000', pescoco: '#000', nariz: '#000', bochecha: '#000', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#000', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#000' },
  camadas: { pernas: '', tronco: '' },
  ...extra,
});

describe('resolverExpressoes', () => {
  it('devolve as cinco expressões base quando a ficha não sobrescreve nada', () => {
    const expressoes = resolverExpressoes(fichaDeTeste());

    expect(Object.keys(expressoes)).toEqual(NOMES_DAS_EXPRESSOES);
    expect(expressoes.feliz).toEqual(EXPRESSOES_BASE.feliz);
  });

  it('mescla só os campos que a ficha sobrescreve', () => {
    const ficha = fichaDeTeste({ expressoesProprias: { neutra: { palpebra: 0.3, boca: 'sorrisoTorto' } } });

    const neutra = resolverExpressoes(ficha).neutra;

    expect(neutra.palpebra).toBe(0.3);
    expect(neutra.boca).toBe('sorrisoTorto');
    expect(neutra.inclinacao).toBe(EXPRESSOES_BASE.neutra.inclinacao);
  });

  it('não altera as expressões base', () => {
    resolverExpressoes(fichaDeTeste({ expressoesProprias: { neutra: { boca: 'sorrisoTorto' } } }));

    expect(EXPRESSOES_BASE.neutra.boca).toBe('repouso');
  });

  it('confusa leva a mão ao queixo e surpresa leva as mãos ao rosto', () => {
    expect(EXPRESSOES_BASE.confusa.gesto).toBe('queixo');
    expect(EXPRESSOES_BASE.surpresa.gesto).toBe('rosto');
  });
});
