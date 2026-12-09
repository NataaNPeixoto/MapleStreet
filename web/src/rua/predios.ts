/**
 * Fachadas grandes da Maple Street (ADR 016), em SVG desenhado no viewBox `w × 560` com o chão em y = 560.
 * Cada desenho devolve a base (`base`), as luzes que acendem no fim de tarde e à noite (`luz`) e o ponto mais alto
 * acima do telhado (`topo`, para a tabuleta). Os padrões (tijolos, toldos…) ficam em `montarDefinicoesDaRua()`, uma
 * vez por página, com ids prefixados por `ms-`.
 *
 * Regra das letras: nada menor que 20 unidades do desenho (a rua costuma ser desenhada a ~0,5 px por unidade);
 * texto menor que isso vira forma (a frase da placa do Bistro, o cardápio do cavalete, o "OPEN" da porta).
 */
export interface DesenhoDePredio {
  w: number;
  topo: number;
  base: string;
  luz: string;
}

/** Os padrões e gradientes usados pelas fachadas. Uma vez por página, num `<svg>` escondido. */
export function montarDefinicoesDaRua(): string {
  return `<svg class="definicoes-da-rua" width="0" height="0" aria-hidden="true" focusable="false" style="position:absolute">
  <defs>
    <pattern id="ms-tijolos" width="36" height="18" patternUnits="userSpaceOnUse"><path d="M0 9h36M0 18h36M18 0v9M0 9v9M36 9v9" stroke="#000" stroke-opacity=".12" stroke-width="1.6" fill="none"/></pattern>
    <pattern id="ms-ripas" width="200" height="16" patternUnits="userSpaceOnUse"><path d="M0 15.5h200" stroke="#000" stroke-opacity=".1" stroke-width="1.5"/></pattern>
    <pattern id="ms-azulejos" width="22" height="22" patternUnits="userSpaceOnUse"><path d="M0 21.5h22M21.5 0v22" stroke="#000" stroke-opacity=".08" stroke-width="1.2"/></pattern>
    <pattern id="ms-toldo-cafe" width="28" height="60" patternUnits="userSpaceOnUse"><rect width="14" height="60" fill="#FFF1DC"/><rect x="14" width="14" height="60" fill="#C8432E"/></pattern>
    <pattern id="ms-toldo-bistro" width="32" height="60" patternUnits="userSpaceOnUse"><rect width="16" height="60" fill="#F3E3C3"/><rect x="16" width="16" height="60" fill="#7C2234"/></pattern>
    <pattern id="ms-toldo-farm" width="24" height="60" patternUnits="userSpaceOnUse"><rect width="12" height="60" fill="#FFFFFF"/><rect x="12" width="12" height="60" fill="#1E8A72"/></pattern>
    <pattern id="ms-toldo-mercado" width="30" height="60" patternUnits="userSpaceOnUse"><rect width="15" height="60" fill="#F7F1DC"/><rect x="15" width="15" height="60" fill="#5C7F1E"/></pattern>
    <pattern id="ms-pedra" width="48" height="24" patternUnits="userSpaceOnUse"><path d="M0 23h48M0 11.5h48M24 0v11.5M0 11.5v12M48 11.5v12" stroke="#000" stroke-opacity=".1" stroke-width="1.5" fill="none"/></pattern>
    <pattern id="ms-toldo-generico" width="26" height="60" patternUnits="userSpaceOnUse"><rect width="13" height="60" fill="#FFF4DD"/><rect x="13" width="13" height="60" fill="#E8A42A"/></pattern>
    <pattern id="ms-lona" width="16" height="16" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="16" height="16" fill="#F2B33D"/><rect width="8" height="16" fill="#E8A42A"/></pattern>
    <pattern id="ms-zebra" width="20" height="20" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="20" height="20" fill="#F7F1E4"/><rect width="10" height="20" fill="#D8452E"/></pattern>
    <radialGradient id="ms-luz-quente" cx="50%" cy="55%" r="65%"><stop offset="0" stop-color="#FFF0B8"/><stop offset=".6" stop-color="#FFC861"/><stop offset="1" stop-color="#F29B3B"/></radialGradient>
    <linearGradient id="ms-reflexo" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#fff" stop-opacity=".55"/><stop offset=".35" stop-color="#fff" stop-opacity="0"/><stop offset=".55" stop-color="#fff" stop-opacity=".25"/><stop offset=".7" stop-color="#fff" stop-opacity="0"/></linearGradient>
  </defs>
</svg>`;
}

function janelaArco(x: number, y: number, w: number, h: number, acesa: boolean, luzes: string[], moldura = '#F6E7D2'): string {
  const d = `M${x} ${y + h}V${y + w / 2}a${w / 2} ${w / 2} 0 0 1 ${w} 0V${y + h}z`;
  if (acesa) luzes.push(`<path d="${d}" fill="url(#ms-luz-quente)"/><path d="M${x + w / 2} ${y + 6}V${y + h}M${x} ${y + h * 0.6}H${x + w}" stroke="#B5762A" stroke-opacity=".5" stroke-width="4"/>`);
  return `<path d="${d}" class="vidro"/><path d="${d}" fill="url(#ms-reflexo)"/><path d="${d}" fill="none" stroke="${moldura}" stroke-width="6"/>
    <path d="M${x + w / 2} ${y + 6}V${y + h}M${x} ${y + h * 0.6}H${x + w}" stroke="${moldura}" stroke-width="4"/>
    <rect x="${x - 8}" y="${y + h}" width="${w + 16}" height="9" rx="2" fill="${moldura}"/>`;
}

