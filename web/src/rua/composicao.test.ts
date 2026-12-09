import { describe, expect, it } from 'vitest';
import { montarFundos } from './cena';
import { comporRua, estiloDoNivel, MARGEM, objetosDaFrente, ordemDaRua, VAO } from './composicao';
import { falaDoMorador, LARGURA_DO_MORADOR, moradoresDaRua } from './moradores';
import { predioDoTema, predioObra, temPredioProprio } from './predios';

const SEIS = ['cafe', 'restaurante', 'saude', 'trabalho', 'mercado', 'estacao'];

describe('composição da rua', () => {
  it('casas nas pontas, lojas de duas em duas e a obra antes das últimas casas', () => {
    expect(ordemDaRua(['cafe', 'restaurante', 'saude', 'trabalho'], true).map(l => l.tipo))
      .toEqual(['casa', 'casa', 'tema', 'tema', 'casa', 'tema', 'tema', 'obra', 'casa', 'casa']);
    expect(ordemDaRua(['cafe'], false).map(l => l.id)).toEqual(['casa-0', 'casa-1', 'cafe', 'casa-2', 'casa-3']);
  });

  it('com os seis lugares do A2, mercado e estação ficam juntos no fim, antes da obra', () => {
    expect(ordemDaRua(SEIS, true).map(l => l.id)).toEqual([
      'casa-0', 'casa-1', 'cafe', 'restaurante', 'casa-2', 'saude', 'trabalho', 'casa-3', 'mercado', 'estacao', 'obra', 'casa-4', 'casa-5',
    ]);
  });

  it('mercado e estação têm fachada própria: caixotes de frutas no mercado, relógio e placa de trem na estação', () => {
    expect(temPredioProprio('mercado')).toBe(true);
    expect(temPredioProprio('estacao')).toBe(true);
    expect(predioDoTema('mercado').base).toContain('Fresh Market');
    expect(predioDoTema('mercado').base).toContain('class="caixote"');
    expect(predioDoTema('estacao').base).toContain('STATION');
    expect(predioDoTema('estacao').base).toContain('class="relogio"');
    expect(predioDoTema('estacao').base).toContain('class="placa-trem"');
  });

  it('postes entre mercado e estação e entre a estação e a obra', () => {
    const rua = comporRua(SEIS, 'B1');
    const [mercado, estacao, obra] = ['mercado', 'estacao', 'obra'].map(id => rua.lugares.find(l => l.id === id)!);
    const postes = objetosDaFrente(rua).filter(o => o.tipo === 'poste').map(o => o.x + 30);
    expect(postes.some(x => x > mercado.x + mercado.w && x < estacao.x)).toBe(true);
    expect(postes.some(x => x > estacao.x + estacao.w && x < obra.x)).toBe(true);
  });

  it('posiciona cada lugar depois do anterior e calcula a largura total', () => {
    const rua = comporRua(['cafe', 'restaurante'], null);
    expect(rua.lugares[0].x).toBe(MARGEM);
    for (let i = 1; i < rua.lugares.length; i++) {
      expect(rua.lugares[i].x).toBe(rua.lugares[i - 1].x + rua.lugares[i - 1].w + VAO);
    }
    const ultimo = rua.lugares.at(-1)!;
    expect(rua.largura).toBe(ultimo.x + ultimo.w + MARGEM);
  });

  it('tema desconhecido cai na loja genérica; a obra leva o código do nível', () => {
    expect(temPredioProprio('aeroporto')).toBe(false);
    expect(temPredioProprio('toString')).toBe(false);
    expect(predioDoTema('aeroporto').base).not.toContain('<text');
    expect(predioDoTema('cafe').base).toContain('Maple Café');
    expect(predioObra('B1').base).toContain('>B1<');
    expect(predioObra('<x>').base).not.toContain('<x>');
  });

  it('nenhum texto das fachadas é menor que 20 unidades (legível na escala da rua)', () => {
    for (const codigo of [...SEIS, 'outro']) {
      const tamanhos = [...predioDoTema(codigo).base.matchAll(/font-size="([\d.]+)"/g)].map(m => Number(m[1]));
      for (const tamanho of tamanhos) expect(tamanho).toBeGreaterThanOrEqual(20);
    }
  });

  it('postes entre as lojas, a placa no começo, árvore e banco diante das casas do meio', () => {
    const objetos = objetosDaFrente(comporRua(['cafe', 'restaurante', 'saude', 'trabalho'], 'B1'));
    expect(objetos.filter(o => o.tipo === 'placa')).toHaveLength(1);
    expect(objetos.filter(o => o.tipo === 'poste').length).toBeGreaterThanOrEqual(3);
    expect(objetos.filter(o => o.tipo === 'arvore')).toHaveLength(1);
  });
});

