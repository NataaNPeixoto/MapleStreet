// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import type { Fala } from '../api/tipos';
import { cabemEmTresColunas, montarFala, montarInteracao, montarNarracao, montarResumo } from './elementos';
import { textoDaFala, type Interacao } from './motor';
import { planejarPalavras } from './voz';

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

  it('cada trecho tem uma tradução em sr-only ligada por aria-describedby, sem mexer no texto do trecho', () => {
    const { elemento } = montarFala(fala, 'Marcus', 'direita');

    const trechos = [...elemento.querySelectorAll<HTMLElement>('.trecho')];
    expect(trechos.map(trecho => trecho.textContent)).toEqual(['Try our', '<b>latte</b>']);

    trechos.forEach((trecho, indice) => {
      const id = trecho.getAttribute('aria-describedby');
      expect(id).toBeTruthy();
      const traducao = elemento.querySelector(`#${id}`);
      expect(traducao?.classList.contains('sr-only')).toBe(true);
      expect(traducao?.textContent).toBe(fala.trechos[indice].pt);
    });
  });

  it('cada palavra dita cai em exatamente um trecho; a posição do espaço entre trechos não marca nenhum', () => {
    const montada = montarFala(fala, 'Marcus', 'direita');
    const texto = textoDaFala(fala);
    const { palavras } = planejarPalavras(texto, false);

    for (const palavra of palavras) {
      montada.marcarPalavraDita(palavra.posicao);
      expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(1);
    }

    // Só a posição do espaço que separa os trechos (não qualquer espaço dentro de um trecho) não deve marcar nada.
    let posicao = 0;
    fala.trechos.forEach((trecho, indice) => {
      if (indice > 0) {
        montada.marcarPalavraDita(posicao);
        expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(0);
        posicao += 1;
      }
      posicao += trecho.en.length;
    });
  });
});

describe('montarNarracao', () => {
  it('mostra o texto da narração', () => {
    expect(montarNarracao('A Lia entra.').textContent).toBe('A Lia entra.');
  });
});

describe('montarInteracao', () => {
  it('põe três opções curtas lado a lado e frases longas uma por linha', () => {
    expect(montarInteracao(compreensao, () => {}).elemento.querySelector('.opcoes')?.classList.contains('opcoes-tres')).toBe(true);
    const longas: Interacao = { ...compreensao, opcoes: ['A Lia acabou de se mudar', 'A Lia é a nova funcionária do café', 'Hoje é o aniversário da Lia'] };
    expect(montarInteracao(longas, () => {}).elemento.querySelector('.opcoes')?.classList.contains('opcoes-tres')).toBe(false);
  });

  it('só considera três colunas com exatamente três opções de até 18 letras', () => {
    expect(cabemEmTresColunas(['De entrada', 'De sobremesa', 'De bebidas'])).toBe(true);
    expect(cabemEmTresColunas(['Sua colega de mesa', 'Sua chefe', 'Uma cliente'])).toBe(true);
    expect(cabemEmTresColunas(['Garganta inflamada', 'Dor de estômago', 'Dor nas costas e na cabeça'])).toBe(false);
    expect(cabemEmTresColunas(['Sim', 'Não'])).toBe(false);
  });

  it('só tem resposta depois de escolher uma opção', () => {
    const aoMudar = vi.fn();
    const montada = montarInteracao(compreensao, aoMudar);

    expect(montada.elemento.querySelector('.interacao-tipo')?.textContent).toBe('Compreensão');
    expect(montada.obterResposta()).toBeNull();

    const opcoesAntesDoClique = montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao');
    expect([...opcoesAntesDoClique].every(opcao => opcao.getAttribute('aria-pressed') === 'false')).toBe(true);

    opcoesAntesDoClique[2].click();

    expect(aoMudar).toHaveBeenCalled();
    expect(montada.obterResposta()).toEqual({ tipo: 'opcao', indice: 2 });
    expect(opcoesAntesDoClique[2].getAttribute('aria-pressed')).toBe('true');
  });

  it('cada opção leva uma letra decorativa (A, B, C) fora do nome acessível', () => {
    const opcoes = [...montarInteracao(compreensao, () => {}).elemento.querySelectorAll<HTMLButtonElement>('.opcao')];

    expect(opcoes.map(opcao => opcao.querySelector('.opcao-letra')?.textContent)).toEqual(['A', 'B', 'C']);
    expect(opcoes.every(opcao => opcao.querySelector('.opcao-letra')?.getAttribute('aria-hidden') === 'true')).toBe(true);
    expect(opcoes.map(opcao => opcao.querySelector('.opcao-texto')?.textContent)).toEqual(['A', 'B', 'C']);
  });

  it('o texto da opção não é interpretado como HTML', () => {
    const comHtml: Interacao = { ...compreensao, opcoes: ['<b>x</b>', 'y'] };
    const opcao = montarInteracao(comHtml, () => {}).elemento.querySelector('.opcao-texto')!;

    expect(opcao.textContent).toBe('<b>x</b>');
    expect(opcao.querySelector('b')).toBeNull();
  });

  it('marca a certa e a escolhida errada, e trava as opções', () => {
    const montada = montarInteracao(compreensao, () => {});
    const opcoes = montada.elemento.querySelectorAll<HTMLButtonElement>('.opcao');
    opcoes[0].click();

    montada.mostrarResultado({ correta: false, respostaCerta: 'B' }, { tipo: 'opcao', indice: 0 });

    expect(opcoes[1].classList.contains('certa')).toBe(true);
    expect(opcoes[0].classList.contains('errada')).toBe(true);
    expect([...opcoes].every(opcao => opcao.disabled)).toBe(true);
    expect([...opcoes].every(opcao => opcao.getAttribute('aria-pressed') === 'false')).toBe(true);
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

  it('o campo do completar mostra "concluir" na tecla Enter do teclado virtual', () => {
    const campo = montarInteracao(completar, () => {}).elemento.querySelector<HTMLInputElement>('input')!;
    expect(campo.getAttribute('enterkeyhint')).toBe('done');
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

  it('lista cada termo errado como uma etiqueta, sem interpretar HTML', () => {
    const resumo = montarResumo(2, 4, ['to book', '<i>receipt</i>']);

    expect([...resumo.querySelectorAll('.resumo-termos li')].map(li => li.textContent)).toEqual(['to book', '<i>receipt</i>']);
    expect(resumo.querySelector('i')).toBeNull();
  });

  it('mostra a fachada do tema quando informado, inclusive de um tema sem fachada própria', () => {
    expect(montarResumo(4, 4, [], 30, 'cafe').querySelector('.resumo-ilus')?.innerHTML).toContain('MAPLE CAFÉ');
    expect(montarResumo(4, 4, [], 30, 'aeroporto').querySelector('.resumo-ilus svg')).not.toBeNull();
    expect(montarResumo(4, 4, []).querySelector('.resumo-ilus')).toBeNull();
  });

  it('mostra o XP ganho quando informado', () => {
    const resumo = montarResumo(3, 4, [], 25);

    expect(resumo.querySelectorAll('.numero')).toHaveLength(2);
    expect(resumo.textContent).toContain('+25');
  });
});
