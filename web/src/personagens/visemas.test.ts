import { describe, expect, it } from 'vitest';
import { sequenciaDeVisemas, visemaDaLetra } from './visemas';

describe('visemaDaLetra', () => {
  it('mapeia vogais, labiais e labiodentais', () => {
    expect(visemaDaLetra('a')).toBe('A');
    expect(visemaDaLetra('E')).toBe('E');
    expect(visemaDaLetra('o')).toBe('O');
    expect(visemaDaLetra('w')).toBe('U');
    expect(visemaDaLetra('m')).toBe('X');
    expect(visemaDaLetra('v')).toBe('F');
  });

  it('usa a boca semiaberta para as demais letras', () => {
    expect(visemaDaLetra('t')).toBe('L');
  });
});

describe('sequenciaDeVisemas', () => {
  it('marca o início de cada formato e fecha a boca no fim', () => {
    expect(sequenciaDeVisemas('Hi', 100)).toEqual([
      { visema: 'L', tempo: 0 },
      { visema: 'A', tempo: 100 },
      { visema: 'X', tempo: 200 },
    ]);
  });

  it('junta letras seguidas com o mesmo formato', () => {
    expect(sequenciaDeVisemas('boom', 100)).toEqual([
      { visema: 'X', tempo: 0 },
      { visema: 'O', tempo: 100 },
      { visema: 'X', tempo: 300 },
      { visema: 'X', tempo: 400 },
    ]);
  });

  it('ignora pontuação e apóstrofo', () => {
    expect(sequenciaDeVisemas("I'm!", 100)).toEqual([
      { visema: 'A', tempo: 0 },
      { visema: 'X', tempo: 100 },
      { visema: 'X', tempo: 200 },
    ]);
  });

  it('palavra sem letras só fecha a boca', () => {
    expect(sequenciaDeVisemas('...', 100)).toEqual([{ visema: 'X', tempo: 0 }]);
  });
});
