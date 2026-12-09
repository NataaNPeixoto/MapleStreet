import { PLACA_DA_RUA } from '../visual/marca';
import { objetosDaFrente, type EstiloDaRua, type LugarNaRua, type Rua, type TipoDeObjeto } from './composicao';
import { montarMoradores, type MoradorNaRua } from './moradores';
import {
  alvoParaCentralizar, deveConsumirRoda, escalaDaCena, limitarRolagem, maximoDaRolagem, passoDaSeta, setasVisiveis,
} from './rolagem';

/**
 * A cena da Maple Street (ADR 016): céu da hora do dia, camadas de parallax (silhueta distante, prédios do fundo,
 * calçada, fachadas, moradores e primeiro plano), setas e arrastar limitados às pontas da rua.
 * Usada na rua (interativa: as lojas são botões) e na apresentação (decorativa).
 */
export interface RotuloDoLugar {
  /** Nome acessível do botão da loja. */
  rotulo: string;
  /** Plaquinha que aparece no foco/hover ("Café · 2/3"). Texto já escapado. */
  tabuleta: string;
}

export interface OpcoesDaCena {
  /** Lojas viram botões (rua); sem isso, a cena é só ilustração (apresentação). */
  interativa: boolean;
  /** Rótulo de cada loja/obra clicável; `null` deixa o lugar sem botão. */
  rotular?: (lugar: LugarNaRua) => RotuloDoLugar | null;
  /** HTML posto sobre o céu (topo e saudação da rua). */
  sobreOCeu?: string;
  /** "A Maple Avenue": o nome da rua no rótulo da rolagem (padrão: "A Maple Street"). */
  nomeDaRua?: string;
  /** Descrição da cena decorativa (apresentação), lida no lugar das lojas. */
  descricao?: string;
}

const ICONE_SETA = (d: string) => `<svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true" focusable="false"><path d="${d}" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/></svg>`;

function montarCeu(): string {
  const estrelas = Array.from({ length: 38 }, (_, i) =>
    `<i${i % 3 === 0 ? ' class="pequena"' : ''} style="left:${((i * 37.3) % 100).toFixed(1)}%;top:${((i * 53.7) % 100).toFixed(1)}%;animation-delay:${-(i % 7) * 0.5}s"></i>`).join('');
  return `
      <div class="ceu" aria-hidden="true">
        <div class="ceu-camada ceu-manha"></div><div class="ceu-camada ceu-tarde"></div>
        <div class="ceu-camada ceu-entardecer"></div><div class="ceu-camada ceu-noite"></div>
        <div class="estrelas">${estrelas}</div>
        <div class="astro"></div>
        <div class="nuvem" style="top:16%;width:120px;animation-duration:95s;animation-delay:-30s"></div>
        <div class="nuvem" style="top:30%;width:80px;animation-duration:70s;animation-delay:-52s;opacity:.7"></div>
        <div class="nuvem" style="top:9%;width:150px;animation-duration:130s;animation-delay:-90s;opacity:.8"></div>
        <div class="passaros"><svg viewBox="0 0 64 24"><path d="M2 10q6-7 12 0q6-7 12 0" fill="none" stroke="#3B3A4A" stroke-width="2.4" stroke-linecap="round"/><path d="M36 18q5-6 10 0q5-6 10 0" fill="none" stroke="#3B3A4A" stroke-width="2.2" stroke-linecap="round"/></svg></div>
      </div>`;
}

/** Gerador pseudoaleatório com semente: o fundo sai igual a cada carregamento. */
function sorteio(semente: number): () => number {
  let s = semente;
  return () => (s = (s * 16807) % 2147483647) / 2147483647;
}

/**
 * Prédios do fundo (silhuetas com janelas) e a serra distante com torres, pelo estilo do bairro: na `avenida` os
 * prédios do fundo sobem; na `heights` o fundo vira torres de vidro estreitas (janelas em faixas, algumas antenas) e
 * a vista distante desce do morro até a baía, com a ponte da Heights e a cidade baixa do outro lado.
 */