describe('moradores', () => {
  const rua = comporRua(['cafe', 'restaurante', 'saude', 'trabalho'], 'B1');

  it('o figurante de cada tema fica diante da loja; a protagonista Lia não vai para a calçada', () => {
    const moradores = moradoresDaRua(rua, { cafe: ['lia', 'marcus'], restaurante: ['lia', 'garcom'], saude: ['lia'], trabalho: ['lia', 'colega', 'chefe'] });
    const codigos = moradores.map(m => m.codigo);
    expect(codigos).toEqual(expect.arrayContaining(['marcus', 'garcom', 'chefe', 'oliver', 'grace', 'theo']));
    expect(codigos).not.toContain('lia');
    expect(new Set(codigos).size).toBe(codigos.length);
    const cafe = rua.lugares.find(l => l.id === 'cafe')!;
    const marcus = moradores.find(m => m.codigo === 'marcus')!;
    expect(marcus.x).toBeGreaterThanOrEqual(cafe.x - 70);
    expect(marcus.x).toBeLessThan(cafe.x + cafe.w);
  });

  it('a caixa fica diante do mercado e o bilheteiro diante da estação, cada um com o próprio cumprimento', () => {
    const seis = comporRua(SEIS, 'B1');
    const moradores = moradoresDaRua(seis, { mercado: ['lia', 'grace', 'caixa'], estacao: ['lia', 'theo', 'bilheteiro'] });
    for (const [codigo, lugar] of [['caixa', 'mercado'], ['bilheteiro', 'estacao']]) {
      const loja = seis.lugares.find(l => l.id === lugar)!;
      const morador = moradores.find(m => m.codigo === codigo)!;
      expect(morador.x).toBeGreaterThanOrEqual(loja.x - 70);
      expect(morador.x).toBeLessThan(loja.x + loja.w);
    }
    expect(falaDoMorador('caixa', 'manha')).not.toBe(falaDoMorador('alguem', 'manha'));
    expect(falaDoMorador('bilheteiro', 'noite')).not.toBe(falaDoMorador('alguem', 'noite'));
  });

  it('personagem fora do kit é ignorado; sem obra, o Theo não aparece', () => {
    const semObra = comporRua(['cafe'], null);
    const codigos = moradoresDaRua(semObra, { cafe: ['desconhecido'] }).map(m => m.codigo);
    expect(codigos).not.toContain('desconhecido');
    expect(codigos).not.toContain('theo');
  });

  it('o cumprimento muda com a hora', () => {
    expect(falaDoMorador('oliver', 'manha')).toBe('Morning!');
    expect(falaDoMorador('oliver', 'noite')).toBe('Good night!');
    expect(falaDoMorador('alguem', 'tarde')).toBe('Hello!');
  });
});

describe('rosto dos avatares', () => {
  it('o recorte acompanha a escala do personagem (o Theo é menor e não pode sair sem rosto)', async () => {
    const { recorteDoRosto } = await import('../telas/avatares');
    expect(recorteDoRosto()).toBe('95 40 170 170');
    expect(recorteDoRosto(0.84)).toBe('108.6 121.9 142.8 142.8');
  });
});

