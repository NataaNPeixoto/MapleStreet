import { describe, expect, it } from 'vitest';
import type { Historia, Inicio } from '../api/tipos';
import {
  aplicarProtagonista, apresentacaoDoProtagonista, CODIGOS_DOS_PROTAGONISTAS, ehProtagonista, LIA, NOAH, protagonistaDaHistoria, protagonistaDoInicio,
  protagonistasDoInicio, textosDoProtagonista,
} from './protagonista';

describe('textosDoProtagonista', () => {
  it('dá nome, artigo e pronomes da Lia no feminino', () => {
    const lia = textosDoProtagonista(LIA);
    expect(lia).toMatchObject({ codigo: 'lia', nome: 'Lia', genero: 'feminino', o: 'a', ele: 'ela', dele: 'dela' });
    expect(lia.oNome).toBe('a Lia');
    expect(lia.ONome).toBe('A Lia');
    expect(lia.doNome).toBe('da Lia');
    expect(lia.comNome).toBe('com a Lia');
    expect(lia.Ele).toBe('Ela');
    expect([lia.novo, lia.recemChegado, lia.bemVindo]).toEqual(['nova', 'recém-chegada', 'bem-vinda']);
  });

  it('dá nome, artigo e pronomes do Noah no masculino', () => {
    const noah = textosDoProtagonista(NOAH);
    expect(noah).toMatchObject({ codigo: 'noah', nome: 'Noah', genero: 'masculino', o: 'o', ele: 'ele', dele: 'dele' });
    expect([noah.oNome, noah.ONome, noah.doNome, noah.comNome, noah.Ele]).toEqual(['o Noah', 'O Noah', 'do Noah', 'com o Noah', 'Ele']);
    expect([noah.novo, noah.recemChegado, noah.bemVindo]).toEqual(['novo', 'recém-chegado', 'bem-vindo']);
  });

  it('usa o nome que a API manda e, sem protagonista, fica com a Lia (o padrão)', () => {
    expect(textosDoProtagonista({ codigo: 'noah', nome: 'Noah W.' }).oNome).toBe('o Noah W.');
    expect(textosDoProtagonista(undefined).oNome).toBe('a Lia');
    expect(textosDoProtagonista(null).genero).toBe('feminino');
  });
});

describe('aplicarProtagonista', () => {
  it('troca as marcas do texto pelo protagonista, com artigo e pronome', () => {
    const texto = 'A Ava e {o protagonista} negociam o prazo. {O protagonista} acabou de chegar; {ele} trouxe café, {Ele} sorri.';
    expect(aplicarProtagonista(texto, NOAH)).toBe('A Ava e o Noah negociam o prazo. O Noah acabou de chegar; ele trouxe café, Ele sorri.');
    expect(aplicarProtagonista(texto, LIA)).toBe('A Ava e a Lia negociam o prazo. A Lia acabou de chegar; ela trouxe café, Ela sorri.');
  });

  it('com o nome só ({nome}) e o gênero ({novo}, {recém-chegado}, {bem-vindo})', () => {
    expect(aplicarProtagonista('{nome}, {recém-chegado} e {bem-vindo}: vizinho {novo}', NOAH)).toBe('Noah, recém-chegado e bem-vindo: vizinho novo');
    expect(aplicarProtagonista('{nome}, {recém-chegado} e {bem-vindo}: vizinha {novo}', LIA)).toBe('Lia, recém-chegada e bem-vinda: vizinha nova');
  });

  it('com "do" e "com" ({do protagonista}, {com o protagonista})', () => {
    expect(aplicarProtagonista('a xícara {do protagonista}, {com o protagonista}', LIA)).toBe('a xícara da Lia, com a Lia');
    expect(aplicarProtagonista('a xícara {do protagonista}, {com o protagonista}', NOAH)).toBe('a xícara do Noah, com o Noah');
  });

  it('deixa o texto sem marcas (ou com uma marca desconhecida) como está', () => {
    expect(aplicarProtagonista('{desconhecida}', NOAH)).toBe('{desconhecida}');
    expect(aplicarProtagonista('O Marcus já passou o café.', NOAH)).toBe('O Marcus já passou o café.');
  });
});

describe('apresentacaoDoProtagonista', () => {
  it('tem uma frase para cada protagonista e uma padrão, com o gênero certo, para um novo', () => {
    expect(apresentacaoDoProtagonista(LIA)).toContain('ecobag');
    expect(apresentacaoDoProtagonista(NOAH)).toContain('chaves da casa nova');
    expect(apresentacaoDoProtagonista({ codigo: 'mia', nome: 'Mia' })).toBe('A Mia acabou de chegar à Maple Street.');
  });
});

describe('quem é protagonista', () => {
  it('conhece a Lia e o Noah', () => {
    expect(CODIGOS_DOS_PROTAGONISTAS).toEqual(['lia', 'noah']);
    expect(ehProtagonista('noah')).toBe(true);
    expect(ehProtagonista('lia')).toBe(true);
    expect(ehProtagonista('marcus')).toBe(false);
  });

  it('o protagonista do início é o da conta; numa resposta antiga, a Lia', () => {
    const inicio = { usuario: { nome: 'natan', protagonista: NOAH, escolheuProtagonista: true }, protagonistas: [LIA, NOAH] } as Inicio;
    expect(protagonistaDoInicio(inicio)).toEqual(NOAH);
    expect(protagonistaDoInicio({ usuario: { nome: 'natan' } } as Inicio)).toEqual(LIA);
    expect(protagonistasDoInicio(inicio)).toEqual([LIA, NOAH]);
    expect(protagonistasDoInicio({ usuario: { nome: 'natan' } } as Inicio)).toEqual([LIA, NOAH]);
  });

  it('o protagonista da história vem de historia.protagonista; sem ele, do elenco marcado; senão, a Lia', () => {
    const base = { personagens: [{ codigo: 'noah', nome: 'Noah', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }] };
    expect(protagonistaDaHistoria({ ...base, protagonista: NOAH } as Historia)).toEqual(NOAH);
    expect(protagonistaDaHistoria(base as Historia)).toEqual(NOAH);
    expect(protagonistaDaHistoria({ personagens: [] } as unknown as Historia)).toEqual(LIA);
  });
});
