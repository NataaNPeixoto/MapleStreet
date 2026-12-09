import { montarElencoAnimado, type PersonagemDecorativo } from '../telas/elenco-animado';
import { obterFicha } from '../personagens/fichas';
import { ehProtagonista } from '../util/protagonista';
import type { Hora, RelogioDaRua } from '../visual/hora';
import type { EstiloDaRua, Rua } from './composicao';

/**
 * Moradores parados diante das lojas e das casas, montados com o kit real de personagens (`Personagem`): respiram e
 * piscam sozinhos; de tempos em tempos um deles, visível na tela, acena, sorri e solta um cumprimento em inglês
 * que muda com a hora do dia. Com `prefers-reduced-motion`, ficam parados e não cumprimentam.
 */
export interface MoradorNaRua {
  codigo: string;
  /** Posição do pé esquerdo da caixa do personagem, em unidades do desenho. */
  x: number;
}

/** Largura da caixa do personagem em unidades (altura 224 × proporção 360/570 do kit). */
export const LARGURA_DO_MORADOR = 141;

/**
 * Vizinhos fixos, parados diante de casas e do lote do fim — só na Maple Street (A2), onde moram os personagens do A2.
 * Na Maple Avenue e na Maple Heights o elenco é exclusivo de cada lugar (ADR 020): ninguém de outro lugar aparece.
 */
const VIZINHOS: Readonly<Record<EstiloDaRua, { codigo: string; perto: string; fracao: number }[]>> = {
  rua: [
    { codigo: 'oliver', perto: 'casa-1', fracao: 0.5 },
    { codigo: 'grace', perto: 'casa-2', fracao: 0.62 },
    { codigo: 'theo', perto: 'obra', fracao: 0.82 },
  ],
  avenida: [],
  heights: [],
};

/** Onde fica cada personagem do lugar diante da fachada (fração da largura), quando a loja mostra o elenco inteiro. */
const FRACOES_DO_ELENCO = [0.24, 0.76];

/** Onde fica o protagonista da conta: diante da primeira casa da rua, a casa nova dele (entrega 20). */
const CASA_DO_PROTAGONISTA = { perto: 'casa-0', fracao: 0.5 };

/**
 * Quem fica diante de cada loja. Na Maple Street (A2): o figurante do tema (o último personagem do tema que não é
 * protagonista, que existe no kit e, de preferência, não é vizinho fixo do bairro) diante da vitrine, e os vizinhos
 * fixos diante das casas. Na Maple Avenue e na Maple Heights: o elenco inteiro do lugar (sem o protagonista) diante da
 * própria fachada, e mais ninguém. Com `protagonista` (o código do protagonista da conta, na rua), ele fica diante da
 * primeira casa, em qualquer bairro; o outro protagonista nunca aparece. Ninguém aparece duas vezes, e ninguém anda:
 * todos ficam parados no lugar.
 */
export function moradoresDaRua(rua: Rua, elencoDosTemas: Record<string, string[]>, protagonista?: string): MoradorNaRua[] {
  const usados = new Set<string>();
  const moradores: MoradorNaRua[] = [];
  const posicionar = (codigo: string, id: string, fracao: number) => {
    const lugar = rua.lugares.find(l => l.id === id);
    if (!lugar || usados.has(codigo) || !obterFicha(codigo)) return;
    usados.add(codigo);
    moradores.push({ codigo, x: Math.round(lugar.x + lugar.w * fracao - LARGURA_DO_MORADOR / 2) });
  };
  const estilo = rua.estilo ?? 'rua';
  const vizinhos = VIZINHOS[estilo];
  const ehVizinho = (codigo: string) => vizinhos.some(vizinho => vizinho.codigo === codigo);
  for (const lugar of rua.lugares.filter(l => l.tipo === 'tema')) {
    const candidatos = (elencoDosTemas[lugar.id] ?? []).filter(codigo => !ehProtagonista(codigo) && obterFicha(codigo) && !usados.has(codigo));
    if (estilo !== 'rua') {
      candidatos.slice(0, FRACOES_DO_ELENCO.length).forEach((codigo, i) => posicionar(codigo, lugar.id, FRACOES_DO_ELENCO[i]));
      continue;
    }
    // Quem já é vizinho fixo do bairro fica na casa dele; a loja fica com o outro.
    const doFim = [...candidatos].reverse();
    const figurante = doFim.find(codigo => !ehVizinho(codigo)) ?? doFim[0];
    if (figurante) posicionar(figurante, lugar.id, 0.28);
  }
  for (const vizinho of vizinhos) posicionar(vizinho.codigo, vizinho.perto, vizinho.fracao);
  if (protagonista && ehProtagonista(protagonista)) posicionar(protagonista, CASA_DO_PROTAGONISTA.perto, CASA_DO_PROTAGONISTA.fracao);
  return moradores.sort((a, b) => a.x - b.x);
}