export function montarFundos(largura: number, estilo: EstiloDaRua = 'rua'): { distante: string; fundo: string } {
  const aleatorio = sorteio(7);
  const heights = estilo === 'heights';
  let fundo = '';
  let x0 = -40;
  while (x0 < largura + 200) {
    if (heights) {
      const w = 90 + aleatorio() * 90;
      const h = 440 + aleatorio() * 180;
      const topo = 560 - h;
      fundo += `<rect class="f-predio" x="${x0.toFixed(0)}" y="${topo.toFixed(0)}" width="${w.toFixed(0)}" height="${h.toFixed(0)}"/>`;
      if (aleatorio() > 0.55) fundo += `<rect class="f-predio" x="${(x0 + w / 2 - 2).toFixed(0)}" y="${(topo - 60).toFixed(0)}" width="4" height="60"/>`;
      else fundo += `<path class="f-predio" d="M${x0.toFixed(0)} ${topo.toFixed(0)}l${(w / 2).toFixed(0)} -36l${(w / 2).toFixed(0)} 36z"/>`;
      for (let yy = topo + 22; yy < 530; yy += 30) {
        fundo += `<rect class="f-janela${aleatorio() > 0.5 ? ' apagada' : ''}" x="${(x0 + 12).toFixed(0)}" y="${yy.toFixed(0)}" width="${(w - 24).toFixed(0)}" height="10"/>`;
      }
      // vãos largos entre as torres: a vista da baía aparece entre elas
      x0 += w + 70 + aleatorio() * 110;
      continue;
    }
    const w = 110 + aleatorio() * 120;
    const h = estilo === 'avenida' ? 400 + aleatorio() * 150 : 300 + aleatorio() * 220;
    fundo += `<rect class="f-predio" x="${x0.toFixed(0)}" y="${(560 - h).toFixed(0)}" width="${w.toFixed(0)}" height="${h.toFixed(0)}"/>`;
    if (aleatorio() > 0.6) fundo += `<rect class="f-predio" x="${(x0 + w * 0.3).toFixed(0)}" y="${(560 - h - 40).toFixed(0)}" width="${(w * 0.2).toFixed(0)}" height="40"/>`;
    for (let yy = 560 - h + 26; yy < 520; yy += 44) {
      for (let xx = x0 + 16; xx < x0 + w - 24; xx += 30) {
        fundo += `<rect class="f-janela${aleatorio() > 0.45 ? ' apagada' : ''}" x="${xx.toFixed(0)}" y="${yy.toFixed(0)}" width="14" height="20"/>`;
      }
    }
    x0 += w + 6 + aleatorio() * 30;
  }
  return { distante: heights ? montarVistaDaBaia(largura) : montarSerra(largura), fundo: `<svg viewBox="0 0 ${largura} 560" preserveAspectRatio="xMinYMax slice" aria-hidden="true">${fundo}</svg>` };
}

/** A serra distante com torres (Maple Street e Maple Avenue). */
function montarSerra(largura: number): string {
  let d = 'M0 400';
  for (let i = 0; i <= largura; i += 60) d += `L${i} ${(300 + Math.sin(i / 260) * 60 + Math.sin(i / 90) * 20 - (i % 420 < 60 ? 90 : 0)).toFixed(0)}`;
  d += `L${largura} 400z`;
  const torres = [0.12, 0.43, 0.71].map(f => {
    const tx = Math.round(largura * f);
    return `<path d="M${tx} 400V150l18-60 18 60v250z"/><path d="M${tx + 300} 400V230h40v-30h30v200z"/>`;
  }).join('');
  return `<svg viewBox="0 0 ${largura} 400" preserveAspectRatio="xMinYMax slice" aria-hidden="true"><path d="${d}"/>${torres}<path d="M0 400h${largura}v-40H0z"/></svg>`;
}

