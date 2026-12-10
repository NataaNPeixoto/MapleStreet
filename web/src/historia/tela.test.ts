// @vitest-environment happy-dom
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type { Historia, Passo, ResultadoDaTentativa } from '../api/tipos';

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
vi.mock('../api/cliente', () => ({ registrarTentativa: vi.fn(), obterInicio: vi.fn() }));
vi.mock('../telas/elenco-animado', () => ({ montarElencoAnimado: () => [] }));
vi.mock('./palco', () => {
  const personagem = { definirExpressao() {}, comemorar() {}, lamentar() {} };
  return { Palco: class { protagonista = personagem; personagem() { return personagem; } marcarFalante() {} } };
});

const { TelaDaHistoria, descreverCena } = await import('./tela');
const cliente = await import('../api/cliente');

const escuta: Passo = { tipo: 'escuta', termo: 'latte', pergunta: 'O que ela pediu?', opcoes: ['Latte', 'Chá', 'Água'], correta: 0, falante: 'marcus', audio: 'One latte, please.' };
const compreensao: Passo = { tipo: 'compreensao', termo: 'cafe', pergunta: 'Onde estão?', opcoes: ['Café', 'Escola', 'Casa'], correta: 0 };

function historiaCom(...passos: Passo[]): Historia {
  return {
    id: 1, titulo: 'T', tema: { codigo: 'cafe', nome: 'Café', totalDeDegraus: 3 }, degrau: { ordem: 2, nome: 'Escolher' },
    personagens: [{ codigo: 'lia', nome: 'Lia', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }],
    conteudo: { titulo: 'T', tituloPt: 'T', situacao: '', passos: [...passos, compreensao], vocabulario: [] },
    nivel: { codigo: 'A2', nome: 'Básico', bairro: 'Maple Street' },
    ajuda: { perguntasEmIngles: false, traducaoEscondida: false, devagarSoDepoisDeOuvir: false, escutaFraseInteira: false },
    jaJogada: false, novaEmPreparo: false,
  };
}

/** O resultado do servidor: sem avanço no lugar, a não ser que `extra` diga. */
const resultado = (extra: Partial<ResultadoDaTentativa> = {}): ResultadoDaTentativa => ({
  acertos: 1, totalDeInteracoes: 1, xpGanho: 30, termosErrados: [], degrauConcluido: null, proximoDegrau: null, lugarConcluido: false, ...extra,
});

let agora = 0;
const botao = () => document.querySelector<HTMLButtonElement>('.botao-principal')!;
/** Clica no botão principal depois da janela de proteção de 350 ms. */
const clicarNoPrincipal = () => { agora += 400; botao().click(); };
const esvaziarPromessas = () => new Promise<void>(resolver => setTimeout(resolver, 0));

