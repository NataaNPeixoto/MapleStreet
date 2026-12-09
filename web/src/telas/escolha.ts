import type { ResultadoDaEscolha } from '../api/cliente';
import type { PersonagemResumo } from '../api/tipos';
import { montarFundos } from '../rua/cena';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { apresentacaoDoProtagonista, LIA, textosDoProtagonista } from '../util/protagonista';
import { montarElencoAnimado, type PersonagemDecorativo } from './elenco-animado';

/**
 * "Quem vai se mudar para a Maple Street?" (entrega 20, ADR 021): os protagonistas lado a lado — figura animada do
 * kit, nome, uma frase e o botão de escolha. Abre sozinha na rua de uma conta nova (`modo: 'inicial'`, a escolha
 * pendente) e pelo menu da conta, "Trocar de protagonista" (`modo: 'troca'`, com o atual marcado).
 *
 * É um diálogo modal (`role="dialog"`, o resto da página `inert`, foco preso dentro, Esc fecha). Fechar sem escolher
 * na abertura inicial fica com a Lia (o front manda `lia` para tirar a pendência); na troca, só fecha.
 */
export type ModoDaEscolha = 'inicial' | 'troca';

/** O protagonista que fica quando a pessoa fecha a escolha inicial sem escolher. */
export const PROTAGONISTA_PADRAO = LIA;

const SETA = `<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span>`;

export interface OpcoesDaEscolha {
  protagonistas: PersonagemResumo[];
  /** O protagonista atual da conta (marcado na troca). */
  atual: PersonagemResumo;
  modo: ModoDaEscolha;
}

function textoDoBotao(protagonista: PersonagemResumo, { atual, modo }: OpcoesDaEscolha): string {
  const { oNome } = textosDoProtagonista(protagonista);
  if (modo === 'inicial') return `Mudar com ${oNome}`;
  return protagonista.codigo === atual.codigo ? `Continuar com ${oNome}` : `Trocar para ${oNome}`;
}

function montarOpcao(protagonista: PersonagemResumo, opcoes: OpcoesDaEscolha): string {
  const codigo = escaparHtml(protagonista.codigo);
  const atual = opcoes.modo === 'troca' && protagonista.codigo === opcoes.atual.codigo;
  return `
          <li class="escolha-opcao${atual ? ' atual' : ''}" data-protagonista="${codigo}">
            <div class="escolha-figura" aria-hidden="true">
              <span class="escolha-chao"></span>
              <svg data-personagem="${codigo}" focusable="false"></svg>
            </div>
            ${atual ? '<span class="selo escolha-selo">Mora aqui</span>' : ''}
            <h3 id="escolha-nome-${codigo}">${escaparHtml(protagonista.nome)}</h3>
            <p id="escolha-frase-${codigo}">${escaparHtml(apresentacaoDoProtagonista(protagonista))}</p>
            <button type="button" class="botao${atual ? ' botao-papel' : ''}" data-escolher="${codigo}" aria-pressed="${atual}"
              aria-describedby="escolha-frase-${codigo}">${escaparHtml(textoDoBotao(protagonista, opcoes))}${SETA}</button>
          </li>`;
}

/** A marcação da escolha (pura). */
export function montarEscolha(opcoes: OpcoesDaEscolha): string {
  const { modo, atual } = opcoes;
  const padrao = textosDoProtagonista(PROTAGONISTA_PADRAO);
  const texto = modo === 'inicial'
    ? 'Escolha quem vai morar na rua e conversar com os vizinhos nas histórias. Dá para trocar depois, no menu da conta.'
    : `Hoje quem mora aqui é ${textosDoProtagonista(atual).oNome}. Trocar não apaga nada: XP, degraus, lugares e palavras continuam seus.`;
  const fechar = modo === 'inicial' ? `Fechar e ficar com ${padrao.oNome}` : 'Fechar sem trocar';
  return `
    <div class="escolha-fundo" aria-hidden="true">
      <div class="ceu-camada ceu-manha"></div><div class="ceu-camada ceu-tarde"></div>
      <div class="ceu-camada ceu-entardecer"></div><div class="ceu-camada ceu-noite"></div>
      <div class="escolha-skyline">${montarFundos(1600).fundo.replace('xMinYMax slice', 'xMidYMax slice')}</div>
      <div class="escolha-calcada"></div>
    </div>
    <button type="button" class="escolha-fechar" data-acao="fechar-escolha" aria-label="${escaparHtml(fechar)}">${ICONES.x}</button>
    <div class="escolha-envelope">
      <span class="olho">${modo === 'inicial' ? 'Dia da mudança' : 'Trocar de protagonista'}</span>
      <h2 id="escolha-titulo">Quem vai se mudar para a <em>Maple Street?</em></h2>
      <p id="escolha-texto" class="escolha-texto">${escaparHtml(texto)}</p>
      <ul class="escolha-opcoes" aria-label="Protagonistas">${opcoes.protagonistas.map(p => montarOpcao(p, opcoes)).join('')}
      </ul>
      <p class="escolha-erro" role="alert" hidden></p>
      ${modo === 'inicial' ? `<button type="button" class="escolha-depois" data-acao="fechar-escolha">Decidir depois · fico com ${escaparHtml(padrao.oNome)}</button>` : ''}
    </div>`;
}