/**
 * A vista da Maple Heights: a encosta desce em ondas até a baía (faixa de água), com a ponte pênsil de duas torres e
 * a cidade baixa — prédios miúdos — na outra margem. Tudo silhueta, na cor do distante da hora.
 */
function montarVistaDaBaia(largura: number): string {
  let encosta = 'M0 400';
  for (let i = 0; i <= largura; i += 60) encosta += `L${i} ${(330 + Math.sin(i / 180) * 22 + Math.sin(i / 70) * 8).toFixed(0)}`;
  encosta += `L${largura} 400z`;
  const aleatorio = sorteio(11);
  let cidade = '';
  for (let x = 0; x < largura; x += 26 + aleatorio() * 30) cidade += `<rect x="${x.toFixed(0)}" y="${(250 - aleatorio() * 70).toFixed(0)}" width="${(18 + aleatorio() * 16).toFixed(0)}" height="100"/>`;
  const pontes = [0.18, 0.62].map(f => {
    const px = Math.round(largura * f);
    const vao = 520;
    const cabo = (a: number, b: number) => `<path d="M${a} 150Q${(a + b) / 2} 250 ${b} 150v6Q${(a + b) / 2} 256 ${a} 156z"/>`;
    return `<path d="M${px - 140} 272h${vao + 280}v10h-${vao + 280}z"/>
      <path d="M${px} 290V140h10v-8h14v8h10v150z"/><path d="M${px + vao} 290V140h10v-8h14v8h10v150z"/>
      ${cabo(px + 17, px + vao + 17)}<path d="M${px - 140} 272Q${px - 60} 230 ${px + 17} 150v8Q${px - 56} 236 ${px - 140} 278z"/><path d="M${px + vao + 17} 150Q${px + vao + 94} 230 ${px + vao + 174} 272v6Q${px + vao + 90} 236 ${px + vao + 17} 158z"/>
      ${Array.from({ length: 12 }, (_, k) => { const x = px + 17 + ((k + 1) * vao) / 13; const t = (k + 1) / 13; const y = 150 + 200 * t * (1 - t); return `<rect x="${x.toFixed(0)}" y="${y.toFixed(0)}" width="2" height="${(272 - y).toFixed(0)}"/>`; }).join('')}`;
  }).join('');
  return `<svg viewBox="0 0 ${largura} 400" preserveAspectRatio="xMinYMax slice" aria-hidden="true">
    <g class="cidade-baixa">${cidade}</g><rect class="agua" x="0" y="282" width="${largura}" height="60"/>${pontes}<path d="${encosta}"/></svg>`;
}

