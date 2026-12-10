// @vitest-environment happy-dom
import { describe, expect, it, vi } from 'vitest';
import type { Fala, Historia, Passo } from '../api/tipos';
import { contarFalas, cupomDaLoja, falasTraduzidas, graosDoCartao, itensDoCupom, montarResumo, palavrasParaLevar, textoDoAvanco, textoDoResumo, type DadosDoResumo } from './resumo';

const fala: Fala = { falante: 'marcus', emocao: 'feliz', trechos: [{ en: 'Hi!', pt: 'Oi!' }] };
const passos: Passo[] = [
  { tipo: 'narracao', texto: 'A Lia entra no café.' },
  { tipo: 'fala', ...fala },
  { tipo: 'compreensao', termo: 'latte', pergunta: 'O que ela pede?', opcoes: ['Latte', 'Chá'], correta: 0 },
  { tipo: 'suaVez', termo: 'how much', pergunta: 'Pergunte o preço', opcoes: ['How much is it?', 'Bye'], correta: 0, falaSeguinte: fala },
  { tipo: 'completar', termo: 'here you are', pergunta: 'Complete', textoAntes: 'Here you', textoDepois: '.', respostas: ['are'], dica: '', falaSeguinte: fala },
];

function historia(codigo = 'cafe', nome = 'Café'): Historia {
  return {
    id: 42, titulo: 'The first coffee', tema: { codigo, nome, totalDeDegraus: 3 }, degrau: { ordem: 1, nome: 'Pedir' },
    personagens: [{ codigo: 'lia', nome: 'Lia', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }],
    conteudo: {
      titulo: 'The first coffee', tituloPt: 'O primeiro café', situacao: '', passos,
      vocabulario: [{ en: 'latte', pt: 'café com leite', reforco: false }, { en: 'how much', pt: 'quanto custa', reforco: false }],
    },
    nivel: { codigo: 'A2', nome: 'Básico', bairro: 'Maple Street' },
    ajuda: { perguntasEmIngles: false, traducaoEscondida: false, devagarSoDepoisDeOuvir: false, escutaFraseInteira: false },
    jaJogada: false, novaEmPreparo: false,
  };
}

const dados = (extra: Partial<DadosDoResumo> = {}): DadosDoResumo => ({
  historia: historia(), acertos: 2, total: 3, termosErrados: ['how much'], xpGanho: 40, xpTotal: 140, hora: '9h05', ...extra,
});

describe('destaque de degrau e lugar concluídos', () => {
  const nada = { degrauConcluido: null, proximoDegrau: null, lugarConcluido: false };
  const pedir = { ordem: 1, nome: 'Pedir' };
  const escolher = { ordem: 2, nome: 'Escolher' };

  it('degrau concluído com um próximo: "Degrau concluído! Próximo: Escolher"', () => {
    expect(textoDoAvanco({ ...nada, degrauConcluido: pedir, proximoDegrau: escolher }, 'do Café'))
      .toEqual({ titulo: 'Degrau concluído!', texto: 'Próximo: Escolher' });
  });

  it('o último degrau conclui o lugar: "Lugar concluído!"', () => {
    const avanco = { degrauConcluido: { ordem: 3, nome: 'Resolver' }, proximoDegrau: null, lugarConcluido: true };
    expect(textoDoAvanco(avanco, 'do Café')?.titulo).toBe('Lugar concluído!');
    expect(textoDoAvanco(avanco, 'do Café')?.texto).toContain('Todos os degraus do Café');
  });

  it('sem avanço (ou sem o resultado do servidor), nenhum destaque', () => {
    expect(textoDoAvanco(nada, 'do Café')).toBeNull();
    expect(textoDoAvanco(undefined, 'do Café')).toBeNull();
    expect(montarResumo(dados()).querySelector('.resumo-avanco')).toBeNull();
    expect(montarResumo(dados({ avanco: nada })).querySelector('.resumo-avanco')).toBeNull();
  });

  it('o resumo mostra o destaque no alto, anunciado, com o degrau feito e o próximo', () => {
    const resumo = montarResumo(dados({ avanco: { ...nada, degrauConcluido: pedir, proximoDegrau: escolher } }));
    const destaque = resumo.querySelector<HTMLElement>('.resumo-cabeca .resumo-avanco')!;
    expect(destaque.getAttribute('role')).toBe('status');
    expect(destaque.classList.contains('resumo-avanco-lugar')).toBe(false);
    expect(destaque.querySelector('strong')!.textContent).toBe('Degrau concluído!');
    expect(destaque.querySelector('.resumo-avanco-feito')!.textContent).toBe('Pedir');
    expect(destaque.querySelector('.resumo-avanco-texto')!.textContent).toBe('Próximo: Escolher');
  });

  it('o lugar concluído ganha a plaquinha verde, e o nome do degrau é escapado', () => {
    const resumo = montarResumo(dados({ avanco: { degrauConcluido: { ordem: 3, nome: '<b>R</b>' }, proximoDegrau: null, lugarConcluido: true } }));
    const destaque = resumo.querySelector<HTMLElement>('.resumo-avanco')!;
    expect(destaque.classList.contains('resumo-avanco-lugar')).toBe(true);
    expect(destaque.querySelector('strong')!.textContent).toBe('Lugar concluído!');
    expect(destaque.querySelector('b')).toBeNull();
    expect(destaque.textContent).toContain('<b>R</b>');
  });
});

