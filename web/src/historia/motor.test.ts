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

  it('ignora acentos e converte variantes de apóstrofo para o reto', () => {
    expect(normalizarResposta('café')).toBe('cafe');
    expect(normalizarResposta('You’re')).toBe("you're");
    expect(normalizarResposta('You`re')).toBe("you're");
    expect(normalizarResposta('You´re')).toBe("you're");
    expect(normalizarResposta('Youʼre')).toBe("you're");
  });

  it('mantém dígitos na normalização', () => {
    expect(normalizarResposta('8')).toBe('8');
    expect(normalizarResposta('7')).toBe('7');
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

  it('não aceita resposta cuja normalização fica vazia', () => {
    const completar = conteudo.passos[3];
    if (!ehInteracao(completar)) throw new Error('esperava interação');

    expect(verificarResposta(completar, { tipo: 'texto', valor: '!!' }).correta).toBe(false);
    expect(verificarResposta(completar, { tipo: 'texto', valor: '8' }).correta).toBe(false);
  });

  it('aceita qualquer uma das respostas corretas quando há mais de uma', () => {
    const completarComDuasRespostas = {
      tipo: 'completar' as const, termo: 't', pergunta: 'P', textoAntes: 'I', textoDepois: '.',
      respostas: ['am', "'m"], dica: '', falaSeguinte: fala,
    };

    expect(verificarResposta(completarComDuasRespostas, { tipo: 'texto', valor: 'am' }).correta).toBe(true);
    expect(verificarResposta(completarComDuasRespostas, { tipo: 'texto', valor: "'m" }).correta).toBe(true);
    expect(verificarResposta(completarComDuasRespostas, { tipo: 'texto', valor: 'is' }).correta).toBe(false);
  });

  it('separa com espaço quando o texto depois do completar colaria em letra ou dígito', () => {
    const completarColado = {
      tipo: 'completar' as const, termo: 't', pergunta: 'P', textoAntes: 'Here you', textoDepois: 'today.',
      respostas: ['are'], dica: '', falaSeguinte: fala,
    };

    const resultado = verificarResposta(completarColado, { tipo: 'texto', valor: 'are' });

    expect(resultado.respostaCerta).toBe('Here you are today.');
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
      { indiceDoPasso: 2, termo: 'welcome', correta: false, resposta: { tipo: 'opcao', indice: 1 } },
      { indiceDoPasso: 3, termo: 'here you are', correta: true, resposta: { tipo: 'texto', valor: 'are' } },
    ]);
  });

  it('sem sorteio, mantém as opções na ordem do conteúdo', () => {
    const motor = new MotorDaHistoria(conteudo);

    expect(motor.conteudo).toBe(conteudo);
    expect(motor.indiceOriginal(2, 1)).toBe(1);
  });

  it('com sorteio, embaralha as opções, acompanha a certa e devolve o índice original', () => {
    const tres: ConteudoDaHistoria = {
      ...conteudo,
      passos: [{ tipo: 'compreensao', termo: 'x', pergunta: 'P?', opcoes: ['A0', 'B1', 'C2'], correta: 0 }],
    };
    // Fisher–Yates de trás para frente: sorteio 0 troca o último com o primeiro, depois o do meio com o primeiro.
    const motor = new MotorDaHistoria(tres, () => 0);
    const passo = motor.avancar() as Extract<ConteudoDaHistoria['passos'][number], { tipo: 'compreensao' }>;

    expect(passo.opcoes).toEqual(['B1', 'C2', 'A0']);
    expect(passo.opcoes[passo.correta]).toBe('A0');
    expect(tres.passos[0]).toMatchObject({ opcoes: ['A0', 'B1', 'C2'], correta: 0 });
    expect(motor.responder({ tipo: 'opcao', indice: 2 }).correta).toBe(true);
    expect([0, 1, 2].map(indice => motor.indiceOriginal(0, indice))).toEqual([1, 2, 0]);
  });
});

