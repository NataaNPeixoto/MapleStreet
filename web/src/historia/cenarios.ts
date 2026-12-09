/**
 * O interior de cada loja da Maple Street, no palco da história (ADR 016, etapa 2).
 *
 * O cenário é feito de peças SVG soltas (janela, quadro, prateleiras, luminárias), cada uma com o próprio desenho
 * (`meet`) e posicionada em `historia.css` com unidades do palco (`cqw`/`cqh`): assim nenhuma peça se deforma nem
 * some num palco estreito (celular em pé), largo (tablet) ou quase quadrado (desktop e celular deitado).
 *
 * - `.interior` fica atrás dos atores e recebe a luz da hora (`--interior`, filtro por `html[data-hora]`); a janela
 *   mostra o céu da hora (gradiente com os tokens `--ceu-1…4`, astro, estrelas à noite e a silhueta da rua com as
 *   janelas acesas), e as luminárias brilham mais no fim de tarde e à noite (`--lampadas`).
 * - O móvel da frente (`.cenario-movel`) fica na frente de quem ele serve, pelo `data-lugar` do ator: no café, o
 *   balcão na frente do Marcus (ponta); no bistrô, a mesa na frente de quem janta (protagonista e meio), com o
 *   garçom em pé do lado; na farmácia, o balcão só na frente do farmacêutico (ponta); no estúdio, a mesa na frente
 *   dos dois da direita; no mercado, o caixa (esteira e registradora) na frente da Rosa (ponta); na estação, o guichê
 *   na frente do Frank (ponta).
 *
 * Nenhum texto do cenário é necessário para entender a cena: tudo é decorativo (`aria-hidden`).
 */

const SVG = (viewBox: string, conteudo: string, extra = '') =>
  `<svg viewBox="${viewBox}" aria-hidden="true" focusable="false"${extra}>${conteudo}</svg>`;

/** Gradientes e padrões do interior (uma vez por palco; o palco é único na página). */
const DEFINICOES = `<svg class="cenario-definicoes" width="0" height="0" aria-hidden="true" focusable="false">
  <defs>
    <linearGradient id="pi-ceu" x1="0" y1="0" x2="0" y2="1">
      <stop offset="0" class="ceu-p1"/><stop offset=".45" class="ceu-p2"/><stop offset=".78" class="ceu-p3"/><stop offset="1" class="ceu-p4"/>
    </linearGradient>
    <radialGradient id="pi-claridade"><stop offset="0" stop-color="#FFE9A8" stop-opacity=".95"/><stop offset=".45" stop-color="#FFD27A" stop-opacity=".45"/><stop offset="1" stop-color="#FFC861" stop-opacity="0"/></radialGradient>
    <radialGradient id="pi-claridade-verde"><stop offset="0" stop-color="#9BF0C2" stop-opacity=".9"/><stop offset="1" stop-color="#3FD08A" stop-opacity="0"/></radialGradient>
    <pattern id="pi-ripas" width="400" height="14" patternUnits="userSpaceOnUse"><path d="M0 13.5h400" stroke="#000" stroke-opacity=".14" stroke-width="1.6"/></pattern>
    <pattern id="pi-xadrez" width="20" height="20" patternUnits="userSpaceOnUse"><rect width="20" height="20" fill="#FFFDF8"/><rect width="10" height="10" fill="#C23B3B" opacity=".85"/><rect x="10" y="10" width="10" height="10" fill="#C23B3B" opacity=".85"/></pattern>
  </defs>
</svg>`;

/**
 * O céu da hora visto por uma janela: gradiente do céu, astro (sol de manhã, à tarde e no fim de tarde; lua à
 * noite), estrelas, a silhueta dos prédios da rua e as janelas deles (acesas à noite pelos tokens da hora).
 */