const FALAS: Record<string, Record<Hora, string>> = {
  marcus: { manha: 'Fresh coffee!', tarde: 'Cake, anyone?', entardecer: 'Last call!', noite: 'Still open!' },
  garcom: { manha: 'Open at six!', tarde: 'Table for two?', entardecer: 'Come on in!', noite: 'Table for one?' },
  farmaceutico: { manha: 'Good morning!', tarde: 'How are you?', entardecer: 'Take care!', noite: 'Open late!' },
  chefe: { manha: 'Meeting at nine!', tarde: 'Busy day!', entardecer: 'Good work!', noite: 'Go home!' },
  caixa: { manha: 'Fresh fruit!', tarde: 'Need a bag?', entardecer: 'Bread on sale!', noite: 'Closing soon!' },
  bilheteiro: { manha: 'Next train: 10:15!', tarde: 'Tickets, please!', entardecer: 'Last train at seven!', noite: 'All aboard!' },
  colega: { manha: 'Morning!', tarde: 'Coffee break?', entardecer: 'See you!', noite: 'Long day...' },
  priya: { manha: 'Busy day!', tarde: 'Coffee break?', entardecer: 'Almost done!', noite: 'Still working...' },
  oliver: { manha: 'Morning!', tarde: 'Nice day, huh?', entardecer: 'See you tomorrow!', noite: 'Good night!' },
  grace: { manha: 'Hi there!', tarde: 'Hello, dear!', entardecer: 'Lovely sunset!', noite: 'Sleep well!' },
  theo: { manha: "What's up?", tarde: 'Almost done!', entardecer: 'Long day...', noite: "I'm off!" },
  lia: { manha: 'Good morning!', tarde: 'Hi!', entardecer: 'Hello!', noite: 'Good night!' },
  noah: { manha: 'Morning, neighbor!', tarde: 'Hey there!', entardecer: 'Nice evening!', noite: 'Night, everyone!' },
  recepcionista: { manha: 'Welcome!', tarde: 'Checking in?', entardecer: 'Enjoy your stay!', noite: 'Room 304?' },
  entrevistador: { manha: 'Great ideas!', tarde: "Let's talk!", entardecer: 'Big pitch today!', noite: 'One more draft...' },
  enfermeira: { manha: 'Next, please!', tarde: 'Feeling better?', entardecer: 'Take care!', noite: 'Night shift!' },
  proprietario: { manha: 'Lovely view!', tarde: 'Come take a look!', entardecer: 'Still for rent!', noite: "I'll show you!" },
  editora: { manha: 'Stop the press!', tarde: 'Any news?', entardecer: 'Deadline at six!', noite: "Tomorrow's edition!" },
  presidente: { manha: 'Lovely morning!', tarde: 'Meeting at seven!', entardecer: 'Every vote counts!', noite: 'Good evening!' },
  gerente: { manha: 'Stand-up in five!', tarde: "We're on track!", entardecer: 'Quick sync?', noite: 'Ship it tomorrow!' },
  programadora: { manha: 'Guess the film!', tarde: 'Popcorn later?', entardecer: 'Doors open soon!', noite: 'Enjoy the show!' },
  hospede: { manha: 'Lovely hotel!', tarde: 'Been to Lisbon?', entardecer: 'What a sunset!', noite: 'Room 510!' },
  assistente: { manha: "You'll be fine!", tarde: 'Next candidate!', entardecer: 'Good luck!', noite: 'See you Monday!' },
  medico: { manha: 'Next patient!', tarde: 'Feeling better?', entardecer: 'Get some rest!', noite: 'On call tonight!' },
  inquilino: { manha: 'Nice balcony!', tarde: 'Big enough?', entardecer: 'Guitar time!', noite: 'Moving in soon!' },
  estagiario: { manha: 'Breaking news!', tarde: 'Front page?', entardecer: 'Almost done!', noite: 'One more story!' },
  moradora: { manha: 'Good morning, dear!', tarde: "I'm not convinced!", entardecer: 'Meeting at seven!', noite: 'Too much noise!' },
  socia: { manha: 'New recipe!', tarde: 'Check the numbers!', entardecer: 'Launch day soon!', noite: 'Ship it!' },
  cinefila: { manha: 'Seen it yet?', tarde: 'Trust me, a classic!', entardecer: 'Movie night!', noite: 'What an ending!' },
};
const FALA_PADRAO: Record<Hora, string> = { manha: 'Morning!', tarde: 'Hello!', entardecer: 'Good evening!', noite: 'Good night!' };

