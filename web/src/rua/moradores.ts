import { montarElencoAnimado, type PersonagemDecorativo } from '../telas/elenco-animado';
import { obterFicha } from '../personagens/fichas';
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
 * Vizinhos fixos, parados diante de casas e do lote do fim. Na Maple Avenue o Marcus (que entrega os cafés da agência)
 * também aparece; na Maple Heights, a Mrs. Carter (que mora lá) e a Priya (cinéfila nas folgas).
 */
const VIZINHOS: Readonly<Record<EstiloDaRua, { codigo: string; perto: string; fracao: number }[]>> = {
  rua: [
    { codigo: 'oliver', perto: 'casa-1', fracao: 0.5 },
    { codigo: 'grace', perto: 'casa-2', fracao: 0.62 },
    { codigo: 'theo', perto: 'obra', fracao: 0.82 },
  ],
  avenida: [
    { codigo: 'oliver', perto: 'casa-1', fracao: 0.45 },
    { codigo: 'grace', perto: 'casa-0', fracao: 0.55 },
    { codigo: 'marcus', perto: 'casa-3', fracao: 0.55 },
    { codigo: 'theo', perto: 'obra', fracao: 0.82 },
  ],
  heights: [
    { codigo: 'chefe', perto: 'casa-0', fracao: 0.5 },
    { codigo: 'oliver', perto: 'casa-1', fracao: 0.45 },
    { codigo: 'priya', perto: 'casa-3', fracao: 0.5 },
    { codigo: 'theo', perto: 'obra', fracao: 0.82 },
  ],
};

/**
 * Quem fica diante de cada loja: o figurante do tema (o último personagem do tema que não é a protagonista Lia, que
 * existe no kit e, de preferência, não é vizinho fixo do bairro) diante da vitrine, e os vizinhos fixos diante das
 * casas. Ninguém aparece duas vezes, e ninguém anda: todos ficam parados no lugar.
 */
export function moradoresDaRua(rua: Rua, elencoDosTemas: Record<string, string[]>): MoradorNaRua[] {
  const usados = new Set<string>();
  const moradores: MoradorNaRua[] = [];
  const posicionar = (codigo: string, id: string, fracao: number) => {
    const lugar = rua.lugares.find(l => l.id === id);
    if (!lugar || usados.has(codigo) || !obterFicha(codigo)) return;
    usados.add(codigo);
    moradores.push({ codigo, x: Math.round(lugar.x + lugar.w * fracao - LARGURA_DO_MORADOR / 2) });
  };
  const vizinhos = VIZINHOS[rua.estilo ?? 'rua'];
  const ehVizinho = (codigo: string) => vizinhos.some(vizinho => vizinho.codigo === codigo);
  for (const lugar of rua.lugares.filter(l => l.tipo === 'tema')) {
    const candidatos = [...(elencoDosTemas[lugar.id] ?? [])].reverse().filter(codigo => codigo !== 'lia' && obterFicha(codigo) && !usados.has(codigo));
    // Quem já é vizinho fixo do bairro (ex.: a Mrs. Carter, que mora na Heights) fica na casa dela; a loja fica com o outro.
    const figurante = candidatos.find(codigo => !ehVizinho(codigo)) ?? candidatos[0];
    if (figurante) posicionar(figurante, lugar.id, 0.28);
  }
  for (const vizinho of vizinhos) posicionar(vizinho.codigo, vizinho.perto, vizinho.fracao);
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
  recepcionista: { manha: 'Welcome!', tarde: 'Checking in?', entardecer: 'Enjoy your stay!', noite: 'Room 304?' },
  entrevistador: { manha: 'Great ideas!', tarde: "Let's talk!", entardecer: 'Big pitch today!', noite: 'One more draft...' },
  enfermeira: { manha: 'Next, please!', tarde: 'Feeling better?', entardecer: 'Take care!', noite: 'Night shift!' },
  proprietario: { manha: 'Lovely view!', tarde: 'Come take a look!', entardecer: 'Still for rent!', noite: "I'll show you!" },
  editora: { manha: 'Stop the press!', tarde: 'Any news?', entardecer: 'Deadline at six!', noite: "Tomorrow's edition!" },
  presidente: { manha: 'Lovely morning!', tarde: 'Meeting at seven!', entardecer: 'Every vote counts!', noite: 'Good evening!' },
  gerente: { manha: 'Stand-up in five!', tarde: "We're on track!", entardecer: 'Quick sync?', noite: 'Ship it tomorrow!' },
  programadora: { manha: 'Guess the film!', tarde: 'Popcorn later?', entardecer: 'Doors open soon!', noite: 'Enjoy the show!' },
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
