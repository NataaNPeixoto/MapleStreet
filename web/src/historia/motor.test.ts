import { describe, expect, it } from 'vitest';
import type { ConteudoDaHistoria } from '../api/tipos';
import { ehInteracao, MotorDaHistoria, normalizarResposta, textoDaFala, verificarResposta } from './motor';

const fala = { falante: 'lia', emocao: 'feliz' as const, trechos: [{ en: 'Here you are.', pt: 'Aqui está.' }] };

const conteudo: ConteudoDaHistoria = {
  titulo: 'T', tituloPt: 'T', situacao: 's', vocabulario: [],
  passos: [
    { tipo: 'narracao', texto: 'Começo.' },
    { tipo: 'fala', falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Good morning!', pt: 'Bom dia!' }, { en: 'Welcome.', pt: 'Bem-vinda.' }] },
    { tipo: 'compreensao', termo: 'welcome', pergunta: 'P?', opcoes: ['Certa', 'Errada'], correta: 0 },
    { tipo: 'completar', termo: 'here you are', pergunta: 'Complete', textoAntes: 'Here you', textoDepois: '.', respostas: ['are'], dica: '', falaSeguinte: fala },
    { tipo: 'fala', falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Bye!', pt: 'Tchau!' }] },
  ],
};

describe('funções do motor', () => {
  it('reconhece as interações', () => {
    expect(conteudo.passos.map(ehInteracao)).toEqual([false, false, true, true, false]);
  });

  it('junta os trechos da fala em inglês', () => {
    expect(textoDaFala(conteudo.passos[1] as never)).toBe('Good morning! Welcome.');
  });

  it('normaliza a resposta digitada', () => {
    expect(normalizarResposta('  ARE! ')).toBe('are');
    expect(normalizarResposta("Here  you're")).toBe("here you're");
  });

  it('verifica uma interação de opções', () => {
    const compreensao = conteudo.passos[2];
    if (!ehInteracao(compreensao)) throw new Error('esperava interação');

    expect(verificarResposta(compreensao, { tipo: 'opcao', indice: 0 })).toEqual({ correta: true, respostaCerta: 'Certa', falaSeguinte: undefined });
    expect(verificarResposta(compreensao, { tipo: 'opcao', indice: 1 }).correta).toBe(false);
    expect(verificarResposta(compreensao, { tipo: 'texto', valor: 'Certa' }).correta).toBe(false);
  });

  it('verifica o completar ignorando maiúsculas e pontuação', () => {
    const completar = conteudo.passos[3];
    if (!ehInteracao(completar)) throw new Error('esperava interação');

    expect(verificarResposta(completar, { tipo: 'texto', valor: 'Are.' })).toEqual({ correta: true, respostaCerta: 'Here you are.', falaSeguinte: fala });
    expect(verificarResposta(completar, { tipo: 'texto', valor: 'is' }).correta).toBe(false);
  });
});

describe('MotorDaHistoria', () => {
  it('começa antes do primeiro passo, com progresso zero', () => {
    const motor = new MotorDaHistoria(conteudo);

    expect(motor.comecou).toBe(false);
    expect(motor.passoAtual).toBeUndefined();
    expect(motor.progresso).toBe(0);
    expect(motor.totalDeInteracoes).toBe(2);
  });

  it('avança passo a passo e termina depois do último', () => {
    const motor = new MotorDaHistoria(conteudo);

    expect(motor.avancar()?.tipo).toBe('narracao');
    expect(motor.avancar()?.tipo).toBe('fala');
    expect(motor.avancar()?.tipo).toBe('compreensao');
    motor.responder({ tipo: 'opcao', indice: 0 });
    expect(motor.avancar()?.tipo).toBe('completar');
    motor.responder({ tipo: 'texto', valor: 'are' });
    expect(motor.avancar()?.tipo).toBe('fala');
    expect(motor.avancar()).toBeUndefined();
    expect(motor.terminou).toBe(true);
    expect(motor.progresso).toBe(1);
  });

  it('não deixa avançar sem responder a interação', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();
    motor.avancar();
    motor.avancar();

    expect(motor.aguardandoResposta).toBe(true);
    expect(() => motor.avancar()).toThrow('Responda');
  });

  it('não aceita resposta fora de interação nem resposta repetida', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();

    expect(() => motor.responder({ tipo: 'opcao', indice: 0 })).toThrow('não é uma interação');

    motor.avancar();
    motor.avancar();
    motor.responder({ tipo: 'opcao', indice: 1 });
    expect(() => motor.responder({ tipo: 'opcao', indice: 0 })).toThrow('já foi respondida');
  });

  it('conta os acertos e guarda os termos errados', () => {
    const motor = new MotorDaHistoria(conteudo);
    motor.avancar();
    motor.avancar();
    motor.avancar();
    motor.responder({ tipo: 'opcao', indice: 1 });
    motor.avancar();
    motor.responder({ tipo: 'texto', valor: 'are' });

    expect(motor.acertos).toBe(1);
    expect(motor.termosErrados).toEqual(['welcome']);
    expect(motor.respostas).toEqual([
      { indiceDoPasso: 2, termo: 'welcome', correta: false },
      { indiceDoPasso: 3, termo: 'here you are', correta: true },
    ]);
  });
});
