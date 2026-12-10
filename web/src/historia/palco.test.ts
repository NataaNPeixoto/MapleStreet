// @vitest-environment happy-dom
import { beforeEach, describe, expect, it, vi } from 'vitest';

vi.mock('gsap', () => {
  const criarAnimacao = () => {
    const animacao: Record<string, unknown> = { kill: vi.fn() };
    animacao.to = vi.fn(() => animacao);
    animacao.call = vi.fn(() => animacao);
    return animacao;
  };
  return { gsap: { set: vi.fn(), to: vi.fn(criarAnimacao), fromTo: vi.fn(criarAnimacao), timeline: vi.fn(criarAnimacao), killTweensOf: vi.fn() } };
});

import { Palco } from './palco';

const participantes = [
  { codigo: 'marcus', nome: 'Marcus', protagonista: false },
  { codigo: 'lia', nome: 'Lia', protagonista: true },
];

function criarRaiz(): HTMLElement {
  const raiz = document.createElement('section');
  document.body.append(raiz);
  return raiz;
}

describe('Palco', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    document.body.innerHTML = '';
  });

  it('põe o protagonista à esquerda e os demais à direita', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    const atores = [...raiz.querySelectorAll<HTMLElement>('.ator')];
    expect(atores.map(ator => ator.dataset.personagem)).toEqual(['lia', 'marcus']);
    expect(atores[0].classList.contains('ator-esquerda')).toBe(true);
    expect(atores[1].classList.contains('ator-direita')).toBe(true);
    expect(atores[0].querySelector('.ator-nome')?.textContent).toBe('Lia');
  });

  it('aceita o Noah como protagonista (entrega 20): ele fica à esquerda e comemora', () => {
    const raiz = criarRaiz();

    const palco = new Palco(raiz, [{ codigo: 'marcus', nome: 'Marcus', protagonista: false }, { codigo: 'noah', nome: 'Noah', protagonista: true }], 'cafe');

    const atores = [...raiz.querySelectorAll<HTMLElement>('.ator')];
    expect(atores.map(ator => ator.dataset.personagem)).toEqual(['noah', 'marcus']);
    expect(atores[0].dataset.lugar).toBe('esquerda');
    expect(palco.protagonista).toBe(palco.personagem('noah'));
  });

  it('usa um prefixo próprio por personagem nos ids do SVG', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    expect(raiz.querySelector('#palco-lia-recorte-olho-esquerdo')).not.toBeNull();
    expect(raiz.querySelector('#palco-marcus-recorte-olho-esquerdo')).not.toBeNull();
  });

  it('monta o cenário do tema e configura os gestos pelo lado', () => {
    const raiz = criarRaiz();

    const palco = new Palco(raiz, participantes, 'cafe');

    expect(raiz.classList.contains('palco-cafe')).toBe(true);
    expect(raiz.querySelector('.cenario-balcao')).not.toBeNull();
    expect(palco.protagonista.bracoQueGesticula).toBe('direito');
    expect(palco.personagem('marcus').bracoQueGesticula).toBe('esquerdo');
  });

  it.each([
    ['restaurante', 'garcom', '.cenario-mesa'],
    ['saude', 'farmaceutico', '.cenario-balcao-farmacia'],
    ['trabalho', 'chefe', '.cenario-mesa-trabalho'],
    ['mercado', 'caixa', '.cenario-caixa'],
    ['estacao', 'bilheteiro', '.cenario-guiche'],
    ['hotel', 'recepcionista', '.cenario-recepcao'],
    ['entrevista', 'entrevistador', '.cenario-mesa-reuniao'],
    ['consulta', 'enfermeira', '.cenario-mesa-consultorio'],
    ['apartamento', 'proprietario', '.cenario-caixas'],
    ['jornal', 'editora', '.cenario-mesa-redacao'],
    ['assembleia', 'presidente', '.cenario-mesa-diretoria'],
    ['escritorio', 'gerente', '.cenario-mesa-vidro'],
    ['cineclube', 'programadora', '.cenario-poltronas'],
  ])('monta o cenário de %s com protagonista e dois figurantes', (tema, figurante, elementoCaracteristico) => {
    const raiz = criarRaiz();

    new Palco(raiz, [...participantes, { codigo: figurante, nome: figurante, protagonista: false }], tema);

    expect(raiz.classList.contains(`palco-${tema}`)).toBe(true);
    expect(raiz.querySelector(elementoCaracteristico)).not.toBeNull();
    expect(raiz.dataset.atores).toBe('3');
    const direita = [...raiz.querySelectorAll<HTMLElement>('.ator-direita')];
    expect(direita.map(ator => ator.style.getPropertyValue('--posicao'))).toEqual(['0', '1']);
  });

  it.each([
    ['cafe', '.peca-quadro'],
    ['restaurante', '.peca-quadros'],
    ['saude', '.peca-cruz'],
    ['trabalho', '.peca-postits'],
    ['mercado', '.peca-prateleiras-mercado'],
    ['estacao', '.peca-quadro-horarios'],
    ['hotel', '.peca-chaves'],
    ['entrevista', '.peca-mural'],
    ['consulta', '.peca-tabela'],
    ['apartamento', '.peca-placa-aluguel'],
    ['jornal', '.peca-mural-capas'],
    ['assembleia', '.peca-avisos'],
    ['escritorio', '.peca-quadro-branco'],
    ['cineclube', '.peca-tela'],
  ])('o interior de %s tem janela com o céu da hora, luminária e peças próprias', (tema, peca) => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, tema);

    expect(raiz.querySelector('.interior .peca-janela .janela-ceu rect[fill="url(#pi-ceu)"]')).not.toBeNull();
    expect(raiz.querySelector('#pi-ceu .ceu-p1')).not.toBeNull();
    expect(raiz.querySelector('.interior .lampada-luz')).not.toBeNull();
    expect(raiz.querySelector(`.interior ${peca}`)).not.toBeNull();
    // O móvel da frente fica fora do interior, por cima dos atores.
    expect(raiz.querySelector('.interior .cenario-movel')).toBeNull();
    expect(raiz.querySelector(':scope > .cenario-movel')).not.toBeNull();
    // Cenário decorativo: nada dele vira texto para o leitor de tela.
    expect([...raiz.querySelectorAll('.interior svg, .cenario-movel svg')].every(svg => svg.getAttribute('aria-hidden') === 'true')).toBe(true);
  });

  it('um tema sem interior próprio usa a loja genérica', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'aeroporto');

    expect(raiz.classList.contains('palco-generico')).toBe(true);
    expect(raiz.querySelector('.interior .peca-janela')).not.toBeNull();
    expect(raiz.querySelectorAll('.ator')).toHaveLength(2);
  });

  it('marca o lugar de cada ator mantendo a ordem da API: o figurante, por último, fica na ponta', () => {
    const raiz = criarRaiz();

    new Palco(raiz, [
      { codigo: 'oliver', nome: 'Oliver', protagonista: false },
      { codigo: 'garcom', nome: 'Ben', protagonista: false },
      { codigo: 'lia', nome: 'Lia', protagonista: true },
    ], 'restaurante');

    const atores = [...raiz.querySelectorAll<HTMLElement>('.ator')];
    expect(atores.map(ator => [ator.dataset.personagem, ator.dataset.lugar])).toEqual([
      ['lia', 'esquerda'],
      ['oliver', 'meio'],
      ['garcom', 'ponta'],
    ]);
  });

  it('com dois personagens, quem atende fica na ponta', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    expect([...raiz.querySelectorAll<HTMLElement>('.ator')].map(ator => ator.dataset.lugar)).toEqual(['esquerda', 'ponta']);
  });

  it('informa quantos atores estão no palco', () => {
    const raiz = criarRaiz();

    new Palco(raiz, participantes, 'cafe');

    expect(raiz.dataset.atores).toBe('2');
  });

  it('marca só quem está falando', () => {
    const raiz = criarRaiz();
    const palco = new Palco(raiz, participantes, 'cafe');

    palco.marcarFalante('marcus');
    expect([...raiz.querySelectorAll('.ator.falando')].map(ator => (ator as HTMLElement).dataset.personagem)).toEqual(['marcus']);

    palco.marcarFalante(null);
    expect(raiz.querySelectorAll('.ator.falando')).toHaveLength(0);
  });

  it('recusa personagem sem ficha e personagem fora do palco', () => {
    expect(() => new Palco(criarRaiz(), [{ codigo: 'ninguem', nome: 'X', protagonista: true }], 'cafe')).toThrow('não tem ficha');
    expect(() => new Palco(criarRaiz(), participantes, 'cafe').personagem('grace')).toThrow('não está no palco');
  });

  it('valida todas as fichas antes de criar qualquer personagem: nenhum ator fica vivo se uma faltar', () => {
    const raiz = criarRaiz();
    const participantesComSegundoInvalido = [
      { codigo: 'lia', nome: 'Lia', protagonista: true },
      { codigo: 'ninguem', nome: 'X', protagonista: false },
    ];

    expect(() => new Palco(raiz, participantesComSegundoInvalido, 'cafe')).toThrow('não tem ficha');
    expect(raiz.querySelectorAll('.ator')).toHaveLength(0);
  });

  it('limpa tudo ao ser destruído', () => {
    const raiz = criarRaiz();
    const palco = new Palco(raiz, participantes, 'cafe');

    palco.destruir();

    expect(raiz.innerHTML).toBe('');
  });
});
