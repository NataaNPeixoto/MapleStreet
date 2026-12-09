import { describe, expect, it } from 'vitest';
import type { Historia, Passo } from '../api/tipos';
import { elencoDaHistoria } from './elenco';

const fala = (falante: string): Passo => ({ tipo: 'fala', falante, emocao: 'neutra', trechos: [{ en: 'Hi.', pt: 'Oi.' }] });

function historia(personagens: Historia['personagens'], passos: Passo[]): Historia {
  return {
    id: 1, titulo: 'T', tema: { codigo: 'hotel', nome: 'Hotel', totalDeDegraus: 3 },
    degrau: {} as Historia['degrau'], personagens,
    conteudo: { titulo: 'T', tituloPt: 'T', situacao: 's', passos, vocabulario: [] } as unknown as Historia['conteudo'],
    nivel: { codigo: 'B1', nome: 'B1', bairro: 'Maple Avenue' }, ajuda: {} as Historia['ajuda'], jaJogada: false, novaEmPreparo: false,
  } as Historia;
}

const ELENCO_DO_HOTEL = [
  { codigo: 'lia', nome: 'Lia', protagonista: true },
  { codigo: 'hospede', nome: 'Walter', protagonista: false },
  { codigo: 'recepcionista', nome: 'Sofia', protagonista: false },
];

describe('elencoDaHistoria', () => {
  it('com todos os falantes no elenco do tema, devolve a mesma história', () => {
    const original = historia(ELENCO_DO_HOTEL, [fala('lia'), fala('hospede'), fala('recepcionista')]);

    expect(elencoDaHistoria(original)).toBe(original);
  });

  it('um falante que saiu do tema entra como convidado do kit, e quem não fala sai do palco (ADR 020)', () => {
    const antiga = historia(ELENCO_DO_HOTEL, [
      fala('lia'), fala('grace'),
      { tipo: 'suaVez', termo: 't', pergunta: 'p', opcoes: ['a', 'b'], correta: 0, falaSeguinte: { falante: 'lia', emocao: 'feliz', trechos: [] } } as Passo,
      { tipo: 'escuta', termo: 't', falante: 'recepcionista', audio: 'Hi.', pergunta: 'p', opcoes: ['a', 'b'], correta: 0 } as Passo,
    ]);

    const ajustada = elencoDaHistoria(antiga);

    expect(ajustada.personagens).toEqual([
      { codigo: 'lia', nome: 'Lia', protagonista: true },
      { codigo: 'grace', nome: 'Grace', protagonista: false },
      { codigo: 'recepcionista', nome: 'Sofia', protagonista: false },
    ]);
    expect(ajustada.conteudo).toBe(antiga.conteudo);
  });

  it('um falante sem ficha no kit não vira convidado: a história fica como veio', () => {
    const estranha = historia(ELENCO_DO_HOTEL, [fala('lia'), fala('ninguem'), fala('recepcionista')]);

    expect(elencoDaHistoria(estranha)).toBe(estranha);
  });

  it('uma história do Noah (entrega 20) fica como veio: ele é o protagonista', () => {
    const doNoah = historia(
      [{ codigo: 'noah', nome: 'Noah', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }],
      [fala('noah'), fala('marcus')],
    );
    doNoah.protagonista = { codigo: 'noah', nome: 'Noah' };

    expect(elencoDaHistoria(doNoah)).toBe(doNoah);
  });

  it('o protagonista da história (historia.protagonista) fica marcado e em primeiro, mesmo se o elenco não o marcar', () => {
    const semMarca = historia(
      [{ codigo: 'marcus', nome: 'Marcus', protagonista: false }, { codigo: 'noah', nome: 'Noah', protagonista: false }],
      [fala('noah'), fala('marcus')],
    );
    semMarca.protagonista = { codigo: 'noah', nome: 'Noah' };

    expect(elencoDaHistoria(semMarca).personagens).toEqual([
      { codigo: 'noah', nome: 'Noah', protagonista: true },
      { codigo: 'marcus', nome: 'Marcus', protagonista: false },
    ]);
  });

  it('o protagonista da história que falta no elenco entra pela ficha do kit', () => {
    const semEle = historia([{ codigo: 'marcus', nome: 'Marcus', protagonista: false }], [fala('noah'), fala('marcus')]);
    semEle.protagonista = { codigo: 'noah', nome: 'Noah' };

    expect(elencoDaHistoria(semEle).personagens.map(p => [p.codigo, p.protagonista])).toEqual([['noah', true], ['marcus', false]]);
  });
});
