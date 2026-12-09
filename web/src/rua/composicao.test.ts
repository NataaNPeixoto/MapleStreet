import { describe, expect, it } from 'vitest';
import { comporRua, MARGEM, objetosDaFrente, ordemDaRua, VAO } from './composicao';
import { falaDoMorador, moradoresDaRua } from './moradores';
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