describe('Maple Avenue (B1)', () => {
  const QUATRO = ['hotel', 'entrevista', 'consulta', 'apartamento'];
  const avenida = comporRua(QUATRO, { estado: 'obra', codigo: 'B2', bairro: 'Maple Heights' }, 'avenida');

  it('as quatro fachadas têm desenho próprio: marquise e porteiro no hotel, agência de vidro, clínica fosca, FOR RENT e escadinha', () => {
    for (const codigo of QUATRO) expect(temPredioProprio(codigo), codigo).toBe(true);
    expect(predioDoTema('hotel').base).toContain('AVENUE HOTEL');
    expect(predioDoTema('hotel').base).toContain('class="porteiro"');
    expect(predioDoTema('hotel').base).toContain('class="bandeira"');
    expect(predioDoTema('entrevista').base).toContain('avenue creative');
    expect(predioDoTema('consulta').base).toContain('CLINIC');
    expect(predioDoTema('consulta').base).toContain('url(#ms-fosco)');
    expect(predioDoTema('apartamento').base).toContain('RENT');
    expect(predioDoTema('apartamento').base).toContain('class="porta"');
  });

  it('as fachadas da avenida também respeitam as 20 unidades de letra e abrem a porta (vão e claridade)', () => {
    for (const codigo of QUATRO) {
      const { base } = predioDoTema(codigo);
      for (const m of base.matchAll(/font-size="([\d.]+)"/g)) expect(Number(m[1]), codigo).toBeGreaterThanOrEqual(20);
      expect(base, codigo).toContain('class="claridade"');
    }
  });

  it('a avenida usa sobrados de tijolo nas casas e guarda o estilo e o lote do fim', () => {
    expect(avenida.estilo).toBe('avenida');
    expect(avenida.lote).toEqual({ estado: 'obra', codigo: 'B2', bairro: 'Maple Heights' });
    const casa = avenida.lugares.find(l => l.tipo === 'casa')!;
    expect(casa.desenho.base).toContain('url(#ms-tijolos)');
    expect(comporRua(QUATRO, null).lugares.find(l => l.tipo === 'casa')!.desenho.base).not.toContain('url(#ms-tijolos)');
    expect(avenida.lugares.find(l => l.id === 'obra')!.desenho.base).toContain('>B2<');
  });

  it('o lote aberto vira o portal do bairro com o caminhão de mudança; a esquina, o portal sem caminhão', () => {
    const aberto = comporRua(['cafe'], { estado: 'aberto', codigo: 'B1', bairro: 'Maple Avenue' }).lugares.find(l => l.id === 'obra')!;
    expect(aberto.desenho.base).toContain('MAPLE AVENUE');
    expect(aberto.desenho.base).toContain('class="caminhao"');
    expect(aberto.desenho.base).not.toContain('EM BREVE');
    const esquina = comporRua(['cafe'], { estado: 'esquina', codigo: 'B1', bairro: 'Maple Avenue' }).lugares.find(l => l.id === 'obra')!;
    expect(esquina.desenho.base).toContain('MAPLE AVENUE');
    expect(esquina.desenho.base).not.toContain('class="caminhao"');
    expect(comporRua(['cafe'], { estado: 'aberto', codigo: '<x>', bairro: '<b>' }).lugares.at(-3)!.desenho.base).not.toContain('<b>');
  });

  it('na calçada da avenida, árvores verdes e banca de jornal no lugar das árvores de outono e dos bancos', () => {
    const tipos = objetosDaFrente(avenida).map(o => o.tipo);
    expect(tipos).toContain('arvoreVerde');
    expect(tipos).toContain('banca');
    expect(tipos).not.toContain('arvore');
    expect(tipos).not.toContain('banco');
  });

  it('cada loja mostra só o próprio elenco, parado diante da fachada: ninguém de outro lugar nem vizinho do A2', () => {
    const elenco = {
      hotel: ['lia', 'hospede', 'recepcionista'], entrevista: ['lia', 'assistente', 'entrevistador'],
      consulta: ['lia', 'medico', 'enfermeira'], apartamento: ['lia', 'inquilino', 'proprietario'],
    };
    conferirElencoNaFachada(avenida, elenco);
  });
});