function janelaReta(x: number, y: number, w: number, h: number, acesa: boolean, luzes: string[], moldura = '#F6E7D2', cortina: string | null = null): string {
  const pano = cortina ? `<path d="M${x} ${y}h${w * 0.3}q-6 ${h * 0.5} 0 ${h}h-${w * 0.3}z" fill="${cortina}"/>` : '';
  if (acesa) luzes.push(`<rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#ms-luz-quente)"/>${cortina ? pano.replace('/>', ' opacity=".85"/>') : ''}`);
  return `<rect x="${x}" y="${y}" width="${w}" height="${h}" class="vidro"/><rect x="${x}" y="${y}" width="${w}" height="${h}" fill="url(#ms-reflexo)"/>
    ${pano}
    <rect x="${x}" y="${y}" width="${w}" height="${h}" fill="none" stroke="${moldura}" stroke-width="5"/>
    <path d="M${x + w / 2} ${y}V${y + h}" stroke="${moldura}" stroke-width="3.5"/>
    <rect x="${x - 6}" y="${y + h}" width="${w + 12}" height="8" rx="2" fill="${moldura}"/>`;
}

function floreira(x: number, y: number, w: number, cores = ['#E8506B', '#F2B33D', '#FF8FA8']): string {
  return `<rect x="${x}" y="${y}" width="${w}" height="12" rx="2" fill="#6B3A22"/>`
    + Array.from({ length: Math.floor(w / 9) }, (_, i) =>
      `<circle cx="${x + 5 + i * 9}" cy="${y - 2 - (i % 2) * 3}" r="5" fill="${i % 3 ? '#5E8C4A' : '#4C7A3C'}"/><circle cx="${x + 5 + i * 9}" cy="${y - 6 - (i % 2) * 3}" r="3" fill="${cores[i % cores.length]}"/>`).join('');
}

function vieira(x: number, y: number, w: number, n: number, padrao: string): string {
  const passo = w / n;
  let d = `M${x} ${y}`;
  for (let i = 0; i < n; i++) d += `q${passo / 2} ${passo * 0.7} ${passo} 0`;
  return `<path d="${d}z" fill="url(#${padrao})"/>`;
}

export function predioCafe(): DesenhoDePredio {
  const luzes: string[] = [];
  const base = `
    <rect x="18" y="128" width="324" height="432" fill="#C65A3E"/><rect x="18" y="128" width="324" height="432" fill="url(#ms-tijolos)"/>
    <path d="M40 112h280v18H40z" fill="#8E3524"/><path d="M146 112l34-26 34 26z" fill="#8E3524"/><circle cx="180" cy="104" r="7" fill="#F2B33D"/>
    <rect x="8" y="126" width="344" height="20" rx="3" fill="#7C2C1C"/>
    ${Array.from({ length: 17 }, (_, i) => `<rect x="${16 + i * 20}" y="146" width="10" height="8" fill="#7C2C1C"/>`).join('')}
    ${janelaArco(46, 168, 62, 92, true, luzes)}${janelaArco(149, 168, 62, 92, false, luzes)}${janelaArco(252, 168, 62, 92, true, luzes)}
    ${floreira(142, 270, 76)}
    <rect x="34" y="290" width="292" height="50" rx="8" fill="#2A1F17"/><rect x="40" y="296" width="280" height="38" rx="5" fill="none" stroke="#D9A54C" stroke-width="2"/>
    <text x="180" y="326" text-anchor="middle" font-family="Shrikhand, cursive" font-size="27" fill="#F6D9A6">Maple Café</text>
    <g class="toldo"><path d="M24 348h312l10 30H14z" fill="url(#ms-toldo-cafe)"/>${vieira(14, 378, 332, 12, 'ms-toldo-cafe')}</g>
    <rect x="32" y="398" width="184" height="148" fill="#7C2C1C"/>
    <rect x="40" y="406" width="168" height="132" class="vidro"/>
    <g opacity=".9"><rect x="48" y="490" width="152" height="10" fill="#8B4A2B"/><rect x="58" y="470" width="22" height="20" rx="3" fill="#FFF6E6"/><rect x="88" y="462" width="30" height="28" rx="4" fill="#3E3A36"/><circle cx="160" cy="478" r="13" fill="#F2B33D"/><path d="M147 478h26" stroke="#B5762A" stroke-width="2"/></g>
    <path d="M70 432q10-10 20 0t20 0M118 432q10-10 20 0t20 0" fill="none" stroke="#B5762A" stroke-width="3" stroke-linecap="round" opacity=".7"/>
    <rect x="40" y="406" width="168" height="132" fill="url(#ms-reflexo)"/>
    <rect x="232" y="394" width="96" height="166" fill="#7C2C1C"/>
    <rect class="vao" x="240" y="402" width="80" height="158"/>
    <rect class="claridade" x="240" y="402" width="80" height="158" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="240" y="402" width="80" height="158" fill="#5A2A1C"/><rect x="250" y="412" width="60" height="64" rx="3" class="vidro"/><rect x="250" y="412" width="60" height="64" fill="url(#ms-reflexo)"/>
      <rect x="258" y="484" width="44" height="16" rx="3" fill="#FFF6E6"/><path d="M266 492h28" stroke="#B4461E" stroke-width="4" stroke-linecap="round"/>
      <rect x="250" y="508" width="60" height="44" rx="3" fill="none" stroke="#3D1A10" stroke-width="3"/><circle cx="308" cy="490" r="4" fill="#F2B33D"/></g>
    <rect x="226" y="552" width="108" height="8" fill="#9C8A78"/>
    <g class="gancho"><path d="M342 300h18" stroke="#2A1F17" stroke-width="4"/><path d="M352 300v10" stroke="#2A1F17" stroke-width="2"/><circle cx="352" cy="330" r="20" fill="#FFF1DC" stroke="#2A1F17" stroke-width="4"/><path d="M342 324h18v6a9 9 0 0 1-18 0z" fill="#C8432E"/><path d="M360 326a4 4 0 0 1 0 7" stroke="#C8432E" stroke-width="2.5" fill="none"/></g>`;
  luzes.push('<rect x="40" y="406" width="168" height="132" fill="url(#ms-luz-quente)" opacity=".55"/><rect x="250" y="412" width="60" height="64" fill="url(#ms-luz-quente)"/>');
  return { w: 360, topo: 86, base, luz: luzes.join('') };
}

