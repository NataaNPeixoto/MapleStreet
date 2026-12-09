// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import type { Fala } from '../api/tipos';
import { cabemEmTresColunas, dicaDaAbertura, montarAbertura, montarCarimbo, montarFala, montarInteracao, montarNarracao } from './elementos';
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

describe('carimbo da interação', () => {
  it('"certo!" no acerto e "quase!" no erro, decorativo (o resultado é anunciado pelo rodapé)', () => {
    expect(montarCarimbo(true).textContent).toBe('certo!');
    expect(montarCarimbo(true).classList.contains('carimbo-ok')).toBe(true);
    expect(montarCarimbo(false).textContent).toBe('quase!');
    expect(montarCarimbo(false).getAttribute('aria-hidden')).toBe('true');
  });

  it('aparece na interação depois de verificar, uma vez', () => {
    const montada = montarInteracao(compreensao, () => {});
    expect(montada.elemento.querySelector('.carimbo')).toBeNull();

    montada.mostrarResultado({ correta: true, respostaCerta: 'B' }, { tipo: 'opcao', indice: 1 });

    expect(montada.elemento.querySelectorAll('.carimbo')).toHaveLength(1);
    expect(montada.elemento.querySelector('.carimbo')?.textContent).toBe('certo!');
  });

  it('no completar também carimba, e o erro diz "quase!"', () => {
    const montada = montarInteracao(completar, () => {});
    montada.mostrarResultado({ correta: false, respostaCerta: 'Here you are.' }, { tipo: 'texto', valor: 'is' });
    expect(montada.elemento.querySelector('.carimbo-erro')?.textContent).toBe('quase!');
  });
});

describe('idioma das falas e opções', () => {
  it('o texto da fala é marcado como inglês e o botão de ouvir fica fora do balão', () => {
    const { elemento } = montarFala(fala, 'Marcus', 'direita');
    expect(elemento.querySelector('.fala-texto')?.getAttribute('lang')).toBe('en');
    expect(elemento.querySelector('.fala-balao .botao-ouvir')).toBeNull();
    expect(elemento.querySelector(':scope > .botao-ouvir')).not.toBeNull();
  });

  it('as opções de "Sua vez" são inglês; as de compreensão, não', () => {
    const suaVez: Interacao = { tipo: 'suaVez', termo: 't', pergunta: 'O que a Lia diz?', opcoes: ['Hi!', 'Bye!'], correta: 0, falaSeguinte: fala };
    expect(montarInteracao(suaVez, () => {}).elemento.querySelector('.opcao-texto')?.getAttribute('lang')).toBe('en');
    expect(montarInteracao(compreensao, () => {}).elemento.querySelector('.opcao-texto')?.hasAttribute('lang')).toBe(false);
  });
});

