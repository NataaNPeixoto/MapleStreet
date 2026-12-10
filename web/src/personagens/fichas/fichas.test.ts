import { describe, expect, it } from 'vitest';
import { montarMarcacaoDoPersonagem } from '../marcacao';
import { ELENCO, obterFicha } from './index';

describe('fichas do elenco', () => {
  it('tem os dois protagonistas, os personagens fixos, os figurantes e o elenco exclusivo do B1 e do B2 com os mesmos códigos do banco', () => {
    expect(ELENCO.map(ficha => ficha.codigo)).toEqual([
      'lia', 'noah', 'oliver', 'grace', 'theo', 'priya', 'marcus', 'garcom', 'farmaceutico', 'colega', 'chefe', 'caixa', 'bilheteiro',
      'recepcionista', 'entrevistador', 'enfermeira', 'proprietario', 'editora', 'presidente', 'gerente', 'programadora',
      'hospede', 'assistente', 'medico', 'inquilino', 'estagiario', 'moradora', 'socia', 'cinefila',
    ]);
  });

  it('dá nome e paleta próprios a cada personagem', () => {
    expect(new Set(ELENCO.map(ficha => ficha.nome)).size).toBe(ELENCO.length);
    expect(new Set(ELENCO.map(ficha => ficha.pele.base)).size).toBe(ELENCO.length);
    expect(new Set(ELENCO.map(ficha => ficha.bracos.manga)).size).toBe(ELENCO.length);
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
    expect(obterFicha('garcom')?.nome).toBe('Ben');
    expect(obterFicha('farmaceutico')?.nome).toBe('Mr. Lee');
    expect(obterFicha('colega')?.nome).toBe('Maya');
    expect(obterFicha('chefe')?.nome).toBe('Mrs. Carter');
    expect(obterFicha('caixa')?.nome).toBe('Rosa');
    expect(obterFicha('bilheteiro')?.nome).toBe('Frank');
    expect(obterFicha('bilheteiro')?.camadas.sobreRosto).toBeDefined();
    expect(obterFicha('farmaceutico')?.camadas.sobreRosto).toBeDefined();
    expect(obterFicha('chefe')?.camadas.sobreRosto).toBeDefined();
    expect(obterFicha('colega')?.camadas.brincos).toBeDefined();
    expect(obterFicha('recepcionista')?.nome).toBe('Sofia');
    expect(obterFicha('entrevistador')?.nome).toBe('Mr. Hayes');
    expect(obterFicha('entrevistador')?.camadas.sobreRosto).toContain('circle');
    expect(obterFicha('enfermeira')?.nome).toBe('Dana');
    expect(obterFicha('proprietario')?.nome).toBe('Mr. Russo');
    expect(obterFicha('proprietario')?.expressoesProprias?.neutra?.boca).toBe('sorrisoTorto');
    expect(obterFicha('editora')?.nome).toBe('Nora');
    expect(obterFicha('editora')?.camadas.sobreRosto).toBeDefined();
    expect(obterFicha('presidente')?.nome).toBe('Mr. Okafor');
    expect(obterFicha('presidente')?.camadas.sobRosto).toBeDefined();
    expect(obterFicha('gerente')?.nome).toBe('Kenji');
    expect(obterFicha('programadora')?.nome).toBe('Ruby');
    expect(obterFicha('programadora')?.camadas.brincos).toBeDefined();
    expect(obterFicha('hospede')?.nome).toBe('Walter');
    expect(obterFicha('assistente')?.nome).toBe('Chloe');
    expect(obterFicha('medico')?.nome).toBe('Dr. Bennett');
    expect(obterFicha('medico')?.camadas.sobRosto).toBeDefined();
    expect(obterFicha('inquilino')?.nome).toBe('Leo');
    expect(obterFicha('inquilino')?.camadas.costas).toBeDefined();
    expect(obterFicha('estagiario')?.nome).toBe('Sam');
    expect(obterFicha('moradora')?.nome).toBe('Mrs. Kim');
    expect(obterFicha('moradora')?.camadas.sobreRosto).toBeDefined();
    expect(obterFicha('socia')?.nome).toBe('Ava');
    expect(obterFicha('cinefila')?.nome).toBe('Zoe');
    expect(obterFicha('ninguem')).toBeUndefined();
  });

  it('dá ao Noah um visual próprio, longe da Lia: mochila com planta nas costas, alças e chaveiro da casa nova no peito', () => {
    const noah = obterFicha('noah')!;
    const lia = obterFicha('lia')!;
    expect(noah.nome).toBe('Noah');
    expect(noah.escala ?? 1).toBe(lia.escala ?? 1);
    expect(noah.bracos.mangaLonga).toBe(true);
    expect(noah.camadas.costas).toContain('ellipse');
    expect(noah.camadas.frenteDoTronco).toContain('#2E3A4A');
    expect(noah.camadas.cabeloFrontal).not.toBe(lia.camadas.cabeloFrontal);
    expect(noah.expressoesProprias?.neutra?.boca).toBe('sorrisoTorto');
  });
});