export function predioBistro(): DesenhoDePredio {
  const luzes: string[] = [];
  const base = `
    <path d="M20 96h340l-20-44H40z" fill="#4A4F63"/><path d="M40 52h300" stroke="#2F3344" stroke-width="6"/>
    ${[86, 168, 250].map((x, i) => `<path d="M${x} 96v-34h46v34z" fill="#5A6078"/>${janelaReta(x + 8, 66, 30, 26, i !== 1, luzes, '#F3E3C3')}`).join('')}
    <rect x="20" y="96" width="340" height="464" fill="#2E5B4E"/><rect x="20" y="96" width="340" height="464" fill="url(#ms-ripas)"/>
    <rect x="12" y="96" width="356" height="14" fill="#1D3B33"/>
    ${[48, 152, 256].map((x, i) => `<rect x="${x - 14}" y="134" width="12" height="104" fill="#C9A35B"/><rect x="${x + 76}" y="134" width="12" height="104" fill="#C9A35B"/>${janelaReta(x, 134, 74, 104, i !== 2, luzes, '#F3E3C3', '#B23A48')}`).join('')}
    <rect x="12" y="252" width="356" height="10" fill="#1D3B33"/>
    <ellipse cx="190" cy="300" rx="112" ry="35" fill="#F3E3C3" stroke="#1D3B33" stroke-width="4"/>
    <text x="190" y="313" text-anchor="middle" font-family="Shrikhand, cursive" font-size="34" fill="#2E5B4E">Bistro</text>
    <g class="toldo"><path d="M26 342h328l10 26H16z" fill="url(#ms-toldo-bistro)"/>${vieira(16, 368, 348, 11, 'ms-toldo-bistro')}</g>
    <path d="M30 392q80 22 160 0t160 0" fill="none" stroke="#1D3B33" stroke-width="1.6"/>
    ${Array.from({ length: 11 }, (_, i) => {
      const x = 40 + i * 30;
      const y = 396 + Math.sin((i / 10) * Math.PI * 2) * -8 + 6;
      luzes.push(`<circle cx="${x}" cy="${y.toFixed(1)}" r="5" fill="#FFE9A8"/>`);
      return `<circle cx="${x}" cy="${y.toFixed(1)}" r="4" fill="#E9DDBE"/>`;
    }).join('')}
    <path d="M36 548V452a72 52 0 0 1 144 0v96z" fill="#1D3B33"/>
    <path d="M44 548V454a64 44 0 0 1 128 0v94z" class="vidro"/>
    <g opacity=".9"><rect x="64" y="500" width="88" height="8" fill="#F3E3C3"/><rect x="104" y="486" width="6" height="14" fill="#FFF6E6"/><path d="M107 480q3 3 0 6" stroke="#FFC861" stroke-width="3"/><path d="M80 508v38M136 508v38" stroke="#5E2F1A" stroke-width="4"/></g>
    <path d="M44 548V454a64 44 0 0 1 128 0v94z" fill="url(#ms-reflexo)"/>
    <path d="M226 560V448a46 46 0 0 1 92 0v112z" fill="#1D3B33"/>
    <path class="vao" d="M234 560V450a38 38 0 0 1 76 0v110z"/>
    <path class="claridade" d="M234 560V450a38 38 0 0 1 76 0v110z" fill="url(#ms-luz-quente)"/>
    <g class="porta"><path d="M234 560V450a38 38 0 0 1 76 0v110z" fill="#6B3B23"/><path d="M244 470a28 28 0 0 1 56 0v20h-56z" class="vidro"/><rect x="244" y="500" width="56" height="50" rx="3" fill="none" stroke="#4A2715" stroke-width="3"/><circle cx="300" cy="512" r="4" fill="#F2B33D"/></g>
    <rect x="330" y="470" width="30" height="42" rx="3" fill="#2A1F17" stroke="#8B4A2B" stroke-width="3"/><path d="M337 482h16M337 492h12M337 502h14" stroke="#F4EBD6" stroke-width="2" stroke-linecap="round"/>`;
  luzes.push('<path d="M44 548V454a64 44 0 0 1 128 0v94z" fill="url(#ms-luz-quente)" opacity=".7"/>');
  return { w: 380, topo: 52, base, luz: luzes.join('') };
}

