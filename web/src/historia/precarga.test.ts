import { describe, expect, it, vi } from 'vitest';
import { VozIndisponivelErro } from '../api/cliente';
import type { AudioPreparado } from '../api/tipos';
import { PrecargaDeAudios } from './precarga';

interface PedidoPendente {
  texto: string;
  personagem: string;
  lento: boolean;
  resolver: (audio: AudioPreparado) => void;
  rejeitar: (erro: unknown) => void;
}

/** Servidor falso: cada pedido fica pendente até o teste resolver ou rejeitar. */
function criarServidorFalso() {
  const pedidos: PedidoPendente[] = [];
  const pedir = vi.fn((texto: string, personagem: string, lento: boolean) =>
    new Promise<AudioPreparado>((resolver, rejeitar) => { pedidos.push({ texto, personagem, lento, resolver, rejeitar }); }));
  const responder = (indice: number) => pedidos[indice].resolver({ hash: `hash-${pedidos[indice].texto}`, duracao: 1, fonemas: [] });
  return { pedidos, pedir, responder };
}

const esperarMicrotarefas = () => new Promise(resolver => setTimeout(resolver, 0));

describe('PrecargaDeAudios', () => {
  it('memoiza por personagem, velocidade e texto', async () => {
    const servidor = criarServidorFalso();
    const precarga = new PrecargaDeAudios(servidor.pedir);

    const primeira = precarga.obter('Hi', 'lia', false);
    servidor.responder(0);
    const audio = await primeira;

    await expect(precarga.obter('Hi', 'lia', false)).resolves.toBe(audio);
    precarga.enfileirar('Hi', 'lia', false);
    expect(servidor.pedir).toHaveBeenCalledTimes(1);

    void precarga.obter('Hi', 'lia', true);
    void precarga.obter('Hi', 'marcus', false);
    await esperarMicrotarefas();
    expect(servidor.pedir).toHaveBeenCalledTimes(2); // um por vez: o terceiro espera o segundo
  });

  it('processa um pedido por vez, na ordem da fila', async () => {
    const servidor = criarServidorFalso();
    const precarga = new PrecargaDeAudios(servidor.pedir);

    precarga.enfileirar('A', 'lia', false);
    precarga.enfileirar('B', 'lia', false);
    precarga.enfileirar('C', 'lia', false);
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A']);

    servidor.responder(0);
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A', 'B']);

    servidor.responder(1);
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A', 'B', 'C']);
  });

  it('um pedido explícito passa à frente dos enfileirados (inclusive de um já enfileirado)', async () => {
    const servidor = criarServidorFalso();
    const precarga = new PrecargaDeAudios(servidor.pedir);

    precarga.enfileirar('A', 'lia', false);
    precarga.enfileirar('B', 'lia', false);
    precarga.enfileirar('C', 'lia', false);
    const pedidoDoC = precarga.obter('C', 'lia', false);
    const pedidoDoD = precarga.obter('D', 'lia', false);
    await esperarMicrotarefas();

    servidor.responder(0);
    await esperarMicrotarefas();
    servidor.responder(1);
    await esperarMicrotarefas();
    servidor.responder(2);
    await esperarMicrotarefas();

    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A', 'D', 'C', 'B']);
    await expect(pedidoDoC).resolves.toMatchObject({ hash: 'hash-C' });
    await expect(pedidoDoD).resolves.toMatchObject({ hash: 'hash-D' });
  });

  it('erro não fica no cache: um novo pedido tenta de novo', async () => {
    const servidor = criarServidorFalso();
    const precarga = new PrecargaDeAudios(servidor.pedir);

    const primeira = precarga.obter('Hi', 'lia', false);
    await esperarMicrotarefas();
    servidor.pedidos[0].rejeitar(new Error('falhou'));
    await expect(primeira).rejects.toThrow('falhou');

    const segunda = precarga.obter('Hi', 'lia', false);
    await esperarMicrotarefas();
    servidor.responder(1);
    await expect(segunda).resolves.toMatchObject({ hash: 'hash-Hi' });
    expect(servidor.pedir).toHaveBeenCalledTimes(2);
  });

  it('com a voz indisponível, descarta a pré-carga e para de enfileirar por 10 s; pedidos explícitos continuam', async () => {
    let agora = 0;
    const servidor = criarServidorFalso();
    const precarga = new PrecargaDeAudios(servidor.pedir, () => agora);

    precarga.enfileirar('A', 'lia', false);
    precarga.enfileirar('B', 'lia', false);
    await esperarMicrotarefas();
    servidor.pedidos[0].rejeitar(new VozIndisponivelErro('preparando'));
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A']); // B foi descartado

    precarga.enfileirar('C', 'lia', false);
    await esperarMicrotarefas();
    expect(servidor.pedir).toHaveBeenCalledTimes(1);

    const explicito = precarga.obter('B', 'lia', false);
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A', 'B']);
    servidor.responder(1);
    await expect(explicito).resolves.toMatchObject({ hash: 'hash-B' });

    agora = 10_001;
    precarga.enfileirar('C', 'lia', false);
    await esperarMicrotarefas();
    expect(servidor.pedidos.map(p => p.texto)).toEqual(['A', 'B', 'C']);
  });
});