function abrir(historia: Historia, opcoes: { avisarSeJaJogada?: boolean; sorteio?: () => number } = {}) {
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

    expect(aviso()!.textContent).toContain('Você já jogou esta história. Estamos preparando uma nova. Quer jogar esta de novo enquanto isso?');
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

describe('TelaDaHistoria: barra do topo', () => {
  it('mostra o lugar e o degrau da história ("Degrau 2 de 3 · Escolher")', () => {
    abrir(historiaCom());
    const lugar = document.querySelector<HTMLElement>('.barra-superior .barra-lugar')!;
    expect(lugar.textContent).toBe('Café · Degrau 2 de 3 · Escolher');
    expect(lugar.querySelector('b')!.textContent).toBe('Café');
    expect(document.querySelector('.barra-meio [role="progressbar"]')).not.toBeNull();
  });

  it('escapa o nome do lugar e do degrau', () => {
    const historia = historiaCom();
    abrir({ ...historia, tema: { ...historia.tema, nome: '<i>C</i>' }, degrau: { ordem: 1, nome: '<u>D</u>' } });
    const lugar = document.querySelector<HTMLElement>('.barra-lugar')!;
    expect(lugar.querySelector('i, u')).toBeNull();
    expect(lugar.textContent).toBe('<i>C</i> · Degrau 1 de 3 · <u>D</u>');
  });
});

describe('doTema', () => {
  it('usa "da" para a Saúde e a Estação e "do" para os demais', async () => {
    const { doTema } = await import('./aviso');
    expect(doTema({ codigo: 'cafe', nome: 'Café', totalDeDegraus: 3 })).toBe('do Café');
    expect(doTema({ codigo: 'saude', nome: 'Saúde e farmácia', totalDeDegraus: 3 })).toBe('da Saúde e farmácia');
    expect(doTema({ codigo: 'mercado', nome: 'Mercado', totalDeDegraus: 3 })).toBe('do Mercado');
    expect(doTema({ codigo: 'estacao', nome: 'Estação', totalDeDegraus: 3 })).toBe('da Estação');
  });
});

describe('TelaDaHistoria: rodapé depois de verificar', () => {
  beforeEach(() => {
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
  });
  afterEach(() => vi.restoreAllMocks());

  const mensagem = () => document.querySelector<HTMLElement>('.rodape-mensagem')!;

  it('no acerto, fica verde com "Muito bem!" e carimba "certo!"', () => {
    abrir(historiaCom());
    clicarNoPrincipal(); // Começar -> compreensão
    document.querySelectorAll<HTMLButtonElement>('.opcao')[0].click();
    clicarNoPrincipal(); // Verificar

    expect(document.querySelector('.rodape')!.classList.contains('rodape-acertou')).toBe(true);
    expect(mensagem().getAttribute('role')).toBe('status');
    expect(mensagem().querySelector('strong')?.textContent).toBe('Muito bem!');
    expect(document.querySelector('.interacao .carimbo')?.textContent).toBe('certo!');
    expect(botao().textContent).toBe('Continuar');
  });

  it('no erro, fica vermelho com "Quase!" e a resposta certa', () => {
    abrir(historiaCom());
    clicarNoPrincipal();
    document.querySelectorAll<HTMLButtonElement>('.opcao')[1].click();
    clicarNoPrincipal();

    expect(document.querySelector('.rodape')!.classList.contains('rodape-errou')).toBe(true);
    expect(mensagem().querySelector('strong')?.textContent).toBe('Quase!');
    expect(mensagem().textContent).toContain('Resposta certa: “Café”. Essa volta nas próximas histórias.');
    expect(document.querySelector('.interacao .carimbo')?.textContent).toBe('quase!');
  });

  it('o palco diz o lugar e quem está nele', () => {
    expect(descreverCena(historiaCom())).toBe('Café, com Lia e Marcus');
    expect(descreverCena({ ...historiaCom(), personagens: [{ codigo: 'noah', nome: 'Noah', protagonista: true }, { codigo: 'marcus', nome: 'Marcus', protagonista: false }] }))
      .toBe('Café, com Noah e Marcus');
  });
});

describe('TelaDaHistoria: resumo', () => {
  beforeEach(() => {
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
    vi.mocked(cliente.registrarTentativa).mockReset();
    vi.mocked(cliente.obterInicio).mockReset();
  });
  afterEach(() => vi.restoreAllMocks());

  /** Responde a única interação (certa) e chega ao fim da história. */
  async function terminar() {
    abrir(historiaCom());
    clicarNoPrincipal(); // Começar -> compreensão
    document.querySelectorAll<HTMLButtonElement>('.opcao')[0].click();
    clicarNoPrincipal(); // Verificar
    await esvaziarPromessas(); // o Continuar libera quando nada está tocando
    clicarNoPrincipal(); // Continuar -> fim
    await esvaziarPromessas();
    await esvaziarPromessas();
  }

  it('mostra os números do servidor e o cartão com o XP total, por cima da tela inerte', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado());
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 230 } as Awaited<ReturnType<typeof cliente.obterInicio>>);

    await terminar();

    const resumo = document.querySelector<HTMLElement>('.resumo')!;
    expect(resumo.querySelector('.resumo-xp')?.textContent).toBe('+30 XP');
    expect(resumo.querySelector('.resumo-acertos')?.textContent).toBe('1 de 1');
    expect(resumo.querySelector('.cartao-fidelidade b')?.textContent).toBe('3 de 10');
    expect(document.activeElement).toBe(resumo.querySelector('#resumo-titulo'));
    expect(document.querySelector<HTMLElement>('.rodape')!.inert).toBe(true);
    expect(resumo.inert).toBe(false);
  });

  it('com as opções embaralhadas, mostra a ordem sorteada e envia o índice do conteúdo original', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado());
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 230 } as Awaited<ReturnType<typeof cliente.obterInicio>>);
    abrir(historiaCom(), { sorteio: () => 0 });
    clicarNoPrincipal(); // Começar -> compreensão

    const opcoes = [...document.querySelectorAll<HTMLButtonElement>('.opcao')];
    expect(opcoes.map(opcao => opcao.textContent)).toEqual([expect.stringContaining('Escola'), expect.stringContaining('Casa'), expect.stringContaining('Café')]);
    opcoes[2].click(); // "Café", a certa (índice 0 no conteúdo)
    clicarNoPrincipal(); // Verificar
    await esvaziarPromessas();
    clicarNoPrincipal(); // Continuar -> fim
    await esvaziarPromessas();
    await esvaziarPromessas();

    expect(vi.mocked(cliente.registrarTentativa).mock.calls[0][1].respostas).toEqual([{ indiceDoPasso: 0, opcao: 0, texto: null }]);
  });

  it('sem avanço no lugar, o resumo não tem destaque de degrau', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado());
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 230 } as Awaited<ReturnType<typeof cliente.obterInicio>>);
    await terminar();
    expect(document.querySelector('.resumo-avanco')).toBeNull();
  });

  it('quando a tentativa conclui o degrau, o resumo destaca "Degrau concluído!" e o próximo', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado({
      degrauConcluido: { ordem: 2, nome: 'Escolher' }, proximoDegrau: { ordem: 3, nome: 'Resolver' },
    }));
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 230 } as Awaited<ReturnType<typeof cliente.obterInicio>>);
    await terminar();
    const destaque = document.querySelector<HTMLElement>('.resumo .resumo-avanco')!;
    expect(destaque.getAttribute('role')).toBe('status');
    expect(destaque.querySelector('strong')!.textContent).toBe('Degrau concluído!');
    expect(destaque.textContent).toContain('Próximo: Resolver');
  });

  it('sem a tela inicial, o cartão usa só o XP da história', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado());
    vi.mocked(cliente.obterInicio).mockRejectedValue(new Error('fora do ar'));

    await terminar();

    expect(document.querySelector('.cartao-fidelidade p')?.textContent).toBe('1 grão a cada 10 XP desta visita');
  });

  it('se o registro falha, mostra o placar do motor e "Tentar de novo" troca o resumo sem duplicar', async () => {
    vi.mocked(cliente.registrarTentativa)
      .mockRejectedValueOnce(new Error('rede'))
      .mockResolvedValueOnce(resultado());
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 30 } as Awaited<ReturnType<typeof cliente.obterInicio>>);

    await terminar();
    expect(document.querySelector('.resumo [role="alert"]')).not.toBeNull();
    expect(document.querySelector('.resumo-xp')?.textContent).toBe('0 XP');

    document.querySelector<HTMLButtonElement>('.resumo-tentar')!.click();
    await esvaziarPromessas();
    await esvaziarPromessas();

    expect(cliente.registrarTentativa).toHaveBeenCalledTimes(2);
    expect(document.querySelectorAll('.resumo')).toHaveLength(1);
    expect(document.querySelector('.resumo-xp')?.textContent).toBe('+30 XP');
    expect(document.querySelector('.resumo [role="alert"]')).toBeNull();
  });

  it('com o resumo aberto, o Enter não aciona o botão escondido atrás dele', async () => {
    vi.mocked(cliente.registrarTentativa).mockResolvedValue(resultado());
    vi.mocked(cliente.obterInicio).mockResolvedValue({ xpTotal: 30 } as Awaited<ReturnType<typeof cliente.obterInicio>>);
    await terminar();

    const clique = vi.fn();
    botao().addEventListener('click', clique);
    agora += 400;
    document.body.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter', bubbles: true }));
    expect(clique).not.toHaveBeenCalled();
  });
});