describe('ajuda do nível (B1, ADR 018)', () => {
  it('com a tradução escondida, os trechos não trazem tradução nem foco; "ver tradução" revela e esconde a fala inteira', () => {
    const montada = montarFala(fala, 'Marcus', 'direita', { traducaoEscondida: true });
    const trechos = [...montada.elemento.querySelectorAll<HTMLElement>('.trecho')];
    expect(trechos.every(trecho => trecho.dataset.traducao === undefined && !trecho.hasAttribute('tabindex') && !trecho.hasAttribute('aria-describedby'))).toBe(true);
    expect(montada.elemento.querySelector('.sr-only')).toBeNull();

    const botao = montada.elemento.querySelector<HTMLButtonElement>('.botao-traducao')!;
    const traducao = montada.elemento.querySelector<HTMLElement>(`#${botao.getAttribute('aria-controls')}`)!;
    expect(botao.textContent).toBe('ver tradução');
    expect(botao.getAttribute('aria-expanded')).toBe('false');
    expect(traducao.hidden).toBe(true);
    expect(traducao.textContent).toBe('Experimente o nosso latte');
    expect(traducao.lang).toBe('pt-BR');

    botao.click();
    expect(traducao.hidden).toBe(false);
    expect(botao.getAttribute('aria-expanded')).toBe('true');
    expect(botao.textContent).toBe('esconder tradução');
    botao.click();
    expect(traducao.hidden).toBe(true);

    // o destaque da palavra dita continua funcionando
    montada.marcarPalavraDita(0);
    expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(1);
  });

  it('sem a tradução escondida (A2), a fala não tem o botão "ver tradução"', () => {
    expect(montarFala(fala, 'Marcus', 'direita').elemento.querySelector('.botao-traducao')).toBeNull();
  });

  it('a dica da abertura explica a ajuda do nível', () => {
    expect(dicaDaAbertura()).toContain('Toque nas palavras sublinhadas');
    expect(dicaDaAbertura({ traducaoEscondida: true, devagarSoDepoisDeOuvir: false })).toContain('ver tradução');
    expect(dicaDaAbertura({ traducaoEscondida: true, devagarSoDepoisDeOuvir: true })).toContain('O Devagar libera depois de ouvir');
    const abertura = montarAbertura('Três noites', 'Hotel', 'Maple Avenue');
    expect(abertura.querySelector('.abertura-rotulo')!.textContent).toBe('Maple Avenue · Hotel');
  });

  it('com perguntas em inglês, a pergunta, as opções da compreensão e a dica levam lang="en"', () => {
    const ajuda = { perguntasEmIngles: true, escutaFraseInteira: true };
    const montada = montarInteracao({ ...compreensao, pergunta: 'Why did Lia call?' }, () => {}, undefined, ajuda);
    expect(montada.elemento.querySelector('h3')!.lang).toBe('en');
    expect([...montada.elemento.querySelectorAll<HTMLElement>('.opcao-texto')].every(opcao => opcao.lang === 'en')).toBe(true);
    expect(montarInteracao({ ...completar, dica: 'Something you give.' }, () => {}, undefined, ajuda).elemento.querySelector<HTMLElement>('.dica')!.lang).toBe('en');
    // no A2, a compreensão continua em português
    expect(montarInteracao(compreensao, () => {}).elemento.querySelector<HTMLElement>('.opcao-texto')!.lang).toBe('');
  });

  it('na escuta da frase inteira, as opções vão uma por linha mesmo curtas', () => {
    const escuta: Interacao = { tipo: 'escuta', termo: 't', pergunta: 'What did Sofia say?', opcoes: ['Hi.', 'Bye.', 'Yes.'], correta: 0, falante: 'recepcionista', audio: 'Hi.' };
    const opcoes = montarInteracao(escuta, () => {}, () => {}, { perguntasEmIngles: true, escutaFraseInteira: true }).elemento.querySelector('.opcoes')!;
    expect(opcoes.classList.contains('opcoes-frases')).toBe(true);
    expect(opcoes.classList.contains('opcoes-tres')).toBe(false);
  });
});

describe('ajuda do B2 (ADR 019)', () => {
  it('com a tradução só no resumo, a fala não tem tradução ao tocar nem o botão "ver tradução"', () => {
    const montada = montarFala(fala, 'Marcus', 'direita', { traducaoEscondida: true, traducaoSoNoResumo: true });
    expect(montada.elemento.querySelector('.botao-traducao')).toBeNull();
    expect(montada.elemento.querySelector('.fala-traducao')).toBeNull();
    expect(montada.elemento.querySelector('.sr-only')).toBeNull();
    expect([...montada.elemento.querySelectorAll<HTMLElement>('.trecho')].every(trecho => trecho.dataset.traducao === undefined)).toBe(true);
    montada.marcarPalavraDita(0);
    expect(montada.elemento.querySelectorAll('.trecho.dito')).toHaveLength(1);
  });

  it('a dica da abertura do B2 diz que a tradução fica para o resumo (sem falar em "ver tradução")', () => {
    const dica = dicaDaAbertura({ traducaoEscondida: true, devagarSoDepoisDeOuvir: true, traducaoSoNoResumo: true });
    expect(dica).toContain('resumo');
    expect(dica).not.toContain('ver tradução');
    expect(dica).toContain('O Devagar libera depois de ouvir');
  });

  it('a narração em inglês ganha lang="en"; a de sempre, não', () => {
    expect(montarNarracao('Lia walks into the newsroom.', true).lang).toBe('en');
    expect(montarNarracao('A Lia entra no café.').lang).toBe('');
  });

  it('na escuta da fala inteira, as opções longas vão uma por linha e quebram linha; o botão diz "Ouvir a fala"', () => {
    const longa = 'The bridge was closed this morning. Nobody was hurt, but the buses are being sent around the hill.';
    const escuta: Interacao = { tipo: 'escuta', termo: 't', pergunta: 'What did Nora say?', opcoes: [longa, 'Short.', 'Also short.'], correta: 0, falante: 'editora', audio: longa };
    const montada = montarInteracao(escuta, () => {}, () => {}, { perguntasEmIngles: true, escutaFraseInteira: true, escutaFalaInteira: true });
    const opcoes = montada.elemento.querySelector('.opcoes')!;
    expect(opcoes.classList.contains('opcoes-frases')).toBe(true);
    expect(opcoes.classList.contains('opcoes-falas')).toBe(true);
    expect(montada.elemento.querySelector('.botao-escutar')!.textContent).toContain('Ouvir a fala');
    expect(opcoes.querySelector('.opcao-texto')!.getAttribute('lang')).toBe('en');
  });
});
