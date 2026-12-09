// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

const { comemorar, destruir } = vi.hoisted(() => ({ comemorar: vi.fn(), destruir: vi.fn() }));
vi.mock('gsap', () => ({ gsap: { globalTimeline: { getChildren: () => [], pause: vi.fn() } } }));
vi.mock('../personagens/personagem', () => ({
  Personagem: vi.fn(function (this: Record<string, unknown>) {
    this.definirOlharPadrao = vi.fn();
    this.acenar = vi.fn();
    this.comemorar = comemorar;
    this.destruir = destruir;
  }),
}));

import type { ResultadoDaEscolha } from '../api/cliente';
import { LIA, NOAH } from '../util/protagonista';
import { abrirEscolha, montarEscolha, type DependenciasDaEscolha } from './escolha';

const ok = (): Promise<ResultadoDaEscolha> => Promise.resolve({ ok: true });

function abrir(extra: Partial<DependenciasDaEscolha> = {}) {
  const dependencias = {
    protagonistas: [LIA, NOAH], atual: LIA, modo: 'inicial' as const,
    escolher: vi.fn(ok), aoConcluir: vi.fn(), aoFechar: vi.fn(), movimentoReduzido: true, ...extra,
  };
  const escolha = abrirEscolha(dependencias);
  return { ...dependencias, escolha };
}

const botao = (codigo: string) => document.querySelector<HTMLButtonElement>(`[data-escolher="${codigo}"]`)!;
const dialogo = () => document.querySelector<HTMLElement>('[role="dialog"]');

beforeEach(() => {
  vi.clearAllMocks();
  document.body.innerHTML = '<div id="app"><button id="conta">N</button></div>';
});
afterEach(() => document.querySelector('.escolha')?.remove());

describe('montarEscolha', () => {
  it('pergunta quem vai se mudar e mostra os dois lado a lado: figura, nome, frase e botão', () => {
    document.body.innerHTML = montarEscolha({ protagonistas: [LIA, NOAH], atual: LIA, modo: 'inicial' });

    expect(document.querySelector('h2')!.textContent).toBe('Quem vai se mudar para a Maple Street?');
    const opcoes = [...document.querySelectorAll<HTMLElement>('.escolha-opcao')];
    expect(opcoes.map(o => o.dataset.protagonista)).toEqual(['lia', 'noah']);
    expect(opcoes.map(o => o.querySelector('h3')!.textContent)).toEqual(['Lia', 'Noah']);
    expect(document.querySelectorAll('svg[data-personagem]')).toHaveLength(2);
    expect(opcoes[1].querySelector('p')!.textContent).toContain('chaves da casa nova');
    expect(botao('lia').textContent).toBe('Mudar com a Lia');
    expect(botao('noah').textContent).toBe('Mudar com o Noah');
    expect(botao('noah').getAttribute('aria-pressed')).toBe('false');
    expect(botao('noah').getAttribute('aria-describedby')).toBe('escolha-frase-noah');
    expect(document.querySelector('.escolha-depois')!.textContent).toBe('Decidir depois · fico com a Lia');
    expect(document.querySelector('[data-acao="fechar-escolha"]')!.getAttribute('aria-label')).toBe('Fechar e ficar com a Lia');
  });

  it('na troca marca o atual ("Mora aqui", aria-pressed) e fala dele no gênero certo', () => {
    document.body.innerHTML = montarEscolha({ protagonistas: [LIA, NOAH], atual: NOAH, modo: 'troca' });

    expect(botao('noah').getAttribute('aria-pressed')).toBe('true');
    expect(botao('noah').textContent).toBe('Continuar com o Noah');
    expect(botao('lia').textContent).toBe('Trocar para a Lia');
    expect(document.querySelector('.escolha-opcao.atual .selo')!.textContent).toBe('Mora aqui');
    expect(document.querySelector('#escolha-texto')!.textContent).toContain('Hoje quem mora aqui é o Noah.');
    expect(document.querySelector('.escolha-depois')).toBeNull();
    expect(document.querySelector('[data-acao="fechar-escolha"]')!.getAttribute('aria-label')).toBe('Fechar sem trocar');
  });

  it('escapa o nome que vem da API', () => {
    expect(montarEscolha({ protagonistas: [{ codigo: 'x', nome: '<b>' }], atual: LIA, modo: 'inicial' })).toContain('&lt;b&gt;');
  });
});