describe('cupom da loja', () => {
  it('cada loja do A2 tem nome, título e carimbo; um tema futuro usa o nome do tema', () => {
    expect(cupomDaLoja('cafe', 'Café')).toEqual({ loja: 'Maple Café', titulo: ['Conta', 'fechada!'], carimbo: 'PAGO' });
    expect(cupomDaLoja('restaurante', 'Restaurante').loja).toBe('Bistro');
    expect(cupomDaLoja('saude', 'Saúde').loja).toBe('Pharmacy');
    expect(cupomDaLoja('trabalho', 'Trabalho').loja).toBe('Studio 5');
    expect(cupomDaLoja('mercado', 'Mercado')).toEqual({ loja: 'Fresh Market', titulo: ['Compra', 'feita!'], carimbo: 'PAGO' });
    expect(cupomDaLoja('estacao', 'Estação')).toEqual({ loja: 'Maple Station', titulo: ['Bilhete', 'na mão!'], carimbo: 'VÁLIDO' });
    expect(cupomDaLoja('aeroporto', 'Aeroporto')).toEqual({ loja: 'Aeroporto', titulo: ['História', 'concluída!'], carimbo: 'FEITO' });
  });

  it('uma linha por interação, com o termo errado (pelo servidor) marcado para revisar', () => {
    expect(itensDoCupom(passos, ['How Much '])).toEqual([
      { termo: 'latte', certo: true }, { termo: 'how much', certo: false }, { termo: 'here you are', certo: true },
    ]);
  });

  it('conta as falas encenadas, inclusive as falas seguintes', () => {
    expect(contarFalas(passos)).toBe(3);
  });
});

describe('cartão fidelidade', () => {
  it('com o XP total, mostra o cartão atual e os grãos ganhos nesta história', () => {
    expect(graosDoCartao(40, 140)).toEqual({ cheios: 4, novos: 4, legenda: '1 grão a cada 10 XP · 140 XP na rua' });
    expect(graosDoCartao(30, 175)).toMatchObject({ cheios: 7, novos: 3 });
    expect(graosDoCartao(30, 200)).toMatchObject({ cheios: 10, novos: 3 });
  });

  it('virando o cartão, só conta os grãos do cartão novo', () => {
    expect(graosDoCartao(40, 120)).toMatchObject({ cheios: 2, novos: 2 });
  });

  it('sem o XP total (ou inconsistente), usa só o XP desta história, até um cartão cheio', () => {
    expect(graosDoCartao(40, null)).toEqual({ cheios: 4, novos: 4, legenda: '1 grão a cada 10 XP desta visita' });
    expect(graosDoCartao(150, null)).toMatchObject({ cheios: 10 });
    expect(graosDoCartao(40, 10)).toMatchObject({ cheios: 4, novos: 4 });
  });
});

describe('pra levar no bolso', () => {
  it('o vocabulário com os termos errados marcados; termo errado fora do vocabulário entra no fim', () => {
    const vocabulario = historia().conteudo.vocabulario;
    expect(palavrasParaLevar(vocabulario, ['how much', 'receipt', 'Receipt'])).toEqual([
      { en: 'latte', pt: 'café com leite', revisar: false },
      { en: 'how much', pt: 'quanto custa', revisar: true },
      { en: 'receipt', pt: null, revisar: true },
    ]);
  });
});

