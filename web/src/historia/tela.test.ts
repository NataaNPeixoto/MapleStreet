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
  };
}

let agora = 0;
const botao = () => document.querySelector<HTMLButtonElement>('.botao-principal')!;
/** Clica no botão principal depois da janela de proteção de 350 ms. */
const clicarNoPrincipal = () => { agora += 400; botao().click(); };
const esvaziarPromessas = () => new Promise<void>(resolver => setTimeout(resolver, 0));

function abrir(historia: Historia) {
  document.body.innerHTML = '<div id="historia"></div>';
  new TelaDaHistoria(document.querySelector<HTMLElement>('#historia')!, historia).iniciar();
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