describe('abrirEscolha', () => {
  it('abre um diálogo modal: o resto da página fica inert e o foco vai para a primeira opção', () => {
    abrir();

    expect(dialogo()!.getAttribute('aria-modal')).toBe('true');
    expect(dialogo()!.getAttribute('aria-labelledby')).toBe('escolha-titulo');
    expect(document.querySelector<HTMLElement>('#app')!.inert).toBe(true);
    expect(document.activeElement).toBe(botao('lia'));
  });

  it('escolher chama a API uma vez só, comemora, fecha, devolve o foco e avisa que trocou', async () => {
    document.querySelector<HTMLElement>('#conta')!.focus();
    const { escolher, aoConcluir, aoFechar, escolha } = abrir();

    botao('noah').click();
    botao('noah').click();
    expect(botao('noah').textContent).toBe('Arrumando a mudança…');
    expect(botao('lia').getAttribute('aria-disabled')).toBe('true');
    await escolha.escolhendo();

    expect(escolher).toHaveBeenCalledTimes(1);
    expect(escolher).toHaveBeenCalledWith('noah');
    expect(comemorar).toHaveBeenCalled();
    expect(aoConcluir).toHaveBeenCalledWith('noah', true);
    expect(aoFechar).toHaveBeenCalled();
    expect(dialogo()).toBeNull();
    expect(document.querySelector<HTMLElement>('#app')!.inert).toBe(false);
    expect(document.activeElement?.id).toBe('conta');
    expect(destruir).toHaveBeenCalledTimes(2);
  });

  it('no erro mostra a mensagem da API e solta os botões', async () => {
    const { escolha, aoConcluir } = abrir({ escolher: vi.fn(() => Promise.resolve({ ok: false as const, mensagem: 'Protagonista inválido.' })) });

    botao('noah').click();
    await escolha.escolhendo();

    const erro = document.querySelector<HTMLElement>('.escolha-erro')!;
    expect(erro.hidden).toBe(false);
    expect(erro.textContent).toBe('Protagonista inválido.');
    expect(botao('noah').hasAttribute('aria-disabled')).toBe(false);
    expect(botao('noah').textContent).toBe('Mudar com o Noah');
    expect(aoConcluir).not.toHaveBeenCalled();
    expect(dialogo()).not.toBeNull();
  });

  it('fechar a escolha inicial sem escolher (X, "Decidir depois" ou Esc) fica com a Lia', async () => {
    for (const fechar of [
      () => document.querySelector<HTMLButtonElement>('.escolha-fechar')!.click(),
      () => document.querySelector<HTMLButtonElement>('.escolha-depois')!.click(),
      () => document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' })),
    ]) {
      const { escolher, aoConcluir, escolha } = abrir();
      fechar();
      await escolha.escolhendo();

      expect(escolher).toHaveBeenCalledWith('lia');
      expect(aoConcluir).toHaveBeenCalledWith('lia', false);
      expect(dialogo()).toBeNull();
    }
  });

  it('na troca, fechar ou escolher o atual só fecha, sem chamar a API', async () => {
    let aberta = abrir({ modo: 'troca', atual: NOAH });
    expect(document.activeElement).toBe(botao('noah'));
    botao('noah').click();
    await aberta.escolha.escolhendo();
    expect(aberta.escolher).not.toHaveBeenCalled();
    expect(aberta.aoConcluir).not.toHaveBeenCalled();
    expect(dialogo()).toBeNull();

    aberta = abrir({ modo: 'troca', atual: NOAH });
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));
    await aberta.escolha.escolhendo();
    expect(aberta.escolher).not.toHaveBeenCalled();
    expect(aberta.aoFechar).toHaveBeenCalled();
    expect(dialogo()).toBeNull();
  });

  it('na troca, escolher o outro chama a API e avisa que trocou', async () => {
    const { escolher, aoConcluir, escolha } = abrir({ modo: 'troca', atual: NOAH });
    botao('lia').click();
    await escolha.escolhendo();

    expect(escolher).toHaveBeenCalledWith('lia');
    expect(aoConcluir).toHaveBeenCalledWith('lia', true);
  });

  it('prende o foco no diálogo com Tab e Shift+Tab', () => {
    abrir();
    const focaveis = [...dialogo()!.querySelectorAll<HTMLElement>('button')];
    focaveis.at(-1)!.focus();
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Tab', cancelable: true }));
    expect(document.activeElement).toBe(focaveis[0]);
    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Tab', shiftKey: true, cancelable: true }));
    expect(document.activeElement).toBe(focaveis.at(-1));
  });
});
