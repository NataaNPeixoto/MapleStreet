// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { Historia, Passo } from '../api/tipos';

// Cada fala do narrador fica pendente até o teste mandar terminar: assim dá para verificar com áudio tocando.
const falasPendentes: (() => void)[] = [];

vi.mock('./fala', () => ({
  Narrador: class {
    falar() { return new Promise<void>(resolver => falasPendentes.push(resolver)); }
    interromper() {}
  },
}));
vi.mock('./precarga', () => ({ PrecargaDeAudios: class { enfileirar() {} } }));
vi.mock('./sons', () => ({ tocarSomDeAcerto: () => {}, tocarSomDeErro: () => {} }));
vi.mock('../api/cliente', () => ({ registrarTentativa: vi.fn() }));
vi.mock('./palco', () => {
  const personagem = { definirExpressao() {}, comemorar() {}, lamentar() {} };
  return { Palco: class { protagonista = personagem; personagem() { return personagem; } marcarFalante() {} } };
});

const { TelaDaHistoria } = await import('./tela');

const escuta: Passo = { tipo: 'escuta', termo: 'latte', pergunta: 'O que ela pediu?', opcoes: ['Latte', 'Chá', 'Água'], correta: 0, falante: 'marcus', audio: 'One latte, please.' };
const compreensao: Passo = { tipo: 'compreensao', termo: 'cafe', pergunta: 'Onde estão?', opcoes: ['Café', 'Escola', 'Casa'], correta: 0 };

function historiaCom(...passos: Passo[]): Historia {
  return {
    id: 1, titulo: 'T', tema: { codigo: 'cafe', nome: 'Café' },
    personagens: [{ codigo: 'lia', nome: 'Lia', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }],
    conteudo: { titulo: 'T', tituloPt: 'T', situacao: '', passos: [...passos, compreensao], vocabulario: [] },
    jaJogada: false, novaEmPreparo: false,
  };
}

let agora = 0;
const botao = () => document.querySelector<HTMLButtonElement>('.botao-principal')!;
/** Clica no botão principal depois da janela de proteção de 350 ms. */
const clicarNoPrincipal = () => { agora += 400; botao().click(); };
const esvaziarPromessas = () => new Promise<void>(resolver => setTimeout(resolver, 0));

function abrir(historia: Historia, opcoes: { avisarSeJaJogada?: boolean } = {}) {
  document.body.innerHTML = '<div id="historia"></div>';
  new TelaDaHistoria(document.querySelector<HTMLElement>('#historia')!, historia, opcoes).iniciar();
}

describe('TelaDaHistoria: Continuar depois de verificar', () => {
  beforeEach(() => {
    falasPendentes.length = 0;
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
  });
  afterEach(() => { vi.restoreAllMocks(); vi.useRealTimers(); });

  it('na escuta, só libera o Continuar quando o áudio que ainda toca termina', async () => {
    vi.useFakeTimers({ toFake: ['setTimeout'] });
    abrir(historiaCom(escuta));
    clicarNoPrincipal(); // Começar -> escuta
    vi.advanceTimersByTime(300); // a escuta toca o áudio sozinha
    expect(falasPendentes).toHaveLength(1);

    document.querySelector<HTMLButtonElement>('.opcao')!.click();
    clicarNoPrincipal(); // Verificar com o áudio ainda tocando
    vi.useRealTimers();
    await esvaziarPromessas();
    expect(botao().textContent).toBe('Continuar');
    expect(botao().disabled).toBe(true);

    falasPendentes[0]();
    await esvaziarPromessas();
    expect(botao().disabled).toBe(false);
  });

  it('sem nada tocando, libera o Continuar logo depois de verificar', async () => {
    abrir(historiaCom(compreensao));
    clicarNoPrincipal(); // Começar -> compreensão
    document.querySelector<HTMLButtonElement>('.opcao')!.click();
    clicarNoPrincipal(); // Verificar
    await esvaziarPromessas();
    expect(botao().textContent).toBe('Continuar');
    expect(botao().disabled).toBe(false);
  });
});

describe('TelaDaHistoria: aviso antes de rejogar', () => {
  const aviso = () => document.querySelector<HTMLElement>('[role="dialog"]');
  const jaJogada = (novaEmPreparo: boolean): Historia => ({ ...historiaCom(compreensao), jaJogada: true, novaEmPreparo });

  beforeEach(() => {
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
  });
  afterEach(() => vi.restoreAllMocks());

  it('com uma nova em preparo, diz que a próxima está quase pronta', () => {
    abrir(jaJogada(true), { avisarSeJaJogada: true });

    expect(aviso()!.getAttribute('aria-modal')).toBe('true');
    expect(aviso()!.getAttribute('aria-labelledby')).toBe('aviso-rejogar-titulo');
    expect(aviso()!.textContent).toContain('A próxima história do Café está quase pronta. Quer jogar de novo esta enquanto isso?');
  });

  it('sem nada em preparo, diz que já jogou e que uma nova está sendo preparada', () => {
    abrir(jaJogada(false), { avisarSeJaJogada: true });

    expect(aviso()!.textContent).toContain('Você já jogou esta história. Estamos preparando uma nova — quer jogar de novo esta enquanto isso?');
  });

  it('abre com o foco em "Jogar de novo" e deixa o resto da tela inerte', () => {
    abrir(jaJogada(false), { avisarSeJaJogada: true });

    const jogar = aviso()!.querySelector<HTMLButtonElement>('.aviso-rejogar-jogar')!;
    expect(jogar.textContent).toBe('Jogar de novo');
    expect(document.activeElement).toBe(jogar);
    expect(document.querySelector<HTMLElement>('.rodape')!.inert).toBe(true);
  });

  it('"Jogar de novo" fecha o aviso e a história começa normalmente', () => {
    abrir(jaJogada(true), { avisarSeJaJogada: true });

    aviso()!.querySelector<HTMLButtonElement>('.aviso-rejogar-jogar')!.click();

    expect(aviso()).toBeNull();
    expect(document.querySelector<HTMLElement>('.rodape')!.inert).toBe(false);
    expect(document.activeElement).toBe(botao());
    clicarNoPrincipal(); // Começar -> compreensão
    expect(document.querySelector('.opcao')).not.toBeNull();
  });

  it('"Voltar à rua" leva para a tela inicial', () => {
    abrir(jaJogada(false), { avisarSeJaJogada: true });

    const voltar = aviso()!.querySelector<HTMLAnchorElement>('.aviso-rejogar-voltar')!;
    expect(voltar.textContent).toBe('Voltar à rua');
    expect(voltar.getAttribute('href')).toBe('/');
  });

  it('Esc fecha o aviso como "Jogar de novo"', () => {
    abrir(jaJogada(true), { avisarSeJaJogada: true });

    document.dispatchEvent(new KeyboardEvent('keydown', { key: 'Escape' }));

    expect(aviso()).toBeNull();
  });

  it('não aparece quando a história não foi jogada nem quando foi aberta pelo Histórico', () => {
    abrir(historiaCom(compreensao), { avisarSeJaJogada: true });
    expect(aviso()).toBeNull();

    abrir(jaJogada(false));
    expect(aviso()).toBeNull();
  });
});

describe('doTema', () => {
  it('usa "da" para a Saúde e "do" para os demais', async () => {
    const { doTema } = await import('./aviso');
    expect(doTema({ codigo: 'cafe', nome: 'Café' })).toBe('do Café');
    expect(doTema({ codigo: 'saude', nome: 'Saúde e farmácia' })).toBe('da Saúde e farmácia');
  });
});