export function falaDoMorador(codigo: string, hora: Hora): string {
  return (FALAS[codigo] ?? FALA_PADRAO)[hora];
}

export function montarMoradores(moradores: MoradorNaRua[]): string {
  return moradores.map(m => `
        <div class="morador" style="--x:${m.x}" data-morador="${m.codigo}">
          <svg class="morador-svg" data-personagem="${m.codigo}" aria-hidden="true" focusable="false"></svg>
          <span class="balao-rua" lang="en" aria-hidden="true"></span>
        </div>`).join('');
}

const esperar = (ms: number) => new Promise<void>(resolver => setTimeout(resolver, ms));

/** Liga a vida dos moradores já no DOM (dentro de `cena`). */
export class VidaDosMoradores {
  private readonly elenco: { el: HTMLElement; balao: HTMLElement; codigo: string; ator: PersonagemDecorativo }[] = [];
  private ativo = false;

  constructor(private readonly cena: HTMLElement, private readonly relogio: RelogioDaRua, private readonly reduzido: boolean) {
    const els = [...cena.querySelectorAll<HTMLElement>('.morador')];
    const atores = montarElencoAnimado(cena.querySelector('.camada-moradores') ?? cena, { movimentoReduzido: reduzido });
    els.forEach((el, i) => {
      if (atores[i]) this.elenco.push({ el, balao: el.querySelector('.balao-rua')!, codigo: el.dataset.morador!, ator: atores[i] });
    });
  }

  iniciar(): void {
    if (this.reduzido || this.ativo) return;
    this.ativo = true;
    void this.cumprimentar();
  }

  parar(): void {
    this.ativo = false;
  }

  private visiveis(anterior: unknown): (typeof this.elenco)[number][] {
    const caixa = this.cena.getBoundingClientRect();
    return this.elenco.filter(m => {
      const r = m.el.getBoundingClientRect();
      const centro = r.left + r.width / 2;
      // O balão (até ~150 px) precisa caber inteiro dentro da cena.
      return m !== anterior && r.height > 0 && centro > caixa.left + 80 && centro < caixa.right - 80;
    });
  }

  private async cumprimentar(): Promise<void> {
    await esperar(1600);
    let anterior: unknown = null;
    while (this.ativo) {
      await esperar(3200 + Math.random() * 3800);
      if (!this.ativo || document.hidden || !this.cena.isConnected) continue;
      const candidatos = this.visiveis(anterior);
      if (candidatos.length === 0) continue;
      const m = candidatos[Math.floor(Math.random() * candidatos.length)];
      anterior = m;
      m.balao.textContent = falaDoMorador(m.codigo, this.relogio.hora);
      m.el.classList.add('cumprimentando');
      m.ator.personagem.mostrarBoca('sorriso');
      m.ator.acenarDepoisDe(0, 'direito');
      await esperar(2500);
      m.el.classList.remove('cumprimentando');
      m.ator.personagem.definirExpressao(m.ator.personagem.expressao);
    }
  }
}
