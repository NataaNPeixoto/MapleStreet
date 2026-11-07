import { describe, expect, it } from 'vitest';
import { montarMarcacaoDoPersonagem } from '../marcacao';
import { ELENCO, obterFicha } from './index';

describe('fichas do elenco', () => {
  it('tem os seis personagens fixos com os mesmos códigos do banco', () => {
    expect(ELENCO.map(ficha => ficha.codigo)).toEqual(['lia', 'oliver', 'grace', 'theo', 'priya', 'marcus']);
  });

  it('gera marcação completa para cada personagem', () => {
    for (const ficha of ELENCO) {
      const marcacao = montarMarcacaoDoPersonagem(ficha, ficha.codigo);

      expect(marcacao, ficha.codigo).not.toContain('undefined');
      expect(marcacao, ficha.codigo).not.toContain('${');
    }
  });

  it('guarda as particularidades de cada personagem', () => {
    expect(obterFicha('theo')?.escala).toBe(0.84);
    expect(obterFicha('grace')?.bracos.mangaLonga).toBe(true);
    expect(obterFicha('oliver')?.expressoesProprias?.neutra?.boca).toBe('sorrisoTorto');
    expect(obterFicha('ninguem')).toBeUndefined();
  });
});
