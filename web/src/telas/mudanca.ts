import type { NivelAvancado } from '../api/tipos';
import { montarFundos } from '../rua/cena';
import { estiloDoNivel, type EstiloDaRua } from '../rua/composicao';
import { escaparHtml } from '../util/html';

/**
 * A mudança de bairro (subida de nível, ADR 018): uma cena curta por cima da rua. A câmera "vira a esquina" — a rua
 * antiga gira para a esquerda e some, a rua nova (no estilo do bairro novo: os prédios mais altos da avenida, as torres
 * de vidro da Heights) entra pela direita —, o caminhão de mudança
 * atravessa a pista, a placa verde do bairro novo cai balançando e o título aparece. Dura `DURACAO_DA_MUDANCA` ms;
 * com `prefers-reduced-motion`, só um fade com o título (`DURACAO_REDUZIDA`). Depois quem chamou recarrega a rua.
 */
export const DURACAO_DA_MUDANCA = 3200;
export const DURACAO_REDUZIDA = 1200;

const CAMINHAO = `<svg class="mudanca-caminhao" viewBox="0 0 300 150" aria-hidden="true" focusable="false">
  <rect x="6" y="14" width="186" height="106" rx="8" fill="#F4EFE4" stroke="#26170E" stroke-width="4"/>
  <rect x="6" y="14" width="186" height="20" rx="8" fill="#E8A42A"/>
  <text x="99" y="74" text-anchor="middle" font-family="Shrikhand, cursive" font-size="28" fill="#C8432E">Maple</text>
  <text x="99" y="102" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="18" letter-spacing="3" fill="#26170E">MOVERS</text>
  <path d="M192 46h52l38 40v34H192z" fill="#E8A42A" stroke="#26170E" stroke-width="4"/><path d="M202 56h38l26 28h-64z" fill="#CFE4F7"/>
  <rect x="268" y="98" width="16" height="10" rx="3" fill="#FFE9A8"/>
  <g class="mudanca-rodas">${[52, 150, 240].map(cx => `<g transform="translate(${cx} 124)"><circle r="20" fill="#2A2A30"/><circle r="8" fill="#C9CED6"/><path d="M-8 0h16M0-8v16" stroke="#2A2A30" stroke-width="3"/></g>`).join('')}</g>
  <g transform="translate(40 -10)"><rect width="40" height="26" fill="#C58A4E" stroke="#8B5A2B" stroke-width="2"/><path d="M0 9h40M20 0v9" stroke="#8B5A2B" stroke-width="2"/></g>
  <g transform="translate(86 -4) rotate(6)"><rect width="30" height="20" fill="#D9A066" stroke="#8B5A2B" stroke-width="2"/></g>
</svg>`;

/** A placa verde da esquina com o nome do bairro novo (a mesma linguagem da marca). */
function placa(bairro: string): string {
  return `<svg class="mudanca-placa" viewBox="0 0 280 120" aria-hidden="true" focusable="false">
    <path d="M140 0v26" stroke="#22303A" stroke-width="6"/>
    <rect x="4" y="26" width="272" height="64" rx="10" fill="#1F5A47" stroke="#0E3328" stroke-width="4"/>
    <rect x="11" y="33" width="258" height="50" rx="6" fill="none" stroke="#F4EAD2" stroke-width="2.5"/>
    <text x="140" y="68" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="26" letter-spacing="2" fill="#FFFFFF">${escaparHtml(bairro.toUpperCase())}</text>
  </svg>`;
}

/** O elemento da mudança (ainda fora da página). `estiloAntigo`: o bairro que fica para trás. */
export function montarMudanca(nivel: NivelAvancado, movimentoReduzido: boolean, estiloAntigo: EstiloDaRua = 'rua'): HTMLElement {
  const mudanca = document.createElement('div');
  mudanca.className = `mudanca mudanca-${estiloDoNivel(nivel.codigo)}${movimentoReduzido ? ' mudanca-reduzida' : ''}`;
  mudanca.setAttribute('role', 'status');
  mudanca.setAttribute('aria-live', 'assertive');
  const antiga = montarFundos(1400, estiloAntigo).fundo;
  const nova = montarFundos(1400, estiloDoNivel(nivel.codigo)).fundo;
  mudanca.innerHTML = `
    <div class="mudanca-palco" aria-hidden="true">
      <div class="mudanca-rua mudanca-rua-antiga">${antiga}</div>
      <div class="mudanca-rua mudanca-rua-nova">${nova}</div>
      <div class="mudanca-pista"><i></i></div>
      ${CAMINHAO}
      ${placa(nivel.bairro)}
    </div>
    <div class="mudanca-titulo">
      <span class="mudanca-olho">${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}</span>
      <strong>${escaparHtml(nivel.bairro)}</strong>
      <span class="mudanca-sub">Mudança feita. A vizinhança nova está esperando.</span>
    </div>`;
  return mudanca;
}

/** Toca a mudança por cima de `raiz` e resolve quando ela termina (a mudança fica na tela até a página trocar). */
export function tocarMudanca(raiz: HTMLElement, nivel: NivelAvancado, movimentoReduzido: boolean, estiloAntigo: EstiloDaRua = 'rua'): Promise<void> {
  const mudanca = montarMudanca(nivel, movimentoReduzido, estiloAntigo);
  [...raiz.children].forEach(filho => { (filho as HTMLElement).inert = true; });
  raiz.append(mudanca);
  return new Promise(resolver => setTimeout(resolver, movimentoReduzido ? DURACAO_REDUZIDA : DURACAO_DA_MUDANCA));
}