const OBJETOS: Readonly<Record<TipoDeObjeto, string>> = {
  poste: '<svg viewBox="0 0 60 400"><rect x="26" y="40" width="8" height="350" fill="#22303A"/><rect x="18" y="380" width="24" height="20" rx="3" fill="#22303A"/><path d="M14 40h32l-6-22H20z" fill="#22303A"/><rect x="18" y="40" width="24" height="16" fill="#FFE7A6"/><circle cx="30" cy="10" r="6" fill="#22303A"/></svg>',
  placa: `<svg viewBox="0 0 160 420"><rect x="76" y="20" width="8" height="380" fill="#22303A"/><g transform="translate(0 40) scale(.75)">${PLACA_DA_RUA}</g><rect x="68" y="392" width="24" height="8" fill="#22303A"/></svg>`,
  arvore: `<svg viewBox="0 0 240 460"><path d="M112 460V300q-4-30-30-50M120 300q10-30 40-44" stroke="#6B4126" stroke-width="18" fill="none" stroke-linecap="round"/><rect x="104" y="300" width="22" height="160" fill="#6B4126"/>
    <g class="folhas"><circle cx="120" cy="150" r="96" fill="#C8432E"/><circle cx="58" cy="210" r="62" fill="#D9572B"/><circle cx="186" cy="200" r="66" fill="#B23A26"/><circle cx="96" cy="96" r="54" fill="#E06A2C"/><circle cx="160" cy="110" r="50" fill="#D24B2A"/><circle cx="132" cy="236" r="52" fill="#E58A2E"/></g>
    <rect x="80" y="446" width="72" height="14" rx="3" fill="#8B7A66"/></svg>`,
  banco: '<svg viewBox="0 0 200 110"><rect x="10" y="20" width="180" height="14" rx="4" fill="#C9803F"/><rect x="10" y="40" width="180" height="14" rx="4" fill="#B5702F"/><rect x="6" y="62" width="188" height="14" rx="4" fill="#C9803F"/><path d="M24 20v90M176 20v90" stroke="#22303A" stroke-width="8"/></svg>',
  cavalete: '<svg viewBox="0 0 90 140"><path d="M10 140L30 4h30l20 136" fill="#8B4A2B"/><rect x="18" y="14" width="54" height="80" rx="4" fill="#2A1F17"/><path d="M28 32h34M28 48h26M28 64h30M28 80h20" stroke="#F4EBD6" stroke-width="4" stroke-linecap="round" opacity=".85"/><circle cx="60" cy="48" r="5" fill="#F2B33D"/></svg>',
  arvoreVerde: `<svg viewBox="0 0 240 480"><path d="M114 480V300q-6-34-34-52M124 320q12-34 42-48" stroke="#5A3A24" stroke-width="16" fill="none" stroke-linecap="round"/><rect x="108" y="300" width="20" height="180" fill="#5A3A24"/>
    <g class="folhas"><circle cx="120" cy="150" r="98" fill="#4C7A3C"/><circle cx="54" cy="214" r="60" fill="#5E8C4A"/><circle cx="190" cy="204" r="64" fill="#3F6B33"/><circle cx="92" cy="92" r="54" fill="#6FA055"/><circle cx="166" cy="104" r="50" fill="#5E8C4A"/><circle cx="128" cy="244" r="50" fill="#7FAE5A"/><circle cx="76" cy="148" r="8" fill="#E8C25A"/><circle cx="170" cy="168" r="7" fill="#E8C25A"/></g>
    <rect x="70" y="462" width="96" height="18" rx="2" fill="#2E3238"/><path d="M80 462v18M96 462v18M112 462v18M128 462v18M144 462v18M156 462v18" stroke="#4A5058" stroke-width="3"/></svg>`,
  banca: `<svg viewBox="0 0 180 190"><path d="M4 40L90 6l86 34z" fill="#1F5A47"/><rect x="10" y="38" width="160" height="22" fill="#2E6B57"/>
    <text x="90" y="58" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" letter-spacing="3" fill="#F4EAD2">NEWS</text>
    <rect x="16" y="60" width="148" height="122" fill="#2E6B57"/><rect x="24" y="68" width="132" height="70" fill="#F4EFE4"/>
    ${[[28, '#E8504A'], [52, '#F2B33D'], [76, '#3B5BA9'], [100, '#2FA39A'], [124, '#B23A48']].map(([x, cor]) => `<rect x="${x}" y="74" width="20" height="28" fill="${cor}"/><rect x="${Number(x) + 3}" y="78" width="14" height="5" fill="#FFFFFF" opacity=".8"/>`).join('')}
    ${[[30, '#F7F1DC'], [62, '#E8A42A'], [94, '#F7F1DC'], [126, '#5B8FD9']].map(([x, cor]) => `<rect x="${x}" y="106" width="26" height="26" fill="${cor}"/><path d="M${Number(x) + 4} ${116}h18M${Number(x) + 4} ${122}h12" stroke="#2A1F17" stroke-opacity=".45" stroke-width="2.5"/>`).join('')}
    <rect x="16" y="138" width="148" height="10" fill="#1F5A47"/><path d="M24 156h132M24 168h132" stroke="#1F5A47" stroke-width="3"/>
    <rect x="12" y="180" width="156" height="10" rx="2" fill="#2A1F17"/></svg>`,
  arvoreNova: `<svg viewBox="0 0 200 420"><rect x="94" y="220" width="12" height="160" fill="#6B4A32"/><path d="M100 300l-30-40M100 270l26-34" stroke="#6B4A32" stroke-width="8" stroke-linecap="round"/>
    <g class="folhas"><ellipse cx="100" cy="160" rx="66" ry="104" fill="#6FA055"/><ellipse cx="80" cy="190" rx="40" ry="60" fill="#5E8C4A"/><ellipse cx="124" cy="130" rx="36" ry="54" fill="#86B866"/></g>
    <rect x="40" y="372" width="120" height="48" rx="3" fill="#9AA0A8"/><rect x="40" y="372" width="120" height="10" fill="#B9BEC5"/><rect x="52" y="382" width="96" height="8" fill="#5A3A24" opacity=".6"/></svg>`,
  bicicletario: `<svg viewBox="0 0 220 120"><path d="M20 120V60a30 30 0 0 1 60 0v60M100 120V60a30 30 0 0 1 60 0v60" fill="none" stroke="#3A3F47" stroke-width="8"/>
    <g fill="none" stroke="#2F6FBF" stroke-width="6"><circle cx="60" cy="88" r="28"/><circle cx="160" cy="88" r="28"/><path d="M60 88l34-44h46l20 44M94 44l18 44h-52M134 44l-4-16h-14M160 88l-14-60h18"/></g>
    <circle cx="60" cy="88" r="4" fill="#2E3440"/><circle cx="160" cy="88" r="4" fill="#2E3440"/></svg>`,
};