describe('Maple Heights (B2)', () => {
  const QUATRO = ['jornal', 'assembleia', 'escritorio', 'cineclube'];
  const heights = comporRua(QUATRO, { estado: 'obra', codigo: 'C1', bairro: 'Maple Park' }, 'heights');

  it('o estilo vem do nível: A2 a rua, B1 a avenida, B2 a Heights', () => {
    expect([estiloDoNivel('A2'), estiloDoNivel('B1'), estiloDoNivel('B2'), estiloDoNivel('C1')]).toEqual(['rua', 'avenida', 'heights', 'rua']);
  });

  it('as quatro fachadas têm desenho próprio: letreiro da Gazette, salão da associação, prédio de vidro e marquise de letras', () => {
    for (const codigo of QUATRO) expect(temPredioProprio(codigo), codigo).toBe(true);
    expect(predioDoTema('jornal').base).toContain('Gazette');
    expect(predioDoTema('jornal').base).toContain('HEIGHTS');
    expect(predioDoTema('assembleia').base).toContain("RESIDENTS' HALL");
    expect(predioDoTema('assembleia').base).toContain('class="quadro-avisos"');
    expect(predioDoTema('escritorio').base).toContain('HEIGHTS HUB');
    expect(predioDoTema('escritorio').topo).toBeLessThan(predioDoTema('consulta').topo);
    expect(predioDoTema('cineclube').base).toContain('THE LETTER');
    expect(predioDoTema('cineclube').base).toContain('class="placa-cine"');
    expect(predioDoTema('cineclube').luz).toContain('class="lampadas"');
  });

  it('as fachadas da Heights respeitam as 20 unidades de letra e abrem a porta (vão e claridade)', () => {
    for (const codigo of QUATRO) {
      const { base, luz } = predioDoTema(codigo);
      for (const m of `${base}${luz}`.matchAll(/font-size="([\d.]+)"/g)) expect(Number(m[1]), codigo).toBeGreaterThanOrEqual(20);
      expect(base, codigo).toContain('class="claridade"');
      expect(base, codigo).toMatch(/class="porta(-desliza e)?"/);
    }
  });

  it('a Heights usa casas modernas, guarda o lote do C1 em obra e tem torres e a vista da baía no fundo', () => {
    expect(heights.estilo).toBe('heights');
    const casa = heights.lugares.find(l => l.tipo === 'casa')!;
    expect(casa.desenho.base).not.toContain('url(#ms-tijolos)');
    expect(casa.desenho.base).not.toContain('url(#ms-ripas)');
    const obra = heights.lugares.find(l => l.id === 'obra')!.desenho.base;
    expect(obra).toContain('EM BREVE');
    expect(obra).toContain('>C1<');
    const fundos = montarFundos(1200, 'heights');
    expect(fundos.distante).toContain('class="agua"');
    expect(fundos.distante).toContain('class="cidade-baixa"');
    expect(montarFundos(1200, 'avenida').distante).not.toContain('class="agua"');
  });

  it('na calçada da Heights, árvores novas em canteiros e bicicletários', () => {
    const tipos = objetosDaFrente(heights).map(o => o.tipo);
    expect(tipos).toContain('arvoreNova');
    expect(tipos).toContain('bicicletario');
    for (const tipo of ['arvore', 'banco', 'arvoreVerde', 'banca']) expect(tipos).not.toContain(tipo);
  });

  it('o protagonista da conta fica diante da primeira casa (a casa nova), em qualquer bairro; o outro não aparece', () => {
    for (const estilo of ['rua', 'avenida', 'heights'] as const) {
      const bairro = comporRua(['cafe', 'restaurante'], 'B1', estilo);
      const moradores = moradoresDaRua(bairro, { cafe: ['noah', 'marcus'], restaurante: ['noah', 'lia', 'garcom'] }, 'noah');
      const casa = bairro.lugares.find(l => l.id === 'casa-0')!;
      const noah = moradores.filter(m => m.codigo === 'noah');
      expect(noah, estilo).toHaveLength(1);
      const centro = noah[0].x + LARGURA_DO_MORADOR / 2;
      expect(centro).toBeGreaterThan(casa.x);
      expect(centro).toBeLessThan(casa.x + casa.w);
      expect(moradores.map(m => m.codigo)).not.toContain('lia');
    }
    expect(falaDoMorador('noah', 'manha')).not.toBe(falaDoMorador('alguem', 'manha'));
  });

  it('sem o protagonista (a apresentação), ninguém fica diante da primeira casa', () => {
    const moradores = moradoresDaRua(comporRua(['cafe'], 'B1'), { cafe: ['noah', 'marcus'] });
    expect(moradores.map(m => m.codigo)).not.toContain('noah');
  });

  it('cada fachada da Heights fica com o próprio elenco, parado, sem vizinhos de outro lugar', () => {
    const elenco = {
      jornal: ['lia', 'estagiario', 'editora'], assembleia: ['lia', 'moradora', 'presidente'],
      escritorio: ['lia', 'socia', 'gerente'], cineclube: ['lia', 'cinefila', 'programadora'],
    };
    conferirElencoNaFachada(heights, elenco);
  });
});

/**
 * Na Avenue e na Heights (ADR 020): na rua só aparecem os personagens dos lugares (sem a Lia), cada um diante da
 * própria fachada (inteiro dentro dela), dois por loja, e cada um com o próprio cumprimento.
 */
function conferirElencoNaFachada(rua: ReturnType<typeof comporRua>, elenco: Record<string, string[]>): void {
  const moradores = moradoresDaRua(rua, elenco);
  expect([...moradores.map(m => m.codigo)].sort()).toEqual(Object.values(elenco).flat().filter(c => c !== 'lia').sort());
  for (const [lugar, participantes] of Object.entries(elenco)) {
    const loja = rua.lugares.find(l => l.id === lugar)!;
    const daLoja = moradores.filter(m => participantes.includes(m.codigo));
    expect(daLoja, lugar).toHaveLength(2);
    for (const morador of daLoja) {
      const centro = morador.x + LARGURA_DO_MORADOR / 2;
      expect(centro, morador.codigo).toBeGreaterThan(loja.x);
      expect(centro, morador.codigo).toBeLessThan(loja.x + loja.w);
      expect(falaDoMorador(morador.codigo, 'manha')).not.toBe(falaDoMorador('alguem', 'manha'));
    }
  }
}