describe('TelaDaHistoria: ajuda do nível (B1, ADR 018)', () => {
  beforeEach(() => {
    falasPendentes.length = 0;
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
  });
  afterEach(() => vi.restoreAllMocks());

  const falaDaSofia: Passo = { tipo: 'fala', falante: 'marcus', emocao: 'neutra', trechos: [{ en: 'Welcome to the hotel.', pt: 'Bem-vinda ao hotel.' }] };
  const doB1 = (ajuda: Partial<Historia['ajuda']>): Historia => {
    const historia = historiaCom(falaDaSofia);
    return {
      ...historia,
      nivel: { codigo: 'B1', nome: 'Intermediário', bairro: 'Maple Avenue' },
      ajuda: { perguntasEmIngles: true, traducaoEscondida: true, devagarSoDepoisDeOuvir: false, escutaFraseInteira: true, ...ajuda },
    };
  };
  const devagar = () => document.querySelector<HTMLButtonElement>('.botao-devagar')!;

  it('com a tradução escondida, tocar no trecho não mostra a tradução; o botão da fala mostra', () => {
    abrir(doB1({}));
    expect(document.querySelector('.abertura-rotulo')!.textContent).toBe('Maple Avenue · Café');
    clicarNoPrincipal(); // Começar -> fala
    const trecho = document.querySelector<HTMLElement>('.fala .trecho')!;
    trecho.click();
    expect(document.querySelector('.traducao')!.classList.contains('visivel')).toBe(false);

    const botao = document.querySelector<HTMLButtonElement>('.fala .botao-traducao')!;
    botao.click();
    expect(document.querySelector<HTMLElement>('.fala .fala-traducao')!.hidden).toBe(false);
    expect(document.querySelector('.fala .fala-traducao')!.textContent).toBe('Bem-vinda ao hotel.');
  });

  it('no A2, tocar no trecho continua mostrando a tradução', () => {
    abrir(historiaCom(falaDaSofia));
    clicarNoPrincipal();
    document.querySelector<HTMLElement>('.fala .trecho')!.click();
    expect(document.querySelector('.traducao')!.textContent).toBe('Bem-vinda ao hotel.');
    expect(document.querySelector('.fala .botao-traducao')).toBeNull();
    expect(devagar().hasAttribute('aria-disabled')).toBe(false);
  });

  it('com o Devagar só depois de ouvir, ele fica travado até a fala tocar uma vez', async () => {
    abrir(doB1({ devagarSoDepoisDeOuvir: true }));
    expect(devagar().getAttribute('aria-disabled')).toBe('true');
    expect(devagar().getAttribute('aria-describedby')).toBe('dica-devagar');
    devagar().click();
    expect(devagar().getAttribute('aria-pressed')).toBe('false');

    clicarNoPrincipal(); // Começar -> fala (tocando)
    expect(falasPendentes).toHaveLength(1);
    expect(devagar().getAttribute('aria-disabled')).toBe('true');

    falasPendentes[0]();
    await esvaziarPromessas();
    expect(devagar().hasAttribute('aria-disabled')).toBe(false);
    devagar().click();
    expect(devagar().getAttribute('aria-pressed')).toBe('true');
  });

  it('sem essa ajuda (B1 de hoje), o Devagar fica livre desde o começo', () => {
    abrir(doB1({ devagarSoDepoisDeOuvir: false }));
    expect(devagar().hasAttribute('aria-disabled')).toBe(false);
    devagar().click();
    expect(devagar().getAttribute('aria-pressed')).toBe('true');
  });
});