function montarFrente(rua: Rua): string {
  return objetosDaFrente(rua).map(objeto => {
    const peca = `<div class="objeto objeto-${objeto.tipo}" style="--x:${objeto.x.toFixed(0)};--h:${objeto.h}">${OBJETOS[objeto.tipo]}</div>`;
    if (objeto.tipo !== 'poste') return peca;
    return `${peca}<div class="halo" style="--x:${(objeto.x + 30 - 90).toFixed(0)};--y:${400 - 140}"></div><div class="poca-luz" style="--x:${(objeto.x + 30 - 130).toFixed(0)}"></div>`;
  }).join('');
}

function montarLugar(lugar: LugarNaRua, opcoes: OpcoesDaCena): string {
  const { desenho } = lugar;
  const vb = `0 0 ${desenho.w} 560`;
  const estilo = `--x:${lugar.x};--w:${desenho.w};--topo:${desenho.topo}`;
  const arte = `<span class="sombra-predio" aria-hidden="true"></span><svg class="base" viewBox="${vb}" aria-hidden="true" focusable="false">${desenho.base}</svg><svg class="luzes" viewBox="${vb}" aria-hidden="true" focusable="false">${desenho.luz}</svg>`;
  const rotulo = opcoes.interativa && lugar.tipo !== 'casa' ? opcoes.rotular?.(lugar) ?? null : null;
  const classe = `predio predio-${lugar.tipo}`;
  if (!rotulo) return `<div class="${classe}" style="${estilo}" data-lugar="${lugar.id}">${arte}</div>`;
  return `<button type="button" class="${classe}" style="${estilo}" data-lugar="${lugar.id}" aria-label="${rotulo.rotulo}">${arte}<span class="tabuleta" aria-hidden="true">${rotulo.tabuleta}</span></button>`;
}