export function predioFarmacia(): DesenhoDePredio {
  const luzes: string[] = [];
  const base = `
    <rect x="16" y="150" width="308" height="410" fill="#F4F1EA"/><rect x="16" y="150" width="308" height="410" fill="url(#ms-azulejos)"/>
    <rect x="16" y="470" width="308" height="90" fill="#9CD3C3"/>
    <rect x="8" y="134" width="324" height="20" rx="3" fill="#1E7767"/><rect x="24" y="124" width="292" height="12" fill="#2A8F7B"/>
    ${[40, 132, 224].map((x, i) => `${janelaReta(x, 178, 76, 80, i === 1, luzes, '#1E7767')}<g opacity=".55">${Array.from({ length: 6 }, (_, k) => `<path d="M${x} ${184 + k * 8}h76" stroke="#F4F1EA" stroke-width="3"/>`).join('')}</g>`).join('')}
    <rect x="28" y="286" width="232" height="44" rx="6" fill="#1E7767"/>
    <text x="144" y="316" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" letter-spacing="5" fill="#FFFFFF">PHARMACY</text>
    <g class="letreiro-neon"><rect x="274" y="280" width="56" height="56" rx="10" fill="#0F3D35"/><path d="M294 288h16v16h16v16h-16v16h-16v-16h-16v-16h16z" fill="#3FE0A8"/></g>
    <g class="toldo"><path d="M22 344h296l8 22H14z" fill="url(#ms-toldo-farm)"/>${vieira(14, 366, 312, 13, 'ms-toldo-farm')}</g>
    <rect x="30" y="384" width="170" height="162" fill="#1E7767"/><rect x="38" y="392" width="154" height="146" class="vidro"/>
    <g opacity=".92"><path d="M38 436h154M38 482h154" stroke="#1E7767" stroke-width="4"/>
      <rect x="48" y="412" width="14" height="22" rx="3" fill="#D98A2B"/><rect x="68" y="418" width="12" height="16" rx="3" fill="#5B8FD9"/><rect x="88" y="410" width="26" height="24" rx="2" fill="#fff"/><path d="M98 414h6v6h6v6h-6v6h-6v-6h-6v-6h6z" fill="#E5534B"/><rect x="122" y="416" width="18" height="18" rx="9" fill="#F2B8C6"/><rect x="148" y="412" width="30" height="22" rx="2" fill="#FBD38D"/>
      <rect x="50" y="458" width="20" height="22" rx="4" fill="#9CD3C3"/><rect x="78" y="462" width="34" height="18" rx="2" fill="#fff"/><circle cx="134" cy="470" r="10" fill="#fff" stroke="#1E7767" stroke-width="2"/><rect x="152" y="458" width="16" height="22" rx="3" fill="#E5534B"/></g>
    <rect x="38" y="392" width="154" height="146" fill="url(#ms-reflexo)"/>
    <rect x="214" y="384" width="100" height="176" fill="#1E7767"/>
    <rect class="vao" x="222" y="392" width="84" height="168"/>
    <rect class="claridade" x="222" y="392" width="84" height="168" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="222" y="392" width="42" height="168" class="vidro" stroke="#15584C" stroke-width="3"/><rect x="222" y="392" width="42" height="168" fill="url(#ms-reflexo)"/></g>
    <g class="porta-desliza d"><rect x="264" y="392" width="42" height="168" class="vidro" stroke="#15584C" stroke-width="3"/><rect x="264" y="392" width="42" height="168" fill="url(#ms-reflexo)"/></g>`;
  luzes.push('<rect x="38" y="392" width="154" height="146" fill="url(#ms-luz-quente)" opacity=".5"/><rect x="28" y="286" width="232" height="44" rx="6" fill="#2A8F7B" opacity=".5"/>');
  return { w: 340, topo: 124, base, luz: luzes.join('') };
}

export function predioEstudio(): DesenhoDePredio {
  const luzes: string[] = [];
  const acesas = new Set([1, 4, 5, 9]);
  let grade = '';
  for (let r = 0; r < 4; r++) {
    for (let c = 0; c < 3; c++) {
      const x = 34 + c * 96;
      const y = 60 + r * 74;
      const i = r * 3 + c;
      grade += `<rect x="${x}" y="${y}" width="84" height="60" class="vidro"/><rect x="${x}" y="${y}" width="84" height="60" fill="url(#ms-reflexo)"/>`;
      if (acesas.has(i)) luzes.push(`<rect x="${x}" y="${y}" width="84" height="60" fill="#FFE6A8"/><rect x="${x + 14}" y="${y + 34}" width="30" height="18" rx="2" fill="#6E95D6"/><rect x="${x + 10}" y="${y + 52}" width="64" height="4" fill="#8B5E3C"/>`);
      if (i === 4) grade += `<rect x="${x + 50}" y="${y + 10}" width="14" height="14" fill="#FFD95A" transform="rotate(-6 ${x + 57} ${y + 17})"/><rect x="${x + 66}" y="${y + 14}" width="12" height="12" fill="#FF9EC4"/>`;
      if (i === 7) grade += `<rect x="${x + 8}" y="${y + 8}" width="14" height="14" fill="#8FD3C1" transform="rotate(5 ${x + 15} ${y + 15})"/>`;
    }
  }
  const base = `
    <rect x="18" y="36" width="304" height="524" fill="#34496E"/><rect x="10" y="28" width="320" height="14" rx="3" fill="#24344F"/>
    <rect x="250" y="8" width="44" height="20" fill="#24344F"/><path d="M272 8V-14" stroke="#24344F" stroke-width="4"/><circle cx="272" cy="-16" r="4" fill="#E5534B"/>
    ${grade}
    <path d="M18 352h304" stroke="#24344F" stroke-width="10"/>
    <rect x="96" y="364" width="148" height="40" rx="6" fill="#F2B33D"/>
    <text x="170" y="392" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" letter-spacing="3" fill="#24344F">STUDIO 5</text>
    <rect x="34" y="418" width="110" height="128" class="vidro"/><rect x="34" y="418" width="110" height="128" fill="url(#ms-reflexo)"/><rect x="34" y="418" width="110" height="128" fill="none" stroke="#24344F" stroke-width="5"/>
    <g opacity=".9"><rect x="48" y="500" width="80" height="6" fill="#8B5E3C"/><rect x="66" y="474" width="40" height="26" rx="3" fill="#2A3B57"/><rect x="70" y="478" width="32" height="18" fill="#9FC2F0"/><circle cx="124" cy="494" r="7" fill="#5E8C4A"/></g>
    <rect x="186" y="414" width="122" height="146" fill="#24344F"/>
    <rect class="vao" x="194" y="422" width="106" height="138"/>
    <rect class="claridade" x="194" y="422" width="106" height="138" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="194" y="422" width="53" height="138" class="vidro" stroke="#1A2740" stroke-width="3"/><path d="M240 480v24" stroke="#1A2740" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="247" y="422" width="53" height="138" class="vidro" stroke="#1A2740" stroke-width="3"/><path d="M254 480v24" stroke="#1A2740" stroke-width="4" stroke-linecap="round"/></g>`;
  luzes.push('<rect x="96" y="364" width="148" height="40" rx="6" fill="#FFD66B" opacity=".4"/>');
  return { w: 340, topo: -16, base, luz: luzes.join('') };
}

