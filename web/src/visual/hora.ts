/**
 * Hora do dia da Maple Street (ADR 016): a rua segue o relógio do aparelho — manhã, tarde, fim de tarde e noite —
 * e a hora fica em `html[data-hora]`, que troca os tokens de cor de `visual/base.css`.
 *
 * Ordem de escolha: `?hora=` na URL (para conferir uma hora sem esperar por ela), depois a escolha guardada no
 * seletor do topo e, por fim, o relógio ("auto").
 */
export type Hora = 'manha' | 'tarde' | 'entardecer' | 'noite';
export type ModoDaHora = Hora | 'auto';

const TRACO = 'fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"';
const icone = (conteudo: string) => `<svg class="icone" viewBox="0 0 24 24" aria-hidden="true" focusable="false">${conteudo}</svg>`;

export interface DadosDaHora {
  rotulo: string;
  /** Cor da bolinha no seletor. */
  cor: string;
  icone: string;
}

export const HORAS: Readonly<Record<Hora, DadosDaHora>> = {
  manha: { rotulo: 'Manhã', cor: '#FFD9A0', icone: icone(`<path d="M3 18h18M6 18a6 6 0 0 1 12 0M12 6V3M5.6 9.6 3.8 7.8M18.4 9.6l1.8-1.8" ${TRACO}/>`) },
  tarde: { rotulo: 'Tarde', cor: '#74BDE8', icone: icone(`<circle cx="12" cy="12" r="4.5" ${TRACO}/><path d="M12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8" ${TRACO}/>`) },
  entardecer: { rotulo: 'Fim de tarde', cor: '#E9685A', icone: icone(`<path d="M3 17h18M7 17a5 5 0 0 1 10 0M12 4v4M9 7l3 3 3-3M4 21h16" ${TRACO}/>`) },
  noite: { rotulo: 'Noite', cor: '#141B48', icone: icone(`<path d="M20 14.5A8 8 0 0 1 9.5 4a8 8 0 1 0 10.5 10.5z" ${TRACO}/>`) },
};

export const ORDEM_DAS_HORAS: readonly Hora[] = ['manha', 'tarde', 'entardecer', 'noite'];

/** Chave do `localStorage` com a hora escolhida no seletor (ou "auto"). */
export const CHAVE_DA_HORA = 'maple-street.hora';

const ehModo = (valor: string | null | undefined): valor is ModoDaHora =>
  valor === 'auto' || (valor != null && Object.hasOwn(HORAS, valor));

/** A hora pelo relógio: manhã das 5h às 11h29, tarde até 16h59, fim de tarde até 18h59 e noite no resto. */
export function horaDoRelogio(data: Date): Hora {
  const h = data.getHours() + data.getMinutes() / 60;
  if (h >= 5 && h < 11.5) return 'manha';
  if (h >= 11.5 && h < 17) return 'tarde';
  if (h >= 17 && h < 19) return 'entardecer';
  return 'noite';
}

/** O modo pedido: `?hora=` (se válido), senão o guardado (se válido), senão "auto". */
export function lerModoDaHora(busca: string, guardado: string | null): ModoDaHora {
  const daUrl = new URLSearchParams(busca).get('hora');
  if (ehModo(daUrl)) return daUrl;
  if (ehModo(guardado)) return guardado;
  return 'auto';
}

export function resolverHora(modo: ModoDaHora, agora: Date): Hora {
  return modo === 'auto' ? horaDoRelogio(agora) : modo;
}

/** "7h05": o relógio da saudação. */
export function formatarRelogio(data: Date): string {
  return `${data.getHours()}h${String(data.getMinutes()).padStart(2, '0')}`;
}

function lerGuardado(): string | null {
  try {
    return window.localStorage.getItem(CHAVE_DA_HORA);
  } catch {
    return null;
  }
}

function guardar(modo: ModoDaHora): void {
  try {
    window.localStorage.setItem(CHAVE_DA_HORA, modo);
  } catch {
    // Sem armazenamento (janela anônima, bloqueio): a escolha vale só nesta página.
  }
}

type Ouvinte = (hora: Hora, modo: ModoDaHora) => void;

/**
 * O relógio da rua de uma página: aplica a hora em `html[data-hora]`, refaz a conta a cada minuto no modo "auto"
 * e avisa quem se inscreveu (`aoMudar`) — o seletor do topo, a saudação da rua, os balões dos moradores.
 */
export class RelogioDaRua {
  private modoAtual: ModoDaHora;
  private horaAtual: Hora;
  private readonly ouvintes: Ouvinte[] = [];
  private intervalo?: ReturnType<typeof setInterval>;

  constructor(
    private readonly elemento: HTMLElement = document.documentElement,
    modo: ModoDaHora = lerModoDaHora(window.location.search, lerGuardado()),
    private readonly agora: () => Date = () => new Date(),
  ) {
    this.modoAtual = modo;
    this.horaAtual = resolverHora(modo, agora());
    this.elemento.dataset.hora = this.horaAtual;
  }

  get modo(): ModoDaHora {
    return this.modoAtual;
  }

  get hora(): Hora {
    return this.horaAtual;
  }

  /** Inscreve um ouvinte e já o chama com a hora atual. */
  aoMudar(ouvinte: Ouvinte): void {
    this.ouvintes.push(ouvinte);
    ouvinte(this.horaAtual, this.modoAtual);
  }

  /** Escolha do seletor: guarda, tira o `?hora=` da URL (senão ele venceria no próximo carregamento) e aplica. */
  escolher(modo: ModoDaHora): void {
    guardar(modo);
    const url = new URL(window.location.href);
    if (url.searchParams.has('hora')) {
      url.searchParams.delete('hora');
      history.replaceState(history.state, '', url);
    }
    this.modoAtual = modo;
    this.atualizar(true);
  }

  /** Confere o relógio a cada minuto (só muda algo no modo "auto"). */
  iniciar(): this {
    clearInterval(this.intervalo);
    this.intervalo = setInterval(() => this.atualizar(false), 60_000);
    return this;
  }

  parar(): void {
    clearInterval(this.intervalo);
  }

  private atualizar(forcar: boolean): void {
    const hora = resolverHora(this.modoAtual, this.agora());
    const mudou = hora !== this.horaAtual;
    this.horaAtual = hora;
    this.elemento.dataset.hora = hora;
    // No modo "auto" o relógio da saudação muda a cada minuto, então os ouvintes sempre são avisados.
    if (forcar || mudou || this.modoAtual === 'auto') this.ouvintes.forEach(ouvinte => ouvinte(hora, this.modoAtual));
  }
}