/** O HTML da cena inteira. `moradores` vêm de `moradoresDaRua`. */
export function montarCena(rua: Rua, moradores: MoradorNaRua[], opcoes: OpcoesDaCena): string {
  const { distante, fundo } = montarFundos(rua.largura, rua.estilo);
  const nome = opcoes.nomeDaRua ?? 'A Maple Street';
  const rolagem = opcoes.interativa
    ? `<div class="rolagem" tabindex="0" role="region" aria-label="${nome}. Role para os lados para ver todos os lugares.">`
    : `<div class="rolagem" role="img" aria-label="${opcoes.descricao ?? nome}">`;
  return `
    <div class="cena${opcoes.interativa ? '' : ' cena-decorativa'}" style="--larg-mundo:${rua.largura}">
      ${montarCeu()}
      ${opcoes.sobreOCeu ?? ''}
      ${rolagem}
        <div class="mundo">
          <div class="camada camada-distante" aria-hidden="true">${distante}</div>
          <div class="camada camada-fundo" aria-hidden="true">${fundo}</div>
          <div class="calcada" aria-hidden="true"></div>
          <div class="camada camada-fachadas">${rua.lugares.map(lugar => montarLugar(lugar, opcoes)).join('')}</div>
          <div class="camada camada-moradores" aria-hidden="true">${montarMoradores(moradores)}</div>
          <div class="camada camada-frente" aria-hidden="true">${montarFrente(rua)}</div>
        </div>
      </div>
      ${opcoes.interativa ? `
      <button type="button" class="seta-rua esquerda" data-seta="-1" aria-label="Andar para a esquerda na rua" hidden>${ICONE_SETA('M15 5l-7 7 7 7')}</button>
      <button type="button" class="seta-rua direita" data-seta="1" aria-label="Andar para a direita na rua" hidden>${ICONE_SETA('M9 5l7 7-7 7')}</button>
      <div class="dica-arraste" aria-hidden="true">arraste a rua · toque numa loja</div>` : ''}
    </div>`;
}

export interface OpcoesDoComportamento {
  movimentoReduzido: boolean;
  /** Clique numa loja (já descontado o arrastar). */
  aoEscolher?: (id: string) => void;
}

/**
 * Comportamento da cena já no DOM: mede a escala (`--e`), aplica o parallax (só `transform`), mostra/esconde as
 * setas nas pontas, arrastar com o mouse e roda do mouse presos às pontas, e centraliza um lugar.
 */
export class CenaDaRua {
  readonly elemento: HTMLElement;
  private readonly rolagem: HTMLElement;
  private readonly camadas: [HTMLElement, number][];
  private readonly setas: { esquerda: HTMLButtonElement | null; direita: HTMLButtonElement | null };
  private escala = 0;
  private quadroPendente = false;
  private arrastou = false;
  private readonly observador?: ResizeObserver;

  constructor(elemento: HTMLElement, private readonly rua: Rua, private readonly opcoes: OpcoesDoComportamento) {
    this.elemento = elemento;
    this.rolagem = elemento.querySelector<HTMLElement>('.rolagem')!;
    this.camadas = [
      [elemento.querySelector<HTMLElement>('.camada-distante')!, 0.8],
      [elemento.querySelector<HTMLElement>('.camada-fundo')!, 0.5],
      [elemento.querySelector<HTMLElement>('.camada-frente')!, -0.12],
    ];
    this.setas = {
      esquerda: elemento.querySelector<HTMLButtonElement>('[data-seta="-1"]'),
      direita: elemento.querySelector<HTMLButtonElement>('[data-seta="1"]'),
    };

    this.rolagem.addEventListener('scroll', () => {
      this.agendar();
      elemento.querySelector<HTMLElement>('.dica-arraste')?.classList.add('escondida');
    }, { passive: true });
    for (const seta of [this.setas.esquerda, this.setas.direita]) {
      seta?.addEventListener('click', () => this.andar(Number(seta.dataset.seta)));
    }
    this.ligarArraste();
    this.rolagem.addEventListener('wheel', evento => {
      if (Math.abs(evento.deltaY) <= Math.abs(evento.deltaX)) return;
      if (!deveConsumirRoda(this.rolagem.scrollLeft, this.maximo, evento.deltaY)) return;
      this.rolagem.scrollLeft = limitarRolagem(this.rolagem.scrollLeft + evento.deltaY, this.maximo);
      evento.preventDefault();
    }, { passive: false });
    elemento.querySelectorAll<HTMLButtonElement>('button.predio').forEach(botao => {
      botao.addEventListener('click', () => { if (!this.arrastou) opcoes.aoEscolher?.(botao.dataset.lugar!); });
    });

    if (typeof ResizeObserver === 'function') {
      this.observador = new ResizeObserver(() => this.medir());
      this.observador.observe(elemento);
    }
    this.medir();
  }