describe('TelaDaHistoria: ajuda do B2 (ADR 019)', () => {
  beforeEach(() => {
    falasPendentes.length = 0;
    agora = 1000;
    vi.spyOn(performance, 'now').mockImplementation(() => agora);
  });
  afterEach(() => vi.restoreAllMocks());

  const narracao: Passo = { tipo: 'narracao', texto: 'Lia walks into the newsroom.' };
  const falaDaNora: Passo = { tipo: 'fala', falante: 'marcus', emocao: 'neutra', trechos: [{ en: 'The bridge is closed.', pt: 'A ponte está fechada.' }] };
  const doB2 = (): Historia => ({
    ...historiaCom(narracao, falaDaNora),
    nivel: { codigo: 'B2', nome: 'Intermediário superior', bairro: 'Maple Heights' },
    ajuda: {
      perguntasEmIngles: true, traducaoEscondida: true, devagarSoDepoisDeOuvir: true, escutaFraseInteira: true,
      traducaoSoNoResumo: true, escutaFalaInteira: true, narracaoEmIngles: true,
    },
  });

  it('narração em inglês com lang="en", fala sem tradução nem "ver tradução" e o Devagar travado até ouvir', async () => {
    abrir(doB2());
    expect(document.querySelector('.abertura')!.textContent).toContain('resumo');
    expect(document.querySelector<HTMLButtonElement>('.botao-devagar')!.getAttribute('aria-disabled')).toBe('true');
    clicarNoPrincipal(); // Começar -> narração
    expect(document.querySelector<HTMLElement>('.narracao')!.lang).toBe('en');
    clicarNoPrincipal(); // narração -> fala
    document.querySelector<HTMLElement>('.fala .trecho')!.click();
    expect(document.querySelector('.traducao')!.classList.contains('visivel')).toBe(false);
    expect(document.querySelector('.fala .botao-traducao')).toBeNull();
    expect(document.querySelector('.historico')!.textContent).not.toContain('A ponte está fechada.');
    falasPendentes[0]();
    await esvaziarPromessas();
    expect(document.querySelector<HTMLButtonElement>('.botao-devagar')!.hasAttribute('aria-disabled')).toBe(false);
  });
});

describe('doTema na Maple Avenue', () => {
  it('"da Entrevista de emprego", "da Consulta médica", "do Hotel" e "do Apartamento"', async () => {
    const { doTema } = await import('./aviso');
    expect(doTema({ codigo: 'entrevista', nome: 'Entrevista de emprego', totalDeDegraus: 3 })).toBe('da Entrevista de emprego');
    expect(doTema({ codigo: 'consulta', nome: 'Consulta médica', totalDeDegraus: 3 })).toBe('da Consulta médica');
    expect(doTema({ codigo: 'hotel', nome: 'Hotel', totalDeDegraus: 3 })).toBe('do Hotel');
    expect(doTema({ codigo: 'apartamento', nome: 'Alugar apartamento', totalDeDegraus: 3 })).toBe('do Apartamento');
  });
});