/** Um caixote de feira com frutas empilhadas (maçãs, laranjas, peras...), visto de frente; `x` é a ponta esquerda. */
function caixote(x: number, y: number, frutas: string[]): string {
  const pilha = [[10, 0], [26, 0], [42, 0], [18, -12], [34, -12]]
    .map(([dx, dy], i) => `<circle cx="${x + dx + 4}" cy="${y + dy - 2}" r="9" fill="${frutas[i % frutas.length]}"/><circle cx="${x + dx + 1}" cy="${y + dy - 5}" r="2.5" fill="#fff" opacity=".45"/>`).join('');
  return `<g class="caixote">${pilha}
      <rect x="${x}" y="${y}" width="60" height="40" rx="2" fill="#C58A4E"/>
      <path d="M${x} ${y + 13}h60M${x} ${y + 26}h60" stroke="#8B5A2B" stroke-width="3"/>
      <path d="M${x + 4} ${y}v40M${x + 56} ${y}v40" stroke="#9C6A38" stroke-width="5"/></g>`;
}

export function predioMercado(): DesenhoDePredio {
  const luzes: string[] = [];
  const base = `
    <path d="M150 106q30-26 60 0z" fill="#4F6A19"/><circle cx="180" cy="96" r="6" fill="#E2B64C"/>
    <rect x="24" y="104" width="312" height="24" rx="3" fill="#5C7F1E"/>
    <rect x="16" y="126" width="328" height="434" fill="#E3C79A"/><rect x="16" y="126" width="328" height="434" fill="url(#ms-tijolos)"/>
    <rect x="8" y="122" width="344" height="16" rx="3" fill="#4F6A19"/>
    ${[40, 146, 252].map((x, i) => janelaReta(x, 158, 68, 76, i !== 1, luzes, '#FFF7E6', i === 2 ? '#E8A42A' : null)).join('')}
    ${floreira(36, 250, 76, ['#E5534B', '#F2B33D'])}${floreira(248, 250, 76, ['#FF8FA8', '#F2B33D'])}
    <rect x="28" y="266" width="304" height="58" rx="10" fill="#F7F1DC" stroke="#4F6A19" stroke-width="5"/>
    <circle cx="52" cy="297" r="13" fill="#D2504A"/><path d="M52 284q4-8 10-8" stroke="#4F6A19" stroke-width="3" fill="none"/><path d="M54 282q8-6 14 0q-8 4-14 0z" fill="#6B8E23"/>
    <text x="198" y="306" text-anchor="middle" font-family="Shrikhand, cursive" font-size="31" fill="#4F6A19">Fresh Market</text>
    <g class="toldo"><path d="M22 336h316l12 28H10z" fill="url(#ms-toldo-mercado)"/>${vieira(10, 364, 340, 12, 'ms-toldo-mercado')}</g>
    <rect x="28" y="384" width="186" height="162" fill="#4F6A19"/><rect x="36" y="392" width="170" height="146" class="vidro"/>
    <g opacity=".9"><path d="M36 438h170M36 482h170" stroke="#4F6A19" stroke-width="4"/>
      ${[48, 72, 96, 120, 144, 168, 188].map((x, i) => `<rect x="${x}" y="${416 - (i % 3) * 4}" width="16" height="${22 + (i % 3) * 4}" rx="3" fill="${['#E5534B', '#F2B33D', '#5B8FD9', '#F7F1DC', '#6B8E23', '#E8A42A', '#B79BDB'][i]}"/>`).join('')}
      ${[52, 84, 116, 148, 180].map((x, i) => `<rect x="${x}" y="456" width="24" height="26" rx="4" fill="${['#C8432E', '#F7F1DC', '#E8A42A', '#5C7F1E', '#F2B8C6'][i]}"/>`).join('')}</g>
    <rect x="36" y="392" width="170" height="146" fill="url(#ms-reflexo)"/>
    <rect x="228" y="380" width="100" height="180" fill="#4F6A19"/>
    <rect class="vao" x="236" y="388" width="84" height="172"/>
    <rect class="claridade" x="236" y="388" width="84" height="172" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="236" y="388" width="84" height="172" fill="#7A5230"/><rect x="246" y="400" width="64" height="76" rx="3" class="vidro"/><rect x="246" y="400" width="64" height="76" fill="url(#ms-reflexo)"/>
      <rect x="252" y="486" width="52" height="16" rx="3" fill="#F7F1DC"/><path d="M260 494h36" stroke="#5C7F1E" stroke-width="4" stroke-linecap="round"/>
      <rect x="246" y="510" width="64" height="42" rx="3" fill="none" stroke="#4E3220" stroke-width="3"/><circle cx="310" cy="492" r="4" fill="#F2B33D"/></g>
    <rect x="222" y="552" width="112" height="8" fill="#9C8A78"/>
    ${caixote(20, 506, ['#D2504A', '#E5534B', '#C8432E'])}${caixote(86, 506, ['#F29B3B', '#F2B33D', '#E8A42A'])}${caixote(152, 506, ['#9BC24A', '#B5CF5A', '#7FAE3A'])}
    <rect x="56" y="490" width="44" height="22" rx="3" fill="#2A1F17"/><path d="M64 501h28" stroke="#F4EBD6" stroke-width="3" stroke-linecap="round"/>`;
  luzes.push('<rect x="36" y="392" width="170" height="146" fill="url(#ms-luz-quente)" opacity=".5"/><rect x="246" y="400" width="64" height="76" fill="url(#ms-luz-quente)"/><rect x="28" y="266" width="304" height="58" rx="10" fill="none" stroke="#FFE7A6" stroke-width="4"/>');
  return { w: 360, topo: 90, base, luz: luzes.join('') };
}