function ceuDaJanela(x: number, y: number, w: number, h: number, recorte: string): string {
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
function luminaria(cor: string, cupula: 'sino' | 'cone' = 'sino'): string {
  const forma = cupula === 'sino'
    ? `<path d="M10 70a30 30 0 0 1 60 0z" fill="${cor}"/><path d="M10 70h60" stroke="#000" stroke-opacity=".2" stroke-width="3"/>`
    : `<path d="M22 46h36l14 26H8z" fill="${cor}"/>`;
  return SVG('0 0 80 140', `
    <circle class="lampada-luz" cx="40" cy="84" r="56" fill="url(#pi-claridade)"/>
    <path d="M40 0v46" stroke="#3B2A20" stroke-width="3"/>${forma}
    <circle cx="40" cy="74" r="7" fill="#FFE7A6"/>`);
}

const MOLDURA = (w: number, h: number, cor: string) =>
  `<rect x="0" y="0" width="${w}" height="${h}" rx="12" fill="${cor}"/>`;

// ---------- café ----------

const CAFE = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela">${SVG('0 0 250 190', `
      <defs><clipPath id="pi-recorte-cafe"><rect x="14" y="14" width="222" height="150" rx="4"/></clipPath></defs>
      ${MOLDURA(250, 178, '#5A2A1C')}
      ${ceuDaJanela(14, 14, 222, 150, 'pi-recorte-cafe')}
      <path d="M125 14v150M14 92h222" stroke="#5A2A1C" stroke-width="8"/>
      <rect x="-6" y="172" width="262" height="14" rx="4" fill="#7C3B22"/>
      <g transform="translate(28 150)"><rect x="0" y="6" width="34" height="22" rx="5" fill="#C8432E"/><circle cx="10" cy="0" r="12" fill="#5E8C4A"/><circle cx="24" cy="-4" r="10" fill="#6FA055"/></g>`)}</span>
    <span class="peca peca-prateleira">${SVG('0 0 170 120', `
      <rect x="0" y="40" width="170" height="10" rx="2" fill="#8B4A2B"/>
      <rect x="10" y="14" width="24" height="26" rx="5" fill="#E6C08F"/><rect x="12" y="8" width="20" height="8" rx="2" fill="#8B4A2B"/>
      <rect x="44" y="6" width="28" height="34" rx="5" fill="#C8432E"/><rect x="46" y="0" width="24" height="8" rx="2" fill="#5A2A1C"/>
      <rect x="82" y="16" width="22" height="24" rx="5" fill="#5E8C4A"/><rect x="114" y="10" width="44" height="30" rx="6" fill="#F2B33D"/>
      <rect x="0" y="108" width="170" height="10" rx="2" fill="#8B4A2B"/>
      ${[16, 52, 88, 124].map(cx => `<path d="M${cx} 82h26v14a13 13 0 0 1-26 0z" fill="#FFF6E6" stroke="#C9A27C" stroke-width="2"/><path d="M${cx + 26} 86a6 6 0 0 1 0 12" fill="none" stroke="#FFF6E6" stroke-width="4"/>`).join('')}`)}</span>
    <span class="peca peca-quadro">${SVG('0 0 230 160', `
      <rect x="4" y="4" width="222" height="152" rx="8" fill="#33403A" stroke="#A8754F" stroke-width="8"/>
      <text x="115" y="46" text-anchor="middle" font-family="Shrikhand, cursive" font-size="28" fill="#F2B33D">today</text>
      ${[74, 104, 134].map((y, i) => `<path d="M28 ${y}h${[108, 92, 100][i]}" stroke="#F4EBD6" stroke-width="5" stroke-linecap="round" stroke-dasharray="${['14 7', '22 6', '10 8'][i]}" opacity=".85"/><text x="204" y="${y + 8}" text-anchor="end" font-family="Young Serif, serif" font-size="24" fill="#F4EBD6">$${[4, 3, 3][i]}</text>`).join('')}`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2A1F17')}</span>
    <span class="peca peca-luminaria peca-luminaria-2">${luminaria('#2A1F17')}</span>
  </div>
  <div class="cenario-movel cenario-balcao">${SVG('0 0 400 100', `
    <rect x="0" y="0" width="400" height="16" fill="#E6C08F"/><rect x="0" y="16" width="400" height="84" fill="#8B4A2B"/>
    <rect x="0" y="16" width="400" height="84" fill="url(#pi-ripas)"/><path d="M0 17h400" stroke="#5E2F1A" stroke-width="3"/>`, ' preserveAspectRatio="none"')}</div>`;

// ---------- bistrô (restaurante) ----------

const RESTAURANTE = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janela-arco">${SVG('0 0 200 250', `
      <defs><clipPath id="pi-recorte-bistro"><path d="M16 236V100a84 84 0 0 1 168 0v136z"/></clipPath></defs>
      <path d="M0 250V100a100 100 0 0 1 200 0v150z" fill="#4A2A22"/>
      ${ceuDaJanela(16, 16, 168, 220, 'pi-recorte-bistro')}
      <path d="M100 16v220M16 140h168" stroke="#4A2A22" stroke-width="7"/>
      <rect x="-8" y="236" width="216" height="14" rx="4" fill="#6B3A2A"/>`)}</span>
    <span class="peca peca-quadros">${SVG('0 0 230 140', `
      <rect x="0" y="6" width="120" height="96" rx="4" fill="#C99A4E"/><rect x="10" y="16" width="100" height="76" fill="#F6E1B8"/>
      <circle cx="80" cy="40" r="12" fill="#F2B33D"/><path d="M10 92l30-34 24 22 18-14 28 26z" fill="#6F9A5C"/>
      <rect x="140" y="26" width="90" height="114" rx="4" fill="#C99A4E"/><rect x="150" y="36" width="70" height="94" fill="#2F4A3F"/>
      <path d="M176 64h10v16c8 6 8 30 0 40h-10c-8-10-8-34 0-40z" fill="#7C2234"/><circle cx="200" cy="112" r="6" fill="#8E5A9E"/><circle cx="208" cy="104" r="6" fill="#8E5A9E"/><circle cx="212" cy="116" r="6" fill="#8E5A9E"/>`)}</span>
    <span class="peca peca-garrafas">${SVG('0 0 160 70', `
      <rect x="0" y="58" width="160" height="10" rx="2" fill="#5C3B30"/>
      ${[10, 34, 58, 82, 106, 130].map((x, i) => `<path d="M${x + 6} 14h8v10c6 4 6 10 6 14v20h-20v-20c0-4 0-10 6-14z" fill="${['#2F5D50', '#7C2234', '#3B4F2A', '#7C2234', '#2F5D50', '#5A2A1C'][i]}"/>`).join('')}`)}</span>
    <span class="peca peca-luminaria peca-luminaria-mesa">${luminaria('#C9573F')}</span>
  </div>
  <div class="cenario-movel cenario-mesa">
    ${SVG('0 0 400 100', `<rect x="0" y="0" width="400" height="12" fill="#F1E6D6"/><rect x="0" y="12" width="400" height="88" fill="url(#pi-xadrez)"/><path d="M0 13h400" stroke="#A33232" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-mesa-itens">${SVG('0 0 160 70', `
      <circle class="lampada-luz" cx="80" cy="14" r="26" fill="url(#pi-claridade)"/>
      <rect x="74" y="22" width="12" height="46" rx="3" fill="#F7EFE0"/><path d="M80 6c6 7 5 13 0 16-5-3-6-9 0-16z" fill="#FFB547"/>
      <ellipse cx="34" cy="66" rx="30" ry="5" fill="#FFFFFF" stroke="#E0D3C0" stroke-width="2"/>
      <path d="M118 34h18l-2 14a7 7 0 0 1-14 0z" fill="#E9D6E8" opacity=".8"/><path d="M127 54v12M120 68h14" stroke="#E9D6E8" stroke-width="3"/>`)}</span>
  </div>`;

// ---------- farmácia (saúde) ----------

const SAUDE = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela">${SVG('0 0 210 170', `
      <defs><clipPath id="pi-recorte-farmacia"><rect x="12" y="12" width="186" height="140" rx="4"/></clipPath></defs>
      ${MOLDURA(210, 164, '#FFFFFF')}
      ${ceuDaJanela(12, 12, 186, 140, 'pi-recorte-farmacia')}
      <path d="M105 12v140" stroke="#FFFFFF" stroke-width="8"/>
      <rect x="-6" y="156" width="222" height="12" rx="4" fill="#9CC3B3"/>`)}</span>
    <span class="peca peca-cruz">${SVG('0 0 120 120', `
      <circle class="lampada-luz" cx="60" cy="60" r="58" fill="url(#pi-claridade-verde)"/>
      <rect x="18" y="18" width="84" height="84" rx="14" fill="#FFFFFF" stroke="#CDE7DA" stroke-width="5"/>
      <path d="M50 30h20v20h20v20H70v20H50V70H30V50h20z" fill="#1E8A72"/>`)}</span>
    <span class="peca peca-prateleiras">${SVG('0 0 300 210', `
      <rect x="0" y="0" width="300" height="210" rx="8" fill="#F7FBF9" stroke="#B9D6CA" stroke-width="6"/>
      ${[66, 134, 202].map(y => `<rect x="6" y="${y - 6}" width="288" height="6" fill="#9CC3B3"/>`).join('')}
      ${[[16, 22, '#F28B82', 38], [44, 28, '#7FB3E8', 32], [80, 18, '#F7D36B', 40], [104, 30, '#B79BDB', 30], [142, 24, '#7FC9A7', 36], [174, 26, '#F2A65E', 34], [208, 22, '#7FB3E8', 40], [238, 34, '#F28B82', 30], [278, 12, '#7FC9A7', 26]]
        .map(([x, w, cor, h]) => `<rect x="${x}" y="${60 - Number(h)}" width="${w}" height="${h}" rx="3" fill="${cor}"/><rect x="${Number(x) + 4}" y="${68 - Number(h)}" width="${Number(w) - 8}" height="5" rx="2" fill="#FFFFFF" opacity=".75"/>`).join('')}
      ${[[18, '#7FC9A7'], [50, '#F28B82'], [82, '#7FB3E8'], [114, '#F7D36B']].map(([x, cor]) => `<rect x="${x}" y="100" width="20" height="28" rx="6" fill="${cor}"/><rect x="${Number(x) + 4}" y="94" width="12" height="8" rx="2" fill="#FFFFFF"/>`).join('')}
      <rect x="150" y="98" width="62" height="30" rx="4" fill="#B79BDB"/><rect x="220" y="90" width="66" height="38" rx="4" fill="#F2A65E"/>
      ${[[20, 44, '#F7D36B'], [74, 30, '#7FB3E8'], [112, 52, '#7FC9A7'], [172, 36, '#F28B82'], [216, 60, '#B79BDB']].map(([x, w, cor]) => `<rect x="${x}" y="166" width="${w}" height="30" rx="4" fill="${cor}"/>`).join('')}`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#1E8A72', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-balcao-farmacia">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="14" fill="#CFE5DB"/><rect x="0" y="14" width="300" height="86" fill="#FFFFFF"/><rect x="0" y="56" width="300" height="10" fill="#1E8A72"/><path d="M0 15h300" stroke="#9CC3B3" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-balcao-itens">${SVG('0 0 120 60', `
      <path d="M14 20h34l-4 40H18z" fill="#E7D3B4"/><path d="M22 20a9 9 0 0 1 18 0" fill="none" stroke="#C9A27C" stroke-width="3"/><path d="M27 38h8M31 34v8" stroke="#1E8A72" stroke-width="3"/>
      <rect x="66" y="26" width="46" height="34" rx="5" fill="#3A3F4A"/><rect x="72" y="32" width="34" height="10" rx="2" fill="#9BF0C2"/>`)}</span>
  </div>`;

// ---------- estúdio (trabalho) ----------

const TRABALHO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janelao">${SVG('0 0 340 210', `
      <defs><clipPath id="pi-recorte-estudio"><rect x="10" y="10" width="320" height="186"/></clipPath></defs>
      <rect x="0" y="0" width="340" height="206" rx="6" fill="#3A3F4A"/>
      ${ceuDaJanela(10, 10, 320, 186, 'pi-recorte-estudio')}
      <path d="M116 10v186M224 10v186" stroke="#3A3F4A" stroke-width="7"/>
      <rect x="-6" y="200" width="352" height="10" rx="3" fill="#C9B79B"/>`)}</span>
    <span class="peca peca-postits">${SVG('0 0 200 140', `
      <rect x="0" y="0" width="200" height="140" rx="6" fill="#FFFFFF" stroke="#D9D2C4" stroke-width="5"/>
      ${[[18, 18, '#FFE27A', -4], [74, 14, '#FF9FB2', 3], [130, 20, '#8FD3C1', -2], [24, 78, '#9CC2F2', 4], [80, 80, '#FFB870', -3]]
        .map(([x, y, cor, r]) => `<g transform="rotate(${r} ${Number(x) + 22} ${Number(y) + 22})"><rect x="${x}" y="${y}" width="44" height="44" rx="2" fill="${cor}"/><path d="M${Number(x) + 8} ${Number(y) + 16}h26M${Number(x) + 8} ${Number(y) + 26}h18" stroke="#2A1F17" stroke-opacity=".35" stroke-width="3" stroke-linecap="round"/></g>`).join('')}
      <path d="M138 124v-18M152 124v-30M166 124v-22M180 124v-40" stroke="#34496E" stroke-width="8"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2A2E36', 'cone')}</span>
    <span class="peca peca-luminaria peca-luminaria-2">${luminaria('#2A2E36', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-trabalho">
    ${SVG('0 0 400 100', `<rect x="0" y="0" width="400" height="14" fill="#FFFFFF"/><rect x="0" y="14" width="400" height="86" fill="#E8D9BF"/><path d="M0 15h400" stroke="#C9B79B" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-monitor">${SVG('0 0 130 90', `
      <rect x="8" y="0" width="114" height="70" rx="7" fill="#3A3F4A"/><rect x="15" y="7" width="100" height="52" rx="3" fill="#CFE4F7"/>
      <path d="M22 46l20-16 16 10 22-20 28 18" fill="none" stroke="#34496E" stroke-width="4" stroke-linejoin="round"/>
      <rect x="56" y="70" width="18" height="12" fill="#3A3F4A"/><rect x="40" y="82" width="50" height="6" rx="3" fill="#3A3F4A"/>`)}</span>
    <span class="cenario-caneca">${SVG('0 0 40 40', '<path d="M6 8h22v22a8 8 0 0 1-8 8h-6a8 8 0 0 1-8-8z" fill="#C8432E"/><path d="M28 14a7 7 0 0 1 0 14" fill="none" stroke="#C8432E" stroke-width="4"/>')}</span>
  </div>`;

// ---------- mercado ----------

/** Uma fileira de produtos numa prateleira: caixas, latas e frutas, nas cores do Fresh Market. */
function fileira(y: number, itens: [string, number, number][]): string {
  let x = 10;
  return itens.map(([cor, w, h]) => {
    const peca = w === h
      ? `<circle cx="${x + w / 2}" cy="${y - h / 2}" r="${w / 2}" fill="${cor}"/><circle cx="${x + w / 2 - 3}" cy="${y - h / 2 - 3}" r="2.5" fill="#fff" opacity=".45"/>`
      : `<rect x="${x}" y="${y - h}" width="${w}" height="${h}" rx="3" fill="${cor}"/><rect x="${x + 3}" y="${y - h + 6}" width="${w - 6}" height="5" rx="2" fill="#FFFFFF" opacity=".7"/>`;
    x += w + 4;
    return peca;
  }).join('');
}

const MERCADO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela">${SVG('0 0 220 170', `
      <defs><clipPath id="pi-recorte-mercado"><rect x="12" y="12" width="196" height="140" rx="4"/></clipPath></defs>
      ${MOLDURA(220, 164, '#4F6A19')}
      ${ceuDaJanela(12, 12, 196, 140, 'pi-recorte-mercado')}
      <path d="M110 12v140" stroke="#4F6A19" stroke-width="8"/>
      <path d="M6 4h208l-10 22H16z" fill="#5C7F1E"/><path d="M26 4v22M58 4v22M90 4v22M122 4v22M154 4v22M186 4v22" stroke="#F7F1DC" stroke-width="12"/>
      <rect x="-6" y="156" width="232" height="12" rx="4" fill="#C58A4E"/>`)}</span>
    <span class="peca peca-placa-corredor">${SVG('0 0 130 90', `
      <path d="M30 0v22M100 0v22" stroke="#3B2A20" stroke-width="3"/>
      <rect x="4" y="20" width="122" height="54" rx="10" fill="#5C7F1E" stroke="#F7F1DC" stroke-width="4"/>
      <text x="65" y="56" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="24" letter-spacing="2" fill="#F7F1DC">AISLE 3</text>`)}</span>
    <span class="peca peca-prateleiras-mercado">${SVG('0 0 300 220', `
      <rect x="0" y="0" width="300" height="220" rx="6" fill="#E8DCC2" stroke="#B59A6E" stroke-width="6"/>
      ${[70, 140, 210].map(y => `<rect x="6" y="${y - 6}" width="288" height="8" fill="#B59A6E"/><rect x="6" y="${y + 2}" width="288" height="4" fill="#9C8058"/>`).join('')}
      ${fileira(64, [['#E5534B', 24, 24], ['#E5534B', 24, 24], ['#F2B33D', 24, 24], ['#F29B3B', 24, 24], ['#9BC24A', 24, 24], ['#9BC24A', 24, 24], ['#F2E05A', 30, 18], ['#F2E05A', 30, 18], ['#7FAE3A', 24, 24]])}
      ${fileira(134, [['#C8432E', 22, 32], ['#C8432E', 22, 32], ['#5B8FD9', 22, 32], ['#5B8FD9', 22, 32], ['#F2B33D', 36, 44], ['#F7F1DC', 22, 30], ['#F7F1DC', 22, 30], ['#6B8E23', 26, 40], ['#E8A42A', 26, 36], ['#B79BDB', 22, 30]])}
      ${fileira(204, [['#F7F1DC', 30, 50], ['#F7F1DC', 30, 50], ['#5B8FD9', 30, 50], ['#E8A42A', 36, 30], ['#C58A4E', 36, 30], ['#C58A4E', 36, 30], ['#F2B8C6', 30, 40], ['#9CD3C3', 26, 44]])}`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#4F6A19', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-caixa">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="16" fill="#3A3F4A"/><path d="M0 8h300" stroke="#5A606C" stroke-width="2" stroke-dasharray="14 10"/><rect x="0" y="16" width="300" height="84" fill="#5C7F1E"/><rect x="0" y="16" width="300" height="84" fill="url(#pi-ripas)"/><path d="M0 17h300" stroke="#4F6A19" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-caixa-itens">${SVG('0 0 150 70', `
      <path d="M8 70V34h46v36z" fill="#F7F1DC"/><path d="M8 34l6-10h34l6 10" fill="#E8DCC2"/><circle cx="22" cy="22" r="8" fill="#E5534B"/><rect x="30" y="12" width="12" height="20" rx="3" fill="#F2B33D"/><path d="M14 48h34" stroke="#5C7F1E" stroke-width="4"/>
      <rect x="80" y="34" width="62" height="36" rx="5" fill="#3A3F4A"/><rect x="86" y="40" width="50" height="10" rx="2" fill="#9BF0C2"/>
      <path d="M92 58h8M106 58h8M120 58h8" stroke="#C9CED6" stroke-width="5" stroke-linecap="round"/><path d="M96 34V18h30v16" fill="#C9CED6"/><rect x="100" y="20" width="22" height="8" rx="2" fill="#FFFFFF"/>`)}</span>
  </div>`;

// ---------- estação ----------

const ESTACAO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janela-arco">${SVG('0 0 200 250', `
      <defs><clipPath id="pi-recorte-estacao"><path d="M16 236V100a84 84 0 0 1 168 0v136z"/></clipPath></defs>
      <path d="M0 250V100a100 100 0 0 1 200 0v150z" fill="#3E2A5A"/>
      ${ceuDaJanela(16, 16, 168, 220, 'pi-recorte-estacao')}
      <g clip-path="url(#pi-recorte-estacao)">
        <rect x="16" y="196" width="168" height="40" fill="#8C7B63"/>
        <rect x="10" y="160" width="150" height="40" rx="10" fill="#2F5DA8"/><rect x="10" y="186" width="150" height="6" fill="#F2B33D"/>
        ${[22, 54, 86, 118].map(x => `<rect x="${x}" y="166" width="24" height="16" rx="3" fill="#CFE4F7"/>`).join('')}
      </g>
      <path d="M100 16v220M16 140h168" stroke="#3E2A5A" stroke-width="7"/>
      <rect x="-8" y="236" width="216" height="14" rx="4" fill="#5A3F7E"/>`)}</span>
    <span class="peca peca-quadro-horarios">${SVG('0 0 260 150', `
      <rect x="4" y="4" width="252" height="142" rx="8" fill="#1F2430" stroke="#5A3F7E" stroke-width="8"/>
      <text x="130" y="38" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" letter-spacing="3" fill="#F2B33D">DEPARTURES</text>
      ${[62, 88, 114].map((y, i) => `<rect x="20" y="${y - 12}" width="44" height="16" rx="2" fill="#F2B33D" opacity=".9"/><path d="M76 ${y - 4}h${[110, 92, 120][i]}" stroke="#F4EBD6" stroke-width="7" stroke-dasharray="${['12 5', '18 5', '10 6'][i]}" opacity=".85"/><rect x="214" y="${y - 12}" width="24" height="16" rx="2" fill="${i === 1 ? '#E5534B' : '#3FA06A'}"/>`).join('')}`)}</span>
    <span class="peca peca-relogio">${SVG('0 0 100 120', `
      <path d="M50 0v18" stroke="#3B2A20" stroke-width="4"/>
      <circle cx="50" cy="66" r="46" fill="#3E2A5A"/><circle cx="50" cy="66" r="39" fill="#FFF8E7"/>
      ${Array.from({ length: 12 }, (_, i) => `<path d="M50 ${i % 3 === 0 ? 31 : 33}v6" stroke="#3E2A5A" stroke-width="${i % 3 === 0 ? 4 : 2.5}" stroke-linecap="round" transform="rotate(${i * 30} 50 66)"/>`).join('')}
      <path d="M50 66L38 52" stroke="#2A1F17" stroke-width="5" stroke-linecap="round"/><path d="M50 66L68 44" stroke="#2A1F17" stroke-width="3.5" stroke-linecap="round"/><circle cx="50" cy="66" r="4" fill="#C8432E"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#3E2A5A', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-guiche">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="14" fill="#C58A4E"/><rect x="0" y="14" width="300" height="86" fill="#5A3F7E"/><rect x="0" y="14" width="300" height="86" fill="url(#pi-ripas)"/><path d="M0 15h300" stroke="#3E2A5A" stroke-width="3"/><rect x="20" y="40" width="260" height="10" fill="#E2B64C" opacity=".85"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-guiche-itens">${SVG('0 0 140 60', `
      <rect x="6" y="24" width="56" height="36" rx="5" fill="#3A3F4A"/><rect x="14" y="16" width="40" height="10" rx="2" fill="#C9CED6"/>
      <path d="M20 6h28v14H20z" fill="#FFF8E7"/><path d="M26 11h16" stroke="#2F5DA8" stroke-width="3"/>
      <g transform="rotate(-8 100 50)"><rect x="76" y="40" width="50" height="22" rx="3" fill="#FFF8E7" stroke="#C9A043" stroke-width="2"/><path d="M84 48h26M84 55h18" stroke="#5A3F7E" stroke-width="3" stroke-linecap="round"/></g>`)}</span>
  </div>`;

// ---------- loja genérica (tema sem interior próprio) ----------

const GENERICO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela">${SVG('0 0 250 190', `
      <defs><clipPath id="pi-recorte-generico"><rect x="14" y="14" width="222" height="150" rx="4"/></clipPath></defs>
      ${MOLDURA(250, 178, '#6B5747')}
      ${ceuDaJanela(14, 14, 222, 150, 'pi-recorte-generico')}
      <path d="M125 14v150" stroke="#6B5747" stroke-width="8"/>
      <rect x="-6" y="172" width="262" height="14" rx="4" fill="#8C6A4F"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#E8A42A')}</span>
  </div>`;

/** Interior de cada tema, pelo código do tema no banco. */
export const CENARIOS: Readonly<Record<string, string>> = {
  cafe: CAFE,
  restaurante: RESTAURANTE,
  saude: SAUDE,
  trabalho: TRABALHO,
  mercado: MERCADO,
  estacao: ESTACAO,
};

/** O interior do tema, ou o de uma loja genérica quando o tema ainda não tem um (ex.: um tema futuro do B1). */
export function cenarioDoTema(codigo: string): { classe: string; marcacao: string } {
  return Object.hasOwn(CENARIOS, codigo)
    ? { classe: `palco-${codigo}`, marcacao: CENARIOS[codigo] }
    : { classe: 'palco-generico', marcacao: GENERICO };
}