describe('texto do resumo', () => {
  it('fala dos personagens na terceira pessoa, sem "você"', () => {
    const textos = [textoDoResumo(3, 3, 'Marcus'), textoDoResumo(2, 3, 'Marcus'), textoDoResumo(1, 3, 'Marcus'), textoDoResumo(0, 3, 'Marcus'), textoDoResumo(0, 0, null)];
    expect(textos[0]).toBe('Zero tropeço. Marcus entendeu tudo de primeira.');
    expect(textos[1]).toContain('Um tropeço no caminho.');
    expect(textos[2]).toContain('2 tropeços no caminho.');
    expect(textos[3]).toContain('Visita difícil.');
    textos.forEach(texto => expect(texto).not.toMatch(/\bvocê\b/i));
  });
});

describe('montarResumo', () => {
  it('mostra os números do servidor: acertos, total, XP e o cartão com o XP total', () => {
    const resumo = montarResumo(dados());

    expect(resumo.querySelector('h1')?.textContent).toBe('Conta fechada!');
    expect(resumo.querySelector('.cupom-loja')?.textContent).toBe('Maple Café');
    expect(resumo.querySelector('.cupom-sub')?.textContent).toBe('O primeiro café · 9h05');
    expect(resumo.querySelector('.resumo-acertos')?.textContent).toBe('2 de 3');
    expect(resumo.querySelector('.resumo-xp')?.textContent).toBe('+40 XP');
    expect(resumo.querySelectorAll('.graos i.cheio')).toHaveLength(4);
    expect(resumo.querySelector('.graos')?.getAttribute('aria-label')).toBe('Cartão fidelidade: 4 de 10 grãos, 4 nesta visita');
    expect([...resumo.querySelectorAll('.cupom-itens .erro')].map(b => b.closest('li')?.querySelector('span')?.textContent)).toEqual(['how much']);
  });

  it('marca os termos errados em "Pra levar no bolso"', () => {
    const revisar = [...montarResumo(dados()).querySelectorAll('.palavra.revisar b')].map(b => b.textContent);
    expect(revisar).toEqual(['how much']);
  });

  it('"Voltar pra rua" vai para a rua e "Pedir de novo" joga a mesma história pelo id', () => {
    const resumo = montarResumo(dados());
    expect(resumo.querySelector('.resumo-voltar')?.getAttribute('href')).toBe('/');
    expect(resumo.querySelector('.resumo-repetir')?.getAttribute('href')).toBe('/historia.html?id=42');
    expect(resumo.querySelector('.marca')?.getAttribute('aria-label')).toBe('Maple Street, voltar pra rua');
  });

  it('sem salvar (registro falhou): sem XP, sem cartão e sem carimbo, com o aviso e "Tentar de novo"', () => {
    const tentar = vi.fn();
    const resumo = montarResumo(dados({ xpGanho: undefined, xpTotal: undefined }), tentar);

    expect(resumo.querySelector('.resumo-xp')?.textContent).toBe('0 XP');
    expect(resumo.querySelector('.cartao-fidelidade')).toBeNull();
    expect(resumo.querySelector('.pago')).toBeNull();
    expect(resumo.querySelector('[role="alert"]')?.textContent).toContain('Não foi possível salvar o resultado.');
    expect(resumo.querySelector('.resumo-repetir')).toBeNull();
    resumo.querySelector<HTMLButtonElement>('.resumo-tentar')!.click();
    expect(tentar).toHaveBeenCalledOnce();
  });

  it('não interpreta HTML vindo da API', () => {
    const comHtml = historia();
    comHtml.conteudo.tituloPt = '<b>x</b>';
    comHtml.conteudo.vocabulario = [{ en: '<i>y</i>', pt: 'z', reforco: false }];
    const resumo = montarResumo(dados({ historia: comHtml, termosErrados: ['<i>y</i>'] }));
    expect(resumo.querySelector('.cupom-sub b, .palavra i')).toBeNull();
    expect(resumo.querySelector('.palavra b')?.textContent).toBe('<i>y</i>');
  });

  it('põe a dupla da história (protagonista e quem atende) para acenar', () => {
    const codigos = [...montarResumo(dados()).querySelectorAll<SVGElement>('.resumo-dupla svg[data-personagem]')].map(svg => svg.dataset.personagem);
    expect(codigos).toEqual(['lia', 'marcus']);
  });

  it('numa história do Noah, a dupla é o Noah e quem atende (entrega 20)', () => {
    const doNoah = { ...historia(), protagonista: { codigo: 'noah', nome: 'Noah' }, personagens: [{ codigo: 'noah', nome: 'Noah', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }] };
    const resumo = montarResumo(dados({ historia: doNoah }));
    expect([...resumo.querySelectorAll<SVGElement>('.resumo-dupla svg[data-personagem]')].map(svg => svg.dataset.personagem)).toEqual(['noah', 'marcus']);
    expect(resumo.textContent).not.toContain('Lia');
  });
});