export interface DependenciasDaEscolha extends OpcoesDaEscolha {
  /** `PUT /api/conta/protagonista` (na página, `escolherProtagonista` do cliente). */
  escolher: (codigo: string) => Promise<ResultadoDaEscolha>;
  /**
   * Depois do `204`: `trocou` diz se o protagonista mudou (na página, recarrega a rua com o novo). Também é chamado
   * quando a escolha inicial é fechada sem escolher (com a Lia).
   */
  aoConcluir: (codigo: string, trocou: boolean) => void;
  /** Depois de fechar (com ou sem escolha); o foco já voltou para quem abriu. */
  aoFechar?: () => void;
  movimentoReduzido?: boolean;
}

export interface EscolhaAberta {
  elemento: HTMLElement;
  /** Fecha como o botão de fechar (na abertura inicial, fica com a Lia). */
  fechar: () => Promise<void>;
  /** A chamada à API em andamento, se houver. */
  escolhendo: () => Promise<void> | null;
}

const SELETOR_FOCAVEL = 'button, a[href]';

/**
 * Abre a escolha por cima da página (no `document.body`): o resto fica `inert`, o foco vai para a primeira opção (ou
 * a do protagonista atual, na troca) e fica preso no diálogo. Escolher chama a API uma vez só ("Arrumando a
 * mudança…"); um erro volta como mensagem (`role="alert"`) e os botões se soltam.
 */