  private get maximo(): number {
    return maximoDaRolagem(this.rolagem.scrollWidth, this.rolagem.clientWidth);
  }

  /** Recalcula `--e` (px por unidade) a partir do tamanho da cena e da fração `--hp-frac` do CSS. */
  medir(): void {
    const caixa = this.elemento.getBoundingClientRect();
    if (!caixa.width || !caixa.height) return;
    const fracao = parseFloat(getComputedStyle(this.elemento).getPropertyValue('--hp-frac')) || 0.54;
    this.escala = escalaDaCena(caixa.width, caixa.height, fracao, this.rua.largura);
    this.elemento.style.setProperty('--e', `${this.escala.toFixed(4)}px`);
    this.aplicar();
  }

  /** Põe o lugar `id` no meio da janela (preso às pontas). */
  centralizar(id: string, suave = false): void {
    const lugar = this.rua.lugares.find(l => l.id === id);
    if (!lugar || !this.escala) return;
    const alvo = alvoParaCentralizar(lugar.x + lugar.w / 2, this.escala, this.rolagem.clientWidth, this.maximo);
    this.rolagem.scrollTo({ left: alvo, behavior: suave && !this.opcoes.movimentoReduzido ? 'smooth' : 'auto' });
    this.aplicar();
  }

  /** Marca a loja aberta (toldo estendido, porta aberta). */
  abrir(id: string | null): void {
    this.elemento.querySelectorAll<HTMLElement>('.predio').forEach(predio => {
      predio.classList.toggle('aberta', predio.dataset.lugar === id && predio.classList.contains('predio-tema'));
    });
  }

  destruir(): void {
    this.observador?.disconnect();
  }

  private andar(sentido: number): void {
    const alvo = limitarRolagem(this.rolagem.scrollLeft + sentido * passoDaSeta(this.rolagem.clientWidth), this.maximo);
    this.rolagem.scrollTo({ left: alvo, behavior: this.opcoes.movimentoReduzido ? 'auto' : 'smooth' });
  }

  private agendar(): void {
    if (this.quadroPendente) return;
    this.quadroPendente = true;
    requestAnimationFrame(() => this.aplicar());
  }

  private aplicar(): void {
    this.quadroPendente = false;
    const posicao = this.rolagem.scrollLeft;
    const fator = this.opcoes.movimentoReduzido ? 0 : 1;
    for (const [camada, f] of this.camadas) camada.style.transform = `translate3d(${(posicao * f * fator).toFixed(1)}px,0,0)`;
    const setas = setasVisiveis(posicao, this.maximo);
    if (this.setas.esquerda) this.setas.esquerda.hidden = !setas.esquerda;
    if (this.setas.direita) this.setas.direita.hidden = !setas.direita;
  }

  /** Arrastar com o mouse (no toque, a rolagem nativa já faz). */
  private ligarArraste(): void {
    let inicio: { x: number; posicao: number } | null = null;
    this.rolagem.addEventListener('pointerdown', evento => {
      if (evento.pointerType !== 'mouse' || evento.button !== 0) return;
      inicio = { x: evento.clientX, posicao: this.rolagem.scrollLeft };
      this.arrastou = false;
    });
    window.addEventListener('pointermove', evento => {
      if (!inicio) return;
      const dx = evento.clientX - inicio.x;
      if (Math.abs(dx) > 5) {
        this.arrastou = true;
        this.rolagem.classList.add('arrastando');
      }
      if (this.arrastou) this.rolagem.scrollLeft = limitarRolagem(inicio.posicao - dx, this.maximo);
    });
    window.addEventListener('pointerup', () => {
      inicio = null;
      this.rolagem.classList.remove('arrastando');
      setTimeout(() => { this.arrastou = false; }, 0);
    });
  }
}
