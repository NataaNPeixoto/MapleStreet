import type { PersonagemResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { PAGINAS } from '../util/navegar';
import { HORAS, ORDEM_DAS_HORAS, type ModoDaHora, type RelogioDaRua } from './hora';

/** Em qual página os controles estão: decide quais pílulas aparecem e qual link leva `aria-current`. */
export type PaginaDosControles = 'apresentacao' | 'entrar' | 'rua' | 'historico';

export interface OpcoesDosControles {
  pagina: PaginaDosControles;
  /** Nome da sessão: com ele aparece o botão da conta (inicial) e o menu com "Sair". */
  nome?: string;
  /** O protagonista da conta (na rua): o menu mostra "Trocar de protagonista · Hoje: Noah". */
  protagonista?: PersonagemResumo;
}

/** No histórico (sem o início carregado), "Trocar de protagonista" leva para a rua com a escolha aberta. */
export const ENDERECO_DA_TROCA = `${PAGINAS.inicio}?trocar=protagonista`;

/** "Trocar de protagonista": na rua, um botão que abre a escolha ali mesmo; nas outras páginas, um link para a rua. */
function montarItemDaTroca(pagina: PaginaDosControles, protagonista?: PersonagemResumo): string {
  const hoje = protagonista ? `<small>Hoje: ${escaparHtml(protagonista.nome)}</small>` : '';
  const rotulo = `${ICONES.trocar}<span class="item-texto">Trocar de protagonista${hoje}</span>`;
  return pagina === 'rua'
    ? `<button type="button" class="item-menu" data-acao="trocar-protagonista">${rotulo}</button>`
    : `<a class="item-menu" href="${ENDERECO_DA_TROCA}">${rotulo}</a>`;
}

/** A inicial do nome, para o "avatar" redondo do botão da conta. */
export function inicialDoNome(nome: string): string {
  return (nome.trim()[0] ?? '?').toUpperCase();
}

const OPCOES_DA_HORA: [ModoDaHora, string, string][] = [
  ['auto', 'Automática (seu relógio)', 'conic-gradient(#FFD9A0 0 25%, #74BDE8 0 50%, #E9685A 0 75%, #141B48 0)'],
  ...ORDEM_DAS_HORAS.map(hora => [hora, HORAS[hora].rotulo, HORAS[hora].cor] as [ModoDaHora, string, string]),
];

function montarSeletorDeHora(): string {
  return `
      <div class="caixa-menu">
        <button type="button" class="pilula botao-hora" aria-haspopup="true" aria-expanded="false" aria-controls="menu-da-hora">
          <span class="icone-hora" aria-hidden="true"></span><span class="rotulo-hora"></span><span class="rotulo-auto"></span>
        </button>
        <div class="menu menu-hora" id="menu-da-hora" role="radiogroup" aria-label="Hora do dia na rua" hidden>
          <p>A rua segue o seu relógio. Quer espiar outra hora?</p>
          ${OPCOES_DA_HORA.map(([modo, rotulo, cor]) => `<button type="button" role="radio" aria-checked="false" data-hora="${modo}"><span class="bolinha" style="background:${cor}"></span>${rotulo}</button>`).join('')}
        </div>
      </div>`;
}

function montarConta(nome: string, pagina: PaginaDosControles, protagonista?: PersonagemResumo): string {
  const seguro = escaparHtml(nome);
  const atual = (alvo: PaginaDosControles) => (alvo === pagina ? ' aria-current="page"' : '');
  return `
      <div class="caixa-menu">
        <button type="button" class="pilula botao-conta" aria-haspopup="true" aria-expanded="false" aria-controls="menu-da-conta" aria-label="Conta de ${seguro}">
          <span class="inicial" aria-hidden="true">${escaparHtml(inicialDoNome(nome))}</span>
        </button>
        <div class="menu menu-conta" id="menu-da-conta" hidden>
          <p>Conectado como <b>${seguro}</b></p>
          <a class="item-menu" href="${PAGINAS.inicio}"${atual('rua')}>${ICONES.casa}A rua</a>
          <a class="item-menu" href="${PAGINAS.historico}"${atual('historico')}>${ICONES.relogio}Seus passeios</a>
          ${montarItemDaTroca(pagina, protagonista)}
          <button type="button" class="item-menu sair" data-acao="sair">${ICONES.sair}<span>Sair</span></button>
        </div>
      </div>`;
}

/**
 * As pílulas do topo: a hora do dia em todas as páginas; na rua, o atalho para os passeios (histórico); no
 * histórico, o atalho para a rua; com sessão, a conta; na apresentação, "Entrar".
 */
export function montarControles({ pagina, nome, protagonista }: OpcoesDosControles): string {
  return `<div class="controles">
      ${montarSeletorDeHora()}
      ${pagina === 'rua' ? `<a class="pilula" href="${PAGINAS.historico}" aria-label="Seus passeios">${ICONES.relogio}<span class="rotulo-longo">Passeios</span></a>` : ''}
      ${pagina === 'historico' ? `<a class="pilula" href="${PAGINAS.inicio}" aria-label="Voltar para a rua">${ICONES.casa}<span class="rotulo-longo">Rua</span></a>` : ''}
      ${nome ? montarConta(nome, pagina, protagonista) : ''}
      ${pagina === 'apresentacao' ? `<a class="pilula pilula-forte" href="${PAGINAS.entrar}?modo=entrar">Entrar</a>` : ''}
    </div>`;
}

export interface DependenciasDosControles {
  relogio: RelogioDaRua;
  /** "Sair" (na página: `sair` do cliente da API). */
  aoSair?: () => Promise<void>;
  /** "Trocar de protagonista" (na rua): abre a escolha; o menu já fechou e o foco voltou para o botão da conta. */
  aoTrocarProtagonista?: () => void;
}

/**
 * Liga os menus do topo: abrir/fechar no botão, fechar com Esc (devolvendo o foco) ou clique fora, setas no
 * seletor de hora; a escolha da hora vai para o `relogio`; "Sair" chama `aoSair` uma vez só.
 */
export function ligarControles(raiz: ParentNode, { relogio, aoSair, aoTrocarProtagonista }: DependenciasDosControles): void {
  const caixas = [...raiz.querySelectorAll<HTMLElement>('.caixa-menu')];
  const pares = caixas.map(caixa => ({
    botao: caixa.querySelector<HTMLButtonElement>(':scope > button')!,
    menu: caixa.querySelector<HTMLElement>('.menu')!,
  }));
  const abrir = (par: (typeof pares)[number], aberto: boolean) => {
    par.menu.hidden = !aberto;
    par.botao.setAttribute('aria-expanded', String(aberto));
  };
  const fecharTodos = (exceto?: (typeof pares)[number]) => pares.forEach(par => { if (par !== exceto) abrir(par, false); });

  for (const par of pares) {
    par.botao.addEventListener('click', () => {
      const abrirAgora = par.menu.hidden === true;
      fecharTodos(par);
      abrir(par, abrirAgora);
      if (abrirAgora) (par.menu.querySelector<HTMLElement>('[aria-checked="true"]') ?? par.menu.querySelector<HTMLElement>('a, button'))?.focus();
    });
  }
  document.addEventListener('keydown', evento => {
    if (evento.key !== 'Escape') return;
    const aberto = pares.find(par => !par.menu.hidden);
    if (!aberto) return;
    abrir(aberto, false);
    aberto.botao.focus();
  });
  document.addEventListener('click', evento => {
    const alvo = evento.target as Node | null;
    for (const par of pares) {
      if (!par.menu.hidden && alvo && !par.botao.contains(alvo) && !par.menu.contains(alvo)) abrir(par, false);
    }
  });

  ligarSeletorDeHora(raiz, relogio, () => {
    const par = pares.find(p => p.menu.classList.contains('menu-hora'));
    if (par) { abrir(par, false); par.botao.focus(); }
  });

  raiz.querySelector<HTMLButtonElement>('[data-acao="trocar-protagonista"]')?.addEventListener('click', () => {
    const conta = pares.find(par => par.menu.classList.contains('menu-conta'));
    if (conta) { abrir(conta, false); conta.botao.focus(); }
    aoTrocarProtagonista?.();
  });

  const botaoSair = raiz.querySelector<HTMLButtonElement>('[data-acao="sair"]');
  botaoSair?.addEventListener('click', () => {
    if (botaoSair.disabled) return;
    botaoSair.disabled = true;
    botaoSair.setAttribute('aria-busy', 'true');
    botaoSair.querySelector('span')!.textContent = 'Saindo…';
    void aoSair?.();
  });
}

function ligarSeletorDeHora(raiz: ParentNode, relogio: RelogioDaRua, aoEscolher: () => void): void {
  const botao = raiz.querySelector<HTMLButtonElement>('.botao-hora');
  const menu = raiz.querySelector<HTMLElement>('.menu-hora');
  if (!botao || !menu) return;
  const opcoes = [...menu.querySelectorAll<HTMLButtonElement>('[role="radio"]')];

  relogio.aoMudar((hora, modo) => {
    botao.querySelector('.icone-hora')!.innerHTML = HORAS[hora].icone;
    botao.querySelector('.rotulo-hora')!.textContent = HORAS[hora].rotulo;
    botao.querySelector('.rotulo-auto')!.textContent = modo === 'auto' ? ' · agora' : ' · espiando';
    botao.setAttribute('aria-label', `Hora do dia na rua: ${HORAS[hora].rotulo}${modo === 'auto' ? ', automática' : ''}. Trocar`);
    for (const opcao of opcoes) {
      const marcada = opcao.dataset.hora === modo;
      opcao.setAttribute('aria-checked', String(marcada));
      opcao.tabIndex = marcada ? 0 : -1;
    }
  });

  opcoes.forEach((opcao, indice) => {
    opcao.addEventListener('click', () => {
      relogio.escolher(opcao.dataset.hora as ModoDaHora);
      aoEscolher();
    });
    opcao.addEventListener('keydown', evento => {
      const passo = { ArrowDown: 1, ArrowRight: 1, ArrowUp: -1, ArrowLeft: -1 }[evento.key];
      if (!passo) return;
      evento.preventDefault();
      opcoes[(indice + passo + opcoes.length) % opcoes.length].focus();
    });
  });
}