export function predioEstacao(): DesenhoDePredio {
  const luzes: string[] = [];
  const marcas = Array.from({ length: 12 }, (_, i) => {
    const a = (i / 12) * Math.PI * 2;
    const [r1, r2] = i % 3 === 0 ? [24, 31] : [27, 31];
    return `<path d="M${(200 + Math.sin(a) * r1).toFixed(1)} ${(96 - Math.cos(a) * r1).toFixed(1)}L${(200 + Math.sin(a) * r2).toFixed(1)} ${(96 - Math.cos(a) * r2).toFixed(1)}" stroke="#3E2A5A" stroke-width="${i % 3 === 0 ? 4 : 2.5}" stroke-linecap="round"/>`;
  }).join('');
  const arco = (x: number) => {
    const d = `M${x} 470V300a45 45 0 0 1 90 0v170z`;
    luzes.push(`<path d="${d}" fill="url(#ms-luz-quente)"/><path d="M${x + 45} 256v214M${x} 340h90M${x} 400h90" stroke="#B5762A" stroke-opacity=".5" stroke-width="4"/>`);
    return `<path d="M${x - 8} 478V300a53 53 0 0 1 106 0v178z" fill="#8C7B63"/><path d="${d}" class="vidro"/><path d="${d}" fill="url(#ms-reflexo)"/>
      <path d="M${x + 45} 256v214M${x} 340h90M${x} 400h90" stroke="#3E2A5A" stroke-width="4"/>
      <rect x="${x - 12}" y="470" width="114" height="10" rx="2" fill="#B8A98F"/>`;
  };
  const base = `
    <path d="M150 40L200 -12L250 40z" fill="#5A3F7E"/><path d="M200 -12v-14" stroke="#3E2A5A" stroke-width="4"/><circle cx="200" cy="-28" r="5" fill="#E2B64C"/>
    <rect x="156" y="38" width="88" height="124" fill="#D8CDB8"/><rect x="156" y="38" width="88" height="124" fill="url(#ms-pedra)"/>
    <rect x="150" y="36" width="100" height="10" rx="2" fill="#8C7B63"/>
    <g class="relogio"><circle cx="200" cy="96" r="38" fill="#3E2A5A"/><circle cx="200" cy="96" r="33" fill="#FFF8E7"/>${marcas}
      <path d="M200 96L188 80" stroke="#2A1F17" stroke-width="5" stroke-linecap="round"/><path d="M200 96L218 74" stroke="#2A1F17" stroke-width="3.5" stroke-linecap="round"/>
      <circle cx="200" cy="96" r="4" fill="#C8432E"/></g>
    <rect x="14" y="150" width="372" height="410" fill="#D8CDB8"/><rect x="14" y="150" width="372" height="410" fill="url(#ms-pedra)"/>
    <rect x="6" y="140" width="388" height="18" rx="3" fill="#6E5F4C"/>
    ${Array.from({ length: 19 }, (_, i) => `<rect x="${14 + i * 20}" y="158" width="10" height="8" fill="#6E5F4C"/>`).join('')}
    <rect x="70" y="180" width="260" height="44" rx="6" fill="#3E2A5A"/><rect x="76" y="186" width="248" height="32" rx="4" fill="none" stroke="#E2B64C" stroke-width="2"/>
    <text x="200" y="211" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="24" letter-spacing="7" fill="#F4EBD6">STATION</text>
    ${arco(32)}${arco(278)}
    <path d="M128 560V364a72 72 0 0 1 144 0v196z" fill="#5A3F7E"/>
    <path class="vao" d="M140 560V366a60 60 0 0 1 120 0v194z"/>
    <path class="claridade" d="M140 560V366a60 60 0 0 1 120 0v194z" fill="url(#ms-luz-quente)"/>
    <path d="M140 366a60 60 0 0 1 120 0z" class="vidro"/><path d="M200 306v60M158 324l42 42M242 324l-42 42" stroke="#5A3F7E" stroke-width="4"/>
    <g class="porta-desliza e"><rect x="140" y="370" width="60" height="190" class="vidro" stroke="#3E2A5A" stroke-width="3"/><rect x="140" y="370" width="60" height="190" fill="url(#ms-reflexo)"/><path d="M192 450v34" stroke="#3E2A5A" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="200" y="370" width="60" height="190" class="vidro" stroke="#3E2A5A" stroke-width="3"/><rect x="200" y="370" width="60" height="190" fill="url(#ms-reflexo)"/><path d="M208 450v34" stroke="#3E2A5A" stroke-width="4" stroke-linecap="round"/></g>
    <rect x="14" y="528" width="114" height="32" fill="#B8A98F"/><rect x="272" y="528" width="114" height="32" fill="#B8A98F"/>
    <rect x="118" y="548" width="164" height="12" fill="#9C8A78"/>
    <g class="gancho"><g class="placa-trem"><path d="M346 166v12M376 166v12" stroke="#2A1F17" stroke-width="2.5"/>
      <rect x="338" y="176" width="46" height="40" rx="7" fill="#2F5DA8" stroke="#F4EBD6" stroke-width="3"/>
      <rect x="345" y="183" width="32" height="21" rx="5" fill="#F4EBD6"/><rect x="349" y="187" width="10" height="7" rx="2" fill="#2F5DA8"/><rect x="363" y="187" width="10" height="7" rx="2" fill="#2F5DA8"/>
      <circle cx="353" cy="208" r="3.5" fill="#F4EBD6"/><circle cx="369" cy="208" r="3.5" fill="#F4EBD6"/></g></g>`;
  luzes.push('<circle cx="200" cy="96" r="35" fill="none" stroke="#FFE7A6" stroke-width="5"/><rect x="76" y="186" width="248" height="32" rx="4" fill="none" stroke="#FFD66B" stroke-width="3"/><path d="M140 366a60 60 0 0 1 120 0z" fill="url(#ms-luz-quente)"/>');
  return { w: 400, topo: -34, base, luz: luzes.join('') };
}