export function abrirEscolha(dependencias: DependenciasDaEscolha): EscolhaAberta {
  const { modo, atual, escolher, aoConcluir, aoFechar } = dependencias;
  const quemAbriu = document.activeElement instanceof HTMLElement ? document.activeElement : null;
  const elemento = document.createElement('div');
  elemento.className = `escolha escolha-${modo}`;
  elemento.setAttribute('role', 'dialog');
  elemento.setAttribute('aria-modal', 'true');
  elemento.setAttribute('aria-labelledby', 'escolha-titulo');
  elemento.setAttribute('aria-describedby', 'escolha-texto');
  elemento.innerHTML = montarEscolha(dependencias);

  const inertes = [...document.body.children].filter(filho => filho instanceof HTMLElement && !filho.inert) as HTMLElement[];
  inertes.forEach(filho => { filho.inert = true; });
  document.body.append(elemento);
  document.documentElement.classList.add('com-escolha');

  // Os personagens precisam do SVG já visível para medir os pontos de giro.
  const atores = new Map<string, PersonagemDecorativo>();
  montarElencoAnimado(elemento, { movimentoReduzido: dependencias.movimentoReduzido }).forEach((ator, indice) => {
    const codigo = dependencias.protagonistas[indice]?.codigo;
    if (!codigo) return;
    ator.personagem.definirOlharPadrao(indice === 0 ? [3, 0] : [-3, 0]);
    atores.set(codigo, ator);
  });
  const lado = (codigo: string) => (dependencias.protagonistas.findIndex(p => p.codigo === codigo) === 0 ? 'direito' : 'esquerdo');
  atores.forEach((ator, codigo) => ator.acenarDepoisDe(500 + 500 * dependencias.protagonistas.findIndex(p => p.codigo === codigo), lado(codigo)));

  const botoes = [...elemento.querySelectorAll<HTMLButtonElement>('[data-escolher]')];
  const erro = elemento.querySelector<HTMLElement>('.escolha-erro')!;
  let emAndamento: Promise<void> | null = null;
  let fechada = false;

  const encerrar = () => {
    if (fechada) return;
    fechada = true;
    document.removeEventListener('keydown', aoTeclar, true);
    atores.forEach(ator => ator.personagem.destruir());
    elemento.remove();
    inertes.forEach(filho => { filho.inert = false; });
    document.documentElement.classList.remove('com-escolha');
    quemAbriu?.focus();
    aoFechar?.();
  };

  const ocupar = (ocupado: boolean, codigo?: string) => {
    elemento.setAttribute('aria-busy', String(ocupado));
    // aria-disabled (e não disabled) para o foco não se perder; um segundo clique é ignorado por `iniciar`.
    elemento.querySelectorAll<HTMLButtonElement>('button').forEach(botao => {
      if (ocupado) botao.setAttribute('aria-disabled', 'true');
      else botao.removeAttribute('aria-disabled');
    });
    const escolhido = codigo ? botoes.find(botao => botao.dataset.escolher === codigo) : undefined;
    if (ocupado && escolhido) escolhido.innerHTML = `Arrumando a mudança…${SETA}`;
    if (!ocupado) {
      for (const botao of botoes) {
        const protagonista = dependencias.protagonistas.find(p => p.codigo === botao.dataset.escolher)!;
        botao.innerHTML = `${escaparHtml(textoDoBotao(protagonista, dependencias))}${SETA}`;
      }
    }
  };

  const confirmar = async (codigo: string): Promise<void> => {
    erro.hidden = true;
    erro.textContent = '';
    ocupar(true, codigo);
    atores.get(codigo)?.personagem.comemorar();
    const resultado = await escolher(codigo);
    if (resultado.ok) {
      const trocou = codigo !== atual.codigo;
      encerrar();
      aoConcluir(codigo, trocou);
      return;
    }
    ocupar(false);
    erro.hidden = false;
    erro.textContent = resultado.mensagem;
    botoes.find(botao => botao.dataset.escolher === codigo)?.focus();
  };

  const iniciar = (acao: () => Promise<void>) => {
    if (emAndamento || fechada) return emAndamento ?? Promise.resolve();
    emAndamento = acao().finally(() => { emAndamento = null; });
    return emAndamento;
  };

  const escolherOuFechar = (codigo: string) => iniciar(async () => {
    // Na troca, o protagonista atual só fecha (nada muda).
    if (modo === 'troca' && codigo === atual.codigo) {
      encerrar();
      return;
    }
    await confirmar(codigo);
  });

  const fechar = () => iniciar(async () => {
    if (modo === 'troca') {
      encerrar();
      return;
    }
    // Fechar a escolha inicial fica com a Lia: grava para não perguntar de novo; se a API falhar, a rua pergunta na
    // próxima visita (a pendência continua no servidor).
    ocupar(true);
    const resultado = await escolher(PROTAGONISTA_PADRAO.codigo);
    encerrar();
    if (resultado.ok) aoConcluir(PROTAGONISTA_PADRAO.codigo, PROTAGONISTA_PADRAO.codigo !== atual.codigo);
  });

  elemento.addEventListener('click', evento => {
    const alvo = evento.target as HTMLElement;
    const botao = alvo.closest<HTMLButtonElement>('[data-escolher]');
    if (botao) {
      void escolherOuFechar(botao.dataset.escolher!);
      return;
    }
    const botaoFechar = alvo.closest<HTMLButtonElement>('[data-acao="fechar-escolha"]');
    if (botaoFechar) void fechar();
  });

  // Passar o mouse ou o foco por um protagonista: ele acena.
  for (const opcao of elemento.querySelectorAll<HTMLElement>('.escolha-opcao')) {
    const codigo = opcao.dataset.protagonista!;
    const acenar = () => atores.get(codigo)?.acenarDepoisDe(0, lado(codigo));
    opcao.addEventListener('pointerenter', acenar);
    opcao.addEventListener('focusin', acenar);
  }

  function aoTeclar(evento: KeyboardEvent): void {
    if (evento.key === 'Escape') {
      evento.preventDefault();
      if (!emAndamento) void fechar();
      return;
    }
    if (evento.key !== 'Tab') return;
    const focaveis = [...elemento.querySelectorAll<HTMLElement>(SELETOR_FOCAVEL)];
    if (focaveis.length === 0) {
      evento.preventDefault();
      return;
    }
    const primeiro = focaveis[0];
    const ultimo = focaveis[focaveis.length - 1];
    const ativo = document.activeElement;
    if (evento.shiftKey && (ativo === primeiro || !elemento.contains(ativo))) {
      evento.preventDefault();
      ultimo.focus();
    } else if (!evento.shiftKey && (ativo === ultimo || !elemento.contains(ativo))) {
      evento.preventDefault();
      primeiro.focus();
    }
  }
  document.addEventListener('keydown', aoTeclar, true);

  const foco = botoes.find(botao => botao.getAttribute('aria-pressed') === 'true') ?? botoes[0];
  foco?.focus();

  return { elemento, fechar, escolhendo: () => emAndamento };
}