describe('cupom das lojas da Maple Avenue (B1)', () => {
  it('hotel, agência, clínica e apartamento têm nome, título e carimbo próprios', () => {
    expect(cupomDaLoja('hotel', 'Hotel')).toEqual({ loja: 'Avenue Hotel', titulo: ['Check-in', 'feito!'], carimbo: 'VIP' });
    expect(cupomDaLoja('entrevista', 'Entrevista de emprego').titulo).toEqual(['Entrevista', 'encerrada!']);
    expect(cupomDaLoja('consulta', 'Consulta médica').titulo).toEqual(['Consulta', 'encerrada!']);
    expect(cupomDaLoja('apartamento', 'Alugar apartamento').titulo).toEqual(['Contrato', 'assinado!']);
    const resumo = montarResumo({ ...dados(), historia: historia('hotel', 'Hotel') });
    expect(resumo.querySelector('h1')!.textContent).toBe('Check-in feito!');
    expect(resumo.querySelector('.cupom-loja')!.textContent).toBe('Avenue Hotel');
  });
});

describe('cupom das lojas da Maple Heights (B2)', () => {
  it('redação, associação, escritório e cineclube têm nome, título e carimbo curtos próprios', () => {
    expect(cupomDaLoja('jornal', 'Redação do jornal')).toEqual({ loja: 'Heights Gazette', titulo: ['Matéria', 'publicada!'], carimbo: 'CAPA' });
    expect(cupomDaLoja('assembleia', 'Associação de moradores').titulo).toEqual(['Assembleia', 'encerrada!']);
    expect(cupomDaLoja('escritorio', 'Escritório').titulo).toEqual(['Reunião', 'encerrada!']);
    expect(cupomDaLoja('cineclube', 'Cineclube').titulo).toEqual(['Sessão', 'encerrada!']);
    for (const codigo of ['jornal', 'assembleia', 'escritorio', 'cineclube']) expect(cupomDaLoja(codigo, '').carimbo.length, codigo).toBeLessThanOrEqual(5);
  });
});

describe('tradução só no resumo (B2, ADR 019)', () => {
  const doB2 = (): Historia => ({
    ...historia('jornal', 'Redação do jornal'),
    nivel: { codigo: 'B2', nome: 'Intermediário superior', bairro: 'Maple Heights' },
    ajuda: {
      perguntasEmIngles: true, traducaoEscondida: true, devagarSoDepoisDeOuvir: true, escutaFraseInteira: true,
      traducaoSoNoResumo: true, escutaFalaInteira: true, narracaoEmIngles: true,
    },
  });

  it('falasTraduzidas lista as falas ditas (inclusive as seguintes de "Sua vez" e "Completar") com o nome e a tradução', () => {
    const falas = falasTraduzidas(doB2());
    expect(falas).toHaveLength(3);
    expect(falas[0]).toEqual({ nome: 'Marcus', protagonista: false, en: 'Hi!', pt: 'Oi!' });
  });

  it('o resumo do B2 mostra a conversa traduzida, em inglês e em português, com a língua marcada', () => {
    const secao = montarResumo({ ...dados(), historia: doB2() }).querySelector<HTMLElement>('.conversa-traduzida')!;
    expect(secao.getAttribute('aria-labelledby')).toBe('resumo-conversa');
    expect(secao.querySelector('h2')!.textContent).toBe('A conversa traduzida');
    const itens = [...secao.querySelectorAll('ol.conversa-falas > li')];
    expect(itens).toHaveLength(3);
    expect(itens[0].querySelector('.conversa-en')!.getAttribute('lang')).toBe('en');
    expect(itens[0].querySelector('.conversa-pt')!.getAttribute('lang')).toBe('pt-BR');
    expect(itens[0].textContent).toContain('Oi!');
  });

  it('no A2 e no B1 o resumo não traz a conversa traduzida', () => {
    expect(montarResumo(dados()).querySelector('.conversa-traduzida')).toBeNull();
  });
});