/** Loja genérica, para um tema que ainda não tem fachada própria: placa sem texto, toldo mostarda, vitrine e porta. */
export function predioGenerico(): DesenhoDePredio {
  const luzes: string[] = [];
  const base = `
    <rect x="20" y="150" width="300" height="410" fill="#D9C3A6"/><rect x="20" y="150" width="300" height="410" fill="url(#ms-ripas)"/>
    <rect x="10" y="132" width="320" height="22" rx="3" fill="#6B5747"/>
    ${janelaReta(46, 182, 100, 84, true, luzes, '#FFF4DD', '#E8A42A')}${janelaReta(194, 182, 100, 84, false, luzes, '#FFF4DD')}
    <rect x="70" y="290" width="200" height="44" rx="8" fill="#2A1F17"/><path d="M104 312h132" stroke="#F8E7C9" stroke-width="5" stroke-linecap="round" stroke-dasharray="2 14"/>
    <g class="toldo"><path d="M24 346h292l10 24H14z" fill="url(#ms-toldo-generico)"/>${vieira(14, 370, 312, 12, 'ms-toldo-generico')}</g>
    <rect x="30" y="392" width="166" height="154" fill="#6B5747"/><rect x="38" y="400" width="150" height="138" class="vidro"/>
    <g opacity=".9"><path d="M38 470h150" stroke="#6B5747" stroke-width="4"/><rect x="52" y="444" width="18" height="26" rx="3" fill="#C8553D"/><rect x="80" y="450" width="26" height="20" rx="3" fill="#3E5578"/><rect x="116" y="440" width="18" height="30" rx="3" fill="#1E7767"/><rect x="146" y="448" width="28" height="22" rx="3" fill="#F2B33D"/></g>
    <rect x="38" y="400" width="150" height="138" fill="url(#ms-reflexo)"/>
    <rect x="216" y="388" width="96" height="172" fill="#6B5747"/>
    <rect class="vao" x="224" y="396" width="80" height="164"/>
    <rect class="claridade" x="224" y="396" width="80" height="164" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="224" y="396" width="80" height="164" fill="#8C6A4F"/><rect x="234" y="408" width="60" height="62" rx="3" class="vidro"/><circle cx="292" cy="490" r="4" fill="#F2B33D"/></g>`;
  luzes.push('<rect x="38" y="400" width="150" height="138" fill="url(#ms-luz-quente)" opacity=".5"/>');
  return { w: 340, topo: 132, base, luz: luzes.join('') };
}

/** O lote do próximo nível em obra: guindaste, andaimes e a lona EM BREVE com o código do nível. */
export function predioObra(codigoDoNivel = 'B1'): DesenhoDePredio {
  const nivel = codigoDoNivel.replace(/[^A-Za-z0-9]/g, '').slice(0, 3);
  const base = `
    <path d="M60 -40h236" stroke="#E8A42A" stroke-width="10"/><path d="M90 -40v240" stroke="#E8A42A" stroke-width="10"/>
    ${Array.from({ length: 8 }, (_, i) => `<path d="M85 ${-30 + i * 28}l10 14M95 ${-30 + i * 28}l-10 14" stroke="#C98A1E" stroke-width="2"/>`).join('')}
    <path d="M60 -40l30-30 30 30" fill="none" stroke="#E8A42A" stroke-width="6"/>
    <g class="gancho"><path d="M260 -36v70" stroke="#2A1F17" stroke-width="2"/><path d="M252 36q8 12 16 0" fill="none" stroke="#2A1F17" stroke-width="4"/><rect x="236" y="40" width="48" height="16" fill="#C65A3E"/></g>
    <rect x="30" y="200" width="290" height="360" fill="#C9B7A1"/><rect x="30" y="300" width="290" height="260" fill="#C65A3E"/><rect x="30" y="300" width="290" height="260" fill="url(#ms-tijolos)"/>
    <rect x="30" y="200" width="290" height="100" fill="url(#ms-tijolos)" opacity=".5"/>
    ${[0, 1, 2, 3].map(i => `<path d="M${30 + i * 96} 160v400" stroke="#6B6F7A" stroke-width="6"/>`).join('')}
    ${[200, 300, 400, 500].map(y => `<path d="M24 ${y}h302" stroke="#6B6F7A" stroke-width="6"/><rect x="24" y="${y - 8}" width="302" height="6" fill="#B98B4E"/>`).join('')}
    <path d="M30 200l96 100M126 200l96 100M222 200l96 100" stroke="#6B6F7A" stroke-width="3"/>
    <rect x="50" y="318" width="250" height="112" rx="4" fill="url(#ms-lona)"/><rect x="50" y="318" width="250" height="112" rx="4" fill="none" stroke="#2A1F17" stroke-width="3"/>
    <text x="175" y="362" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" letter-spacing="3" fill="#2A1F17">EM BREVE</text>
    <text x="175" y="410" text-anchor="middle" font-family="Shrikhand, cursive" font-size="38" fill="#2A1F17">${nivel}</text>
    <rect x="20" y="500" width="320" height="26" fill="url(#ms-zebra)" stroke="#2A1F17" stroke-width="2"/><path d="M40 526v34M320 526v34" stroke="#2A1F17" stroke-width="5"/>
    <path d="M150 560l10-34h8l10 34z" fill="#F07A2C"/><path d="M154 546h20" stroke="#fff" stroke-width="4"/>
    <circle cx="300" cy="190" r="6" fill="#FF6B3D"/>`;
  return { w: 340, topo: -70, base, luz: '<circle cx="300" cy="190" r="9" fill="#FF6B3D"/>' };
}

