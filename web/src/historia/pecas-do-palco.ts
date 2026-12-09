/**
 * Peças comuns dos interiores do palco (`cenarios.ts` e `cenarios-avenida.ts`): o embrulho SVG decorativo, as
 * definições (gradientes e padrões, uma vez por palco), o céu da hora visto por uma janela e a luminária.
 */

export const SVG = (viewBox: string, conteudo: string, extra = '') =>
  `<svg viewBox="${viewBox}" aria-hidden="true" focusable="false"${extra}>${conteudo}</svg>`;

/** Gradientes e padrões do interior (uma vez por palco; o palco é único na página). */
export const DEFINICOES = `<svg class="cenario-definicoes" width="0" height="0" aria-hidden="true" focusable="false">
  <defs>
    <linearGradient id="pi-ceu" x1="0" y1="0" x2="0" y2="1">
      <stop offset="0" class="ceu-p1"/><stop offset=".45" class="ceu-p2"/><stop offset=".78" class="ceu-p3"/><stop offset="1" class="ceu-p4"/>
    </linearGradient>
    <radialGradient id="pi-claridade"><stop offset="0" stop-color="#FFE9A8" stop-opacity=".95"/><stop offset=".45" stop-color="#FFD27A" stop-opacity=".45"/><stop offset="1" stop-color="#FFC861" stop-opacity="0"/></radialGradient>
    <linearGradient id="pi-fosco" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#FFFFFF" stop-opacity=".92"/><stop offset="1" stop-color="#DCEBF2" stop-opacity=".85"/></linearGradient>
    <radialGradient id="pi-claridade-verde"><stop offset="0" stop-color="#9BF0C2" stop-opacity=".9"/><stop offset="1" stop-color="#3FD08A" stop-opacity="0"/></radialGradient>
    <pattern id="pi-ripas" width="400" height="14" patternUnits="userSpaceOnUse"><path d="M0 13.5h400" stroke="#000" stroke-opacity=".14" stroke-width="1.6"/></pattern>
    <pattern id="pi-xadrez" width="20" height="20" patternUnits="userSpaceOnUse"><rect width="20" height="20" fill="#FFFDF8"/><rect width="10" height="10" fill="#C23B3B" opacity=".85"/><rect x="10" y="10" width="10" height="10" fill="#C23B3B" opacity=".85"/></pattern>
  </defs>
</svg>`;

/**
 * O céu da hora visto por uma janela: gradiente do céu, astro (sol de manhã, à tarde e no fim de tarde; lua à
 * noite), estrelas, a silhueta dos prédios da rua e as janelas deles (acesas à noite pelos tokens da hora).
 */
export function ceuDaJanela(x: number, y: number, w: number, h: number, recorte: string): string {
  const chao = y + h;
  const predios = [
    [0, 0.42, 0.2], [0.18, 0.62, 0.16], [0.32, 0.36, 0.14], [0.45, 0.7, 0.2], [0.63, 0.5, 0.15], [0.76, 0.8, 0.14], [0.88, 0.46, 0.14],
  ].map(([px, alt, larg]) => {
    const bx = x + px * w;
    const bw = larg * w;
    const bh = alt * h * 0.55;
    return `<rect x="${bx.toFixed(1)}" y="${(chao - bh).toFixed(1)}" width="${(bw + 1).toFixed(1)}" height="${bh.toFixed(1)}" style="fill:var(--fundo)"/>`
      + `<rect x="${(bx + bw * 0.3).toFixed(1)}" y="${(chao - bh + 6).toFixed(1)}" width="${(bw * 0.22).toFixed(1)}" height="5" style="fill:var(--fundo-janela)"/>`;
  }).join('');
  const estrelas = [[0.12, 0.16], [0.3, 0.3], [0.52, 0.12], [0.7, 0.26], [0.86, 0.1], [0.42, 0.42]]
    .map(([ex, ey]) => `<circle cx="${(x + ex * w).toFixed(1)}" cy="${(y + ey * h).toFixed(1)}" r="1.6"/>`).join('');
  return `<g class="janela-ceu" clip-path="url(#${recorte})">
      <rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#pi-ceu)"/>
      <g class="estrelas-janela" fill="#FFF6DC">${estrelas}</g>
      <g class="astro-janela" style="transform-origin:${x + w / 2}px ${y + h / 2}px">
        <circle class="astro-disco" cx="${x + w * 0.72}" cy="${y + h * 0.3}" r="${Math.min(w, h) * 0.11}"/>
        <circle class="astro-sombra" cx="${x + w * 0.72 + Math.min(w, h) * 0.06}" cy="${y + h * 0.3 - Math.min(w, h) * 0.04}" r="${Math.min(w, h) * 0.095}"/>
      </g>
      ${predios}
    </g>`;
}

/** Luminária pendente com a claridade que acende no fim de tarde e à noite. */
export function luminaria(cor: string, cupula: 'sino' | 'cone' = 'sino'): string {
  const forma = cupula === 'sino'
    ? `<path d="M10 70a30 30 0 0 1 60 0z" fill="${cor}"/><path d="M10 70h60" stroke="#000" stroke-opacity=".2" stroke-width="3"/>`
    : `<path d="M22 46h36l14 26H8z" fill="${cor}"/>`;
  return SVG('0 0 80 140', `
    <circle class="lampada-luz" cx="40" cy="84" r="56" fill="url(#pi-claridade)"/>
    <path d="M40 0v46" stroke="#3B2A20" stroke-width="3"/>${forma}
    <circle cx="40" cy="74" r="7" fill="#FFE7A6"/>`);
}

