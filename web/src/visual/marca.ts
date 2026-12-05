/**
 * A marca "Maple Street" é a própria placa verde da esquina, com a folha de bordo (ADR 016).
 * SVG sem ids, então pode aparecer várias vezes na mesma página (topo, poste da rua).
 */
export const PLACA_DA_RUA = `
  <rect x="1.5" y="1.5" width="209" height="49" rx="9" fill="#1F5A47" stroke="#0E3328" stroke-width="3"/>
  <rect x="7" y="7" width="198" height="38" rx="5" fill="none" stroke="#F4EAD2" stroke-width="2"/>
  <path d="M27 13l3 6 5-2-1.8 6.6 5.4-1.2-3 5 4 1.2-7 4.2 1 3.6-6.6-1.6-6.6 1.6 1-3.6-7-4.2 4-1.2-3-5 5.4 1.2L22 17l5 2z" fill="#F2B33D"/>
  <path d="M27 30v8" stroke="#F2B33D" stroke-width="2.2" stroke-linecap="round"/>
  <text x="46" y="34" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="20" letter-spacing="1.6" fill="#FFFFFF">MAPLE</text>
  <text x="124" y="34" font-family="Shrikhand, cursive" font-size="21" fill="#F2B33D">Street</text>`;

export const NOME_DO_PRODUTO = 'Maple Street';

/** A placa como imagem decorativa (o nome vai no rótulo do link que a envolve). */
export function svgDaMarca(): string {
  return `<svg viewBox="0 0 212 52" aria-hidden="true" focusable="false">${PLACA_DA_RUA}</svg>`;
}

/** O link da marca no topo das páginas; `rotulo` diz para onde ele leva. */
export function montarMarca(href: string, rotulo = NOME_DO_PRODUTO): string {
  return `<a class="marca" href="${href}" aria-label="${rotulo}">${svgDaMarca()}</a>`;
}