export interface EstiloDeCasa {
  w: number;
  cor: string;
  telhado: string;
  moldura: string;
  porta: string;
  alturaDoTopo: number;
  alta: boolean;
}

/** Casa de morador entre as lojas (sem interação). */
export function casa({ w, cor, telhado, moldura, porta, alturaDoTopo, alta }: EstiloDeCasa): DesenhoDePredio {
  const luzes: string[] = [];
  const andares = alta ? [170, 290] : [230];
  const larguraDaJanela = (w - 80) / 2;
  const base = `
    <rect x="10" y="${alturaDoTopo}" width="${w - 20}" height="${560 - alturaDoTopo}" fill="${cor}"/><rect x="10" y="${alturaDoTopo}" width="${w - 20}" height="${560 - alturaDoTopo}" fill="url(#ms-ripas)"/>
    <path d="M0 ${alturaDoTopo + 4}L${w / 2} ${alturaDoTopo - 50}L${w} ${alturaDoTopo + 4}z" fill="${telhado}"/>
    <circle cx="${w / 2}" cy="${alturaDoTopo - 12}" r="12" class="vidro" stroke="${moldura}" stroke-width="4"/>
    ${andares.map((y, i) => janelaReta(30, y, larguraDaJanela, 80, i === 0, luzes, moldura, '#FBE7C4') + janelaReta(50 + larguraDaJanela, y, larguraDaJanela, 80, i === andares.length - 1, luzes, moldura)).join('')}
    ${floreira(26, andares[andares.length - 1] + 92, w - 52)}
    <rect x="${w / 2 - 34}" y="420" width="68" height="132" rx="4" fill="${moldura}"/><rect x="${w / 2 - 26}" y="428" width="52" height="124" fill="${porta}"/>
    <path d="M${w / 2 - 26} 428a26 20 0 0 1 52 0" class="vidro"/><circle cx="${w / 2 + 16}" cy="492" r="3.5" fill="#F2B33D"/>
    <rect x="${w / 2 - 46}" y="548" width="92" height="12" fill="#B8A790"/><rect x="${w / 2 - 54}" y="540" width="108" height="8" fill="#CDBCA4" opacity=".9"/>
    <rect x="${w - 46}" y="470" width="22" height="30" rx="3" fill="#2A1F17"/>`;
  return { w, topo: alturaDoTopo - 50, base, luz: luzes.join('') };
}

/** As fachadas dos temas conhecidos, pelo código do tema no banco. */
const PREDIOS_DOS_TEMAS: Readonly<Record<string, () => DesenhoDePredio>> = {
  cafe: predioCafe,
  restaurante: predioBistro,
  saude: predioFarmacia,
  trabalho: predioEstudio,
  mercado: predioMercado,
  estacao: predioEstacao,
};

/** A fachada do tema, ou a loja genérica quando o tema não tem fachada própria (ex.: um tema futuro do B1). */
export function predioDoTema(codigo: string): DesenhoDePredio {
  return (Object.hasOwn(PREDIOS_DOS_TEMAS, codigo) ? PREDIOS_DOS_TEMAS[codigo] : predioGenerico)();
}

export function temPredioProprio(codigo: string): boolean {
  return Object.hasOwn(PREDIOS_DOS_TEMAS, codigo);
}

/** Recorte da fachada (parte de baixo, com a porta e a vitrine) para as miniaturas do histórico. */
export function miniaturaDoTema(codigo: string): string {
  const { w, base } = predioDoTema(codigo);
  return `<svg viewBox="0 290 ${w} 270" preserveAspectRatio="xMidYMax slice" aria-hidden="true" focusable="false">${base}</svg>`;
}

/** A fachada inteira do tema (do topo ao chão), como imagem decorativa — o aviso de rejogar da história usa. */
export function fachadaDoTema(codigo: string): string {
  const { w, topo, base } = predioDoTema(codigo);
  return `<svg class="fachada" viewBox="0 ${topo - 10} ${w} ${570 - topo}" preserveAspectRatio="xMidYMax meet" aria-hidden="true" focusable="false">${base}</svg>`;
}

/** O lote em obra (página de erro da história: "Esta loja não abriu"). */
export function fachadaDaObra(): string {
  const { w, topo, base } = predioObra('');
  return `<svg class="fachada" viewBox="-10 ${topo - 10} ${w + 20} ${570 - topo}" preserveAspectRatio="xMidYMax meet" aria-hidden="true" focusable="false">${base}</svg>`;
}
