import { describe, expect, it } from 'vitest';
import { montarMarcacaoDoPersonagem } from './marcacao';
import type { FichaDePersonagem } from './tipos';

const ficha: FichaDePersonagem = {
  codigo: 'teste',
  nome: 'Teste',
  pele: { base: '#F3C29C', palpebra: '#E8AF86', orelha: '#EDB48C', pescoco: '#E3A982', nariz: '#D9946E', bochecha: '#F29A8A', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#3B2219', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#F3B947' },
  camadas: { pernas: '<rect data-camada="pernas"/>', tronco: '<path data-camada="tronco"/>' },
};

describe('montarMarcacaoDoPersonagem', () => {
  it('usa o prefixo nos recortes dos olhos', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'lia');

    expect(marcacao).toContain('id="lia-recorte-olho-esquerdo"');
    expect(marcacao).toContain('clip-path="url(#lia-recorte-olho-direito)"');
    expect(montarMarcacaoDoPersonagem(ficha, 'marcus')).not.toContain('lia-recorte');
  });

  it('inclui todas as formas de boca e visemas', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    for (const forma of ['repouso', 'sorrisoTorto', 'sorriso', 'tristeza', 'duvida', 'espanto',
      'visema-X', 'visema-A', 'visema-E', 'visema-O', 'visema-U', 'visema-F', 'visema-L']) {
      expect(marcacao).toContain(`data-boca="${forma}"`);
    }
  });

  it('inclui as peças animadas', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    for (const parte of ['corpo', 'tronco-superior', 'cabeca', 'olho-esquerdo', 'olho-direito', 'sobrancelha-esquerda',
      'sobrancelha-direita', 'braco-esquerdo', 'antebraco-esquerdo', 'braco-direito', 'antebraco-direito', 'dedo',
      'efeito-duvida', 'efeito-espanto', 'confete', 'sombra']) {
      expect(marcacao).toContain(`data-parte="${parte}"`);
    }
  });

  it('inclui as camadas da ficha', () => {
    const marcacao = montarMarcacaoDoPersonagem(ficha, 'p');

    expect(marcacao).toContain('data-camada="pernas"');
    expect(marcacao).toContain('data-camada="tronco"');
  });

  it('aplica a escala da ficha a partir do chão', () => {
    expect(montarMarcacaoDoPersonagem(ficha, 'p')).toContain('scale(1)');
    expect(montarMarcacaoDoPersonagem({ ...ficha, escala: 0.84 }, 'p')).toContain('scale(0.84)');
  });

  it('com manga longa pinta o antebraço com a manga e desenha o punho', () => {
    const longa = montarMarcacaoDoPersonagem({ ...ficha, bracos: { ...ficha.bracos, manga: '#A98BCB', mangaLonga: true, punho: '#9A7BBE' } }, 'p');

    expect(longa).toContain('fill="#9A7BBE"');
    expect(montarMarcacaoDoPersonagem(ficha, 'p')).not.toContain('fill="#9A7BBE"');
  });
});
