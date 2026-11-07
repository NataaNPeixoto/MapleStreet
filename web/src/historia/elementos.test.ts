// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import type { Fala } from '../api/tipos';
import { montarFala, montarInteracao, montarNarracao, montarResumo } from './elementos';
import type { Interacao } from './motor';

const fala: Fala = { falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Try our', pt: 'Experimente o nosso' }, { en: '<b>latte</b>', pt: 'latte' }] };

const compreensao: Interacao = { tipo: 'compreensao', termo: 't', pergunta: 'Por quê?', opcoes: ['A', 'B', 'C'], correta: 1 };
const completar: Interacao = {
  tipo: 'completar', termo: 'here you are', pergunta: 'Complete:', textoAntes: 'Here you', textoDepois: '.',
  respostas: ['are'], dica: 'Aqui está.', falaSeguinte: fala,
};

describe('montarFala', () => {
  it('mostra o nome e um trecho por tradução, sem interpretar HTML', () => {
    const { elemento } = montarFala(fala, 'Marcus', 'direita');

    expect(elemento.classList.contains('fala-direita')).toBe(true);
    expect(elemento.querySelector('.fala-nome')?.textContent).toBe('Marcus');
    const trechos = [...elemento.querySelectorAll<HTMLElement>('.trecho')];
    expect(trechos.map(trecho => trecho.dataset.traducao)).toEqual(['Experimente o nosso', 'latte']);
    expect(trechos[1].textContent).toBe('<b>latte</b>');
    expect(elemento.querySelector('b')).toBeNull();
  });

  it('marca o trecho que está sendo dito', () => {
    const montada = montarFala(fala, 'Marcus', 'direita');

    montada.marcarPalavraDita(8);
    expect([...montada.elemento.querySelectorAll('.trecho.dito')].map(t => t.textContent)).toEqual(['<b>latte</b>']);

    montada.marcarPalavraDita(-1);
    expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(0);
  });
});

describe('montarNarracao', () => {
  it('mostra o texto da narração', () => {
    expect(montarNarracao('A Lia entra.').textContent).toBe('A Lia entra.');
  });
});

describe('montarInteracao', () => {
  it('só tem resposta depois de escolher uma opção', () => {
    const aoMudar = vi.fn();
    const montada = montarInteracao(compreensao, aoMudar);

    expect(montada.elemento.querySelector('.interacao-tipo')?.textContent).toBe('Compreensão');
    expect(montada.obterResposta()).toBeNull();

    montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao')[2].click();

    expect(aoMudar).toHaveBeenCalled();
    expect(montada.obterResposta()).toEqual({ tipo: 'opcao', indice: 2 });
  });

  it('marca a certa e a escolhida errada, e trava as opções', () => {
    const montada = montarInteracao(compreensao, () => {});
    const opcoes = montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao');
    opcoes[0].click();

    montada.mostrarResultado({ correta: false, respostaCerta: 'B' }, { tipo: 'opcao', indice: 0 });

    expect(opcoes[1].classList.contains('certa')).toBe(true);
    expect(opcoes[0].classList.contains('errada')).toBe(true);
    expect([...opcoes].every(opcao => opcao.disabled)).toBe(true);
  });

  it('no completar a resposta é o texto digitado e o erro mostra a palavra certa', () => {
    const montada = montarInteracao(completar, () => {});
    const campo = montada.elemento.querySelector<HTMLInputElement>('input')!;

    expect(montada.obterResposta()).toBeNull();
    campo.value = ' is ';
    campo.dispatchEvent(new Event('input'));
    expect(montada.obterResposta()).toEqual({ tipo: 'texto', valor: 'is' });

    montada.mostrarResultado({ correta: false, respostaCerta: 'Here you are.' }, { tipo: 'texto', valor: 'is' });
    expect(campo.value).toBe('are');
    expect(campo.classList.contains('errada')).toBe(true);
    expect(campo.disabled).toBe(true);
  });

  it('a escuta tem botão para ouvir de novo', () => {
    const ouvir = vi.fn();
    const escuta: Interacao = { tipo: 'escuta', termo: 'l', falante: 'marcus', audio: 'latte', pergunta: 'Ouça', opcoes: ['latte', 'tea'], correta: 0 };

    montarInteracao(escuta, () => {}, ouvir).elemento.querySelector<HTMLButtonElement>('.botao-escutar')!.click();

    expect(ouvir).toHaveBeenCalled();
  });
});

describe('montarResumo', () => {
  it('mostra os acertos e os termos que vão voltar', () => {
    const resumo = montarResumo(3, 4, ['recommend']);

    expect(resumo.textContent).toContain('3/4');
    expect(resumo.textContent).toContain('recommend');
  });

  it('sem erros, diz que não há nada para revisar', () => {
    expect(montarResumo(4, 4, []).textContent).toContain('nada para revisar');
  });
});
