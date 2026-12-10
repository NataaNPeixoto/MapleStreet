import { floreira, janelaReta } from './pecas';
import type { DesenhoDePredio } from './predios';

/**
 * Fachadas da Maple Avenue (B1, ADR 018), no mesmo sistema das da Maple Street (`predios.ts`): viewBox `w × 560`,
 * chão em y = 560, `luz` acende no fim de tarde e à noite, `topo` é o ponto mais alto. A avenida é mais alta e mais
 * "cidade": hotel de cantaria com marquise, agência de vidro, clínica clara de vidro fosco e um prédio de tijolos
 * com escada de incêndio — e, entre eles, sobrados de tijolo em vez das casinhas de madeira.
 *
 * Mesma regra das letras: nada menor que 20 unidades do desenho.
 */

/** Uma bandeira presa no mastro, que balança (`.bandeira`, animada em `rua.css`). */
function bandeira(x: number, topo: number, cor: string, faixa: string): string {
  return `<path d="M${x} ${topo + 66}V${topo}" stroke="#C9A043" stroke-width="4" stroke-linecap="round"/><circle cx="${x}" cy="${topo - 3}" r="4" fill="#E2B64C"/>
    <g class="bandeira"><path d="M${x + 2} ${topo + 2}h34q-6 12 0 24h-34z" fill="${cor}"/><path d="M${x + 2} ${topo + 10}h30" stroke="${faixa}" stroke-width="4"/></g>`;
}

/** O porteiro do hotel: casaco bordô até o joelho, quepe com faixa dourada e luvas brancas (decorativo). */
function porteiro(x: number): string {
  return `<g class="porteiro">
    <rect x="${x + 8}" y="504" width="11" height="50" rx="3" fill="#1E1A22"/><rect x="${x + 23}" y="504" width="11" height="50" rx="3" fill="#1E1A22"/>
    <path d="M${x + 2} 552h19v6h-21zM${x + 22} 552h20v6h-20z" fill="#0F0B10"/>
    <path d="M${x + 2} 450q19-8 38 0l4 62h-46z" fill="#7A2333"/>
    <path d="M${x + 21} 448v62" stroke="#5E1A27" stroke-width="2"/>
    ${[462, 476, 490].map(y => `<circle cx="${x + 16}" cy="${y}" r="2.4" fill="#E2B64C"/><circle cx="${x + 26}" cy="${y}" r="2.4" fill="#E2B64C"/>`).join('')}
    <path d="M${x} 454q-6 26-2 48M${x + 42} 454q6 26 2 48" stroke="#7A2333" stroke-width="9" stroke-linecap="round" fill="none"/>
    <circle cx="${x - 2}" cy="504" r="5" fill="#FFFFFF"/><circle cx="${x + 44}" cy="504" r="5" fill="#FFFFFF"/>
    <rect x="${x + 16}" y="440" width="10" height="10" fill="#B07A52"/>
    <circle cx="${x + 21}" cy="430" r="13" fill="#C68A5E"/>
    <path d="M${x + 7} 422q14-14 28 0v-6h-28z" fill="#3A1A22"/><rect x="${x + 6}" y="414" width="30" height="9" rx="2" fill="#3A1A22"/>
    <path d="M${x + 7} 421h28" stroke="#E2B64C" stroke-width="2.5"/><path d="M${x + 4} 423h18" stroke="#1E0E12" stroke-width="3" stroke-linecap="round"/>
  </g>`;
}

export function predioHotel(): DesenhoDePredio {
  const luzes: string[] = [];
  const acesas = new Set([1, 2, 5, 7, 8, 11]);
  let janelas = '';
  [18, 98, 178].forEach((y, linha) => {
    [44, 136, 228, 320].forEach((x, coluna) => {
      const i = linha * 4 + coluna;
      janelas += janelaReta(x, y, 56, 62, acesas.has(i), luzes, '#FFF6E4', i % 3 === 0 ? '#B23A48' : null);
      if (linha > 0 && (coluna === 1 || coluna === 2)) {
        janelas += `<rect x="${x - 6}" y="${y + 70}" width="68" height="5" fill="#2B1A20"/>${Array.from({ length: 7 }, (_, k) => `<path d="M${x - 2 + k * 10} ${y + 52}v18" stroke="#2B1A20" stroke-width="2.5"/>`).join('')}<path d="M${x - 6} ${y + 52}h68" stroke="#2B1A20" stroke-width="3"/>`;
      }
    });
  });
  const lampadas = Array.from({ length: 15 }, (_, i) => 62 + i * 21);
  luzes.push(...lampadas.map(x => `<circle cx="${x}" cy="416" r="5" fill="#FFF1B8"/>`));
  const base = `
    <path d="M128 -20V-58M292 -20V-58" stroke="#3A1A22" stroke-width="5"/>
    <rect x="112" y="-74" width="196" height="46" rx="6" fill="#3A1A22"/><rect x="118" y="-68" width="184" height="34" rx="4" fill="none" stroke="#C9A043" stroke-width="2"/>
    <text x="210" y="-40" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="28" letter-spacing="12" fill="#E8C677">HOTEL</text>
    <rect x="20" y="-14" width="380" height="574" fill="#E6D6BC"/><rect x="20" y="-14" width="380" height="574" fill="url(#ms-cantaria)"/>
    <rect x="10" y="-24" width="400" height="16" rx="3" fill="#6E2232"/>
    ${Array.from({ length: 20 }, (_, i) => `<rect x="${16 + i * 20}" y="-8" width="10" height="8" fill="#6E2232"/>`).join('')}
    ${janelas}
    <rect x="14" y="262" width="392" height="16" fill="#6E2232"/>
    <rect x="20" y="278" width="380" height="282" fill="#D9C6A6"/><rect x="20" y="278" width="380" height="282" fill="url(#ms-cantaria)"/>
    ${bandeira(118, 286, '#7A2333', '#E2B64C')}${bandeira(198, 280, '#2B4A7A', '#F4EFE4')}${bandeira(278, 286, '#E2B64C', '#7A2333')}
    <rect x="28" y="426" width="100" height="112" rx="3" fill="#6E2232"/><rect x="34" y="432" width="88" height="100" class="vidro"/>
    <g opacity=".85"><path d="M78 432v14" stroke="#C9A043" stroke-width="2"/><path d="M62 452h32l-6 10H68z" fill="#E2B64C"/><circle cx="66" cy="466" r="3" fill="#FFF1B8"/><circle cx="78" cy="468" r="3" fill="#FFF1B8"/><circle cx="90" cy="466" r="3" fill="#FFF1B8"/><rect x="44" y="504" width="68" height="28" rx="4" fill="#7A2333"/></g>
    <rect x="34" y="432" width="88" height="100" fill="url(#ms-reflexo)"/>
    <rect x="322" y="426" width="76" height="112" rx="3" fill="#6E2232"/><rect x="328" y="432" width="64" height="100" class="vidro"/>
    <g opacity=".85"><rect x="336" y="494" width="48" height="38" rx="3" fill="#C9A043"/><path d="M342 494v-22h36v22" fill="none" stroke="#7A5A2A" stroke-width="3"/></g>
    <rect x="328" y="432" width="64" height="100" fill="url(#ms-reflexo)"/>
    <rect x="162" y="414" width="96" height="146" fill="#3A1A22"/>
    <rect class="vao" x="170" y="422" width="80" height="138"/>
    <rect class="claridade" x="170" y="422" width="80" height="138" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="170" y="422" width="40" height="138" class="vidro" stroke="#C9A043" stroke-width="3"/><rect x="170" y="422" width="40" height="138" fill="url(#ms-reflexo)"/><path d="M204 470v40" stroke="#C9A043" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="210" y="422" width="40" height="138" class="vidro" stroke="#C9A043" stroke-width="3"/><rect x="210" y="422" width="40" height="138" fill="url(#ms-reflexo)"/><path d="M216 470v40" stroke="#C9A043" stroke-width="4" stroke-linecap="round"/></g>
    <path d="M150 560l8-10h104l8 10z" fill="#A3252F"/>
    <path d="M66 412V560M354 412V560" stroke="#C9A043" stroke-width="6"/>
    <g class="toldo"><path d="M64 352h292l20 26H44z" fill="#5E1A27"/>
      <rect x="44" y="378" width="332" height="34" fill="#7A2333"/><rect x="48" y="382" width="324" height="26" fill="none" stroke="#E2B64C" stroke-width="2"/>
      <text x="210" y="403" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="21" letter-spacing="5" fill="#F2D78C">AVENUE HOTEL</text>
      ${lampadas.map(x => `<circle cx="${x}" cy="416" r="3.5" fill="#F3E2B4"/>`).join('')}</g>
    <g><rect x="134" y="532" width="22" height="28" rx="3" fill="#6E2232"/><circle cx="145" cy="510" r="18" fill="#4C7A3C"/><circle cx="145" cy="482" r="12" fill="#5E8C4A"/><path d="M145 528v-10" stroke="#6B4126" stroke-width="4"/></g>
    ${porteiro(270)}`;
  luzes.push(
    '<text x="210" y="-40" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="28" letter-spacing="12" fill="#FFE7A0">HOTEL</text>',
    '<rect x="34" y="432" width="88" height="100" fill="url(#ms-luz-quente)" opacity=".6"/><rect x="328" y="432" width="64" height="100" fill="url(#ms-luz-quente)" opacity=".55"/>',
  );
  return { w: 420, topo: -74, base, luz: luzes.join('') };
}

export function predioAgencia(): DesenhoDePredio {
  const luzes: string[] = [];
  const acesas = new Set([0, 4, 5, 7, 9]);
  const decoracoes = ['#E8504A', '#F2B33D', '#2FA39A', '#3B5BA9'];
  let vidros = '';
  for (let linha = 0; linha < 4; linha++) {
    for (let coluna = 0; coluna < 3; coluna++) {
      const x = 30 + coluna * 92;
      const y = 6 + linha * 78;
      const i = linha * 3 + coluna;
      vidros += `<rect x="${x}" y="${y}" width="84" height="64" class="vidro"/><rect x="${x}" y="${y}" width="84" height="64" fill="url(#ms-reflexo)"/>`;
      if (i % 4 === 1) vidros += `<g opacity=".5">${Array.from({ length: 6 }, (_, k) => `<path d="M${x} ${y + 6 + k * 9}h84" stroke="#F4F1EA" stroke-width="3"/>`).join('')}</g>`;
      if (acesas.has(i)) {
        luzes.push(`<rect x="${x}" y="${y}" width="84" height="64" fill="#FFF3D6"/><rect x="${x + 10}" y="${y + 38}" width="26" height="16" rx="2" fill="#3A3C44"/><rect x="${x + 6}" y="${y + 54}" width="72" height="4" fill="#8B5E3C"/><circle cx="${x + 64}" cy="${y + 44}" r="8" fill="${decoracoes[i % 4]}"/>`);
      }
    }
  }
  const base = `
    <rect x="16" y="-14" width="328" height="574" fill="#2B2D33"/>
    <rect x="8" y="-26" width="344" height="14" rx="3" fill="#1E2026"/>
    <circle cx="44" cy="-34" r="12" fill="#4C7A3C"/><circle cx="62" cy="-38" r="14" fill="#5E8C4A"/><circle cx="284" cy="-34" r="12" fill="#5E8C4A"/><rect x="36" y="-30" width="36" height="6" fill="#1E2026"/>
    <path d="M140 -26V-44H226V-26" fill="none" stroke="#1E2026" stroke-width="4"/>
    ${vidros}
    ${[118, 210].map(x => `<path d="M${x} -6v320" stroke="#1E2026" stroke-width="6"/>`).join('')}
    ${decoracoes.map((cor, i) => `<rect x="310" y="${4 + i * 76}" width="24" height="76" fill="${cor}"/>`).join('')}
    <rect x="16" y="322" width="328" height="10" fill="#1E2026"/>
    <rect x="28" y="340" width="304" height="46" rx="4" fill="#F4F1EA"/>
    <circle cx="52" cy="363" r="9" fill="#E8504A"/><circle cx="70" cy="363" r="9" fill="#F2B33D"/>
    <text x="196" y="373" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="800" font-size="26" letter-spacing="1" fill="#2B2D33">avenue creative</text>
    <rect x="22" y="398" width="200" height="150" fill="#1E2026"/><rect x="28" y="404" width="188" height="138" class="vidro"/>
    <g class="instalacao">
      <circle cx="80" cy="486" r="38" fill="#F2B33D"/><path d="M118 532l38-80 38 80z" fill="#E8504A"/><rect x="150" y="414" width="44" height="44" rx="4" fill="#2FA39A" transform="rotate(12 172 436)"/>
      <path d="M58 430q8-12 20-6t14 18" fill="none" stroke="#3B5BA9" stroke-width="5" stroke-linecap="round"/>
    </g>
    <rect x="28" y="404" width="188" height="138" fill="url(#ms-reflexo)"/>
    <rect x="234" y="394" width="102" height="166" fill="#1E2026"/>
    <rect class="vao" x="240" y="400" width="90" height="160"/>
    <rect class="claridade" x="240" y="400" width="90" height="160" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="240" y="400" width="45" height="160" class="vidro" stroke="#0F1014" stroke-width="3"/><rect x="240" y="400" width="45" height="160" fill="url(#ms-reflexo)"/><path d="M280 452v50" stroke="#F2B33D" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="285" y="400" width="45" height="160" class="vidro" stroke="#0F1014" stroke-width="3"/><rect x="285" y="400" width="45" height="160" fill="url(#ms-reflexo)"/><path d="M290 452v50" stroke="#F2B33D" stroke-width="4" stroke-linecap="round"/></g>`;
  luzes.push('<rect x="28" y="404" width="188" height="138" fill="#FFF3D6" opacity=".45"/><rect x="28" y="340" width="304" height="46" rx="4" fill="none" stroke="#FFE7A6" stroke-width="4"/>');
  return { w: 360, topo: -52, base, luz: luzes.join('') };
}

export function predioClinica(): DesenhoDePredio {
  const luzes: string[] = [];
  let janelas = '';
  [96, 186].forEach((y, linha) => {
    [40, 140, 240].forEach((x, coluna) => {
      janelas += `<rect x="${x}" y="${y}" width="80" height="66" class="vidro"/><rect x="${x}" y="${y}" width="80" height="66" fill="url(#ms-fosco)"/>
        <rect x="${x}" y="${y}" width="80" height="66" fill="none" stroke="#C9D6DC" stroke-width="5"/><path d="M${x + 40} ${y}v66" stroke="#C9D6DC" stroke-width="3"/>`;
      if ((linha + coluna) % 2 === 0) luzes.push(`<rect x="${x}" y="${y}" width="80" height="66" fill="#FFF6DC" opacity=".9"/>`);
    });
  });
  const cruz = (cx: number, cy: number, t: number, cor: string) =>
    `<path d="M${cx - t / 2} ${cy - t * 1.5}h${t}v${t}h${t}v${t}h-${t}v${t}h-${t}v-${t}h-${t}v-${t}h${t}z" fill="${cor}"/>`;
  const base = `
    <rect x="18" y="62" width="324" height="498" fill="#F3F6F7"/>
    <rect x="10" y="50" width="340" height="16" rx="3" fill="#2F7FB5"/><rect x="26" y="40" width="308" height="12" fill="#5B9ACB"/>
    <rect x="252" y="22" width="56" height="20" fill="#C9D6DC"/><path d="M262 22v-10M298 22v-10" stroke="#9FB2BC" stroke-width="4"/>
    ${janelas}
    <rect x="18" y="272" width="324" height="12" fill="#2F7FB5"/>
    <g class="letreiro-azul"><rect x="28" y="294" width="64" height="64" rx="12" fill="#FFFFFF" stroke="#2F7FB5" stroke-width="5"/>${cruz(60, 326, 14, '#2F7FB5')}</g>
    <text x="214" y="340" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="34" letter-spacing="9" fill="#2F7FB5">CLINIC</text>
    <rect x="18" y="376" width="324" height="184" fill="#E3EBEE"/>
    <rect x="26" y="392" width="160" height="154" fill="#2F7FB5"/><rect x="32" y="398" width="148" height="142" class="vidro"/><rect x="32" y="398" width="148" height="142" fill="url(#ms-fosco)"/>
    <rect x="32" y="454" width="148" height="10" fill="#2F7FB5" opacity=".55"/>
    <circle cx="106" cy="424" r="18" fill="#FFFFFF" stroke="#2F7FB5" stroke-width="3"/>${cruz(106, 424, 9, '#2F7FB5')}
    <rect x="198" y="372" width="148" height="10" rx="2" fill="#9FC3DB"/><path d="M204 382v14M340 382v14" stroke="#7FA6BF" stroke-width="3"/>
    <rect x="206" y="392" width="128" height="168" fill="#2F7FB5"/>
    <rect class="vao" x="212" y="398" width="116" height="162"/>
    <rect class="claridade" x="212" y="398" width="116" height="162" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="212" y="398" width="58" height="162" class="vidro" stroke="#1F5F8C" stroke-width="3"/><rect x="212" y="398" width="58" height="162" fill="url(#ms-reflexo)"/><path d="M212 470h58" stroke="#FFFFFF" stroke-width="6" opacity=".7"/></g>
    <g class="porta-desliza d"><rect x="270" y="398" width="58" height="162" class="vidro" stroke="#1F5F8C" stroke-width="3"/><rect x="270" y="398" width="58" height="162" fill="url(#ms-reflexo)"/><path d="M270 470h58" stroke="#FFFFFF" stroke-width="6" opacity=".7"/></g>
    <path d="M190 560l10-10h146v10z" fill="#B9C6CC"/><path d="M196 528h150M196 528v22" stroke="#7FA6BF" stroke-width="4" stroke-linecap="round"/>
    <g><rect x="24" y="530" width="26" height="30" rx="3" fill="#C9D6DC"/><path d="M37 530q-14-20-4-40M37 530q12-24 4-44M37 530q2-26 18-36" fill="none" stroke="#4C7A3C" stroke-width="5" stroke-linecap="round"/></g>`;
  luzes.push('<rect x="32" y="398" width="148" height="142" fill="#FFF6DC" opacity=".75"/><rect x="28" y="294" width="64" height="64" rx="12" fill="#FFFFFF" opacity=".6"/>');
  return { w: 360, topo: 12, base, luz: luzes.join('') };
}

export function predioApartamentos(): DesenhoDePredio {
  const luzes: string[] = [];
  const acesas = new Set([2, 5, 6, 9, 11, 12, 15]);
  const linhas = [-14, 64, 142, 220, 298];
  const colunas = [40, 112, 214, 290];
  let janelas = '';
  linhas.forEach((y, linha) => colunas.forEach((x, coluna) => {
    const i = linha * 4 + coluna;
    janelas += `<rect x="${x - 6}" y="${y - 12}" width="62" height="10" fill="#EDE3D2"/>${janelaReta(x, y, 50, 56, acesas.has(i), luzes, '#EDE3D2', i % 5 === 0 ? '#E8A42A' : null)}`;
  }));
  // escada de incêndio sobre as duas colunas da esquerda: patamares, grades e lances em zigue-zague
  const escada = linhas.slice(1).map((y, i) => {
    const piso = y + 60;
    const lance = i % 2 === 0 ? `M40 ${piso}L150 ${piso - 78}` : `M150 ${piso}L40 ${piso - 78}`;
    return `<rect x="26" y="${piso}" width="148" height="5" fill="#22242A"/><path d="M26 ${piso - 22}h148" stroke="#22242A" stroke-width="3"/>
      ${Array.from({ length: 8 }, (_, k) => `<path d="M${30 + k * 20} ${piso - 22}v22" stroke="#22242A" stroke-width="2"/>`).join('')}
      <path d="${lance}" stroke="#22242A" stroke-width="4"/>`;
  }).join('');
  const degraus = Array.from({ length: 4 }, (_, i) => `<rect x="${200 - i * 9}" y="${500 + i * 15}" width="${84 + i * 18}" height="15" fill="${i % 2 ? '#B9AFA2' : '#CFC6B8'}"/>`).join('');
  const base = `
    <rect x="18" y="-40" width="344" height="600" fill="#A8483A"/><rect x="18" y="-40" width="344" height="600" fill="url(#ms-tijolos)"/>
    <rect x="8" y="-56" width="364" height="18" rx="3" fill="#5E2A20"/>
    ${Array.from({ length: 12 }, (_, i) => `<path d="M${24 + i * 30} -38h14l-4 10h-6z" fill="#5E2A20"/>`).join('')}
    ${janelas}
    ${escada}
    ${floreira(208, 352, 60, ['#E5534B', '#F2B33D'])}${floreira(284, 352, 60, ['#FF8FA8', '#F2B33D'])}
    <rect x="18" y="380" width="344" height="12" fill="#7C3328"/>
    ${janelaReta(40, 410, 56, 64, true, luzes, '#EDE3D2', '#5E8C4A')}${janelaReta(112, 410, 56, 64, false, luzes, '#EDE3D2')}
    ${floreira(36, 486, 136)}
    <rect x="196" y="392" width="92" height="108" fill="#5E2A20"/>
    <path d="M204 430a38 26 0 0 1 76 0z" class="vidro"/><text x="242" y="426" text-anchor="middle" font-family="Young Serif, serif" font-size="20" fill="#F4E2B8">12</text>
    <rect class="vao" x="206" y="432" width="72" height="68"/>
    <rect class="claridade" x="206" y="432" width="72" height="68" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="206" y="432" width="72" height="68" fill="#2E4A3E"/><rect x="214" y="440" width="24" height="52" rx="2" fill="none" stroke="#1E332A" stroke-width="3"/><rect x="246" y="440" width="24" height="52" rx="2" fill="none" stroke="#1E332A" stroke-width="3"/><circle cx="242" cy="468" r="3.5" fill="#E2B64C"/></g>
    ${degraus}
    <path d="M196 500C190 520 182 540 166 556M288 500C294 520 302 540 318 556" fill="none" stroke="#22242A" stroke-width="4"/>
    ${[0, 1, 2, 3].map(i => `<path d="M${194 - i * 8} ${506 + i * 15}v-22M${290 + i * 8} ${506 + i * 15}v-22" stroke="#22242A" stroke-width="2.5"/>`).join('')}
    <g transform="translate(0 -64)"><g class="gancho"><path d="M296 394h46" stroke="#22242A" stroke-width="4"/><path d="M306 394v14M334 394v14" stroke="#22242A" stroke-width="2"/>
      <rect x="290" y="406" width="64" height="44" rx="4" fill="#FFFDF6" stroke="#C8432E" stroke-width="3"/>
      <text x="322" y="425" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="20" fill="#C8432E">FOR</text>
      <text x="322" y="445" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="20" fill="#C8432E">RENT</text></g></g>`;
  luzes.push('<rect x="206" y="432" width="72" height="68" fill="url(#ms-luz-quente)" opacity=".2"/><circle cx="242" cy="384" r="7" fill="#FFE9A8"/>');
  return { w: 380, topo: -56, base, luz: luzes.join('') };
}

export interface EstiloDeSobrado {
  w: number;
  cor: string;
  cornija: string;
  moldura: string;
  porta: string;
  alturaDoTopo: number;
}

/** Sobrado de tijolo da avenida (casa de morador entre as lojas, sem interação): três andares, cornija e escadinha. */
export function sobrado({ w, cor, cornija, moldura, porta, alturaDoTopo }: EstiloDeSobrado): DesenhoDePredio {
  const luzes: string[] = [];
  const largura = (w - 72) / 2;
  const andares: number[] = [];
  for (let y = alturaDoTopo + 34; y < 380; y += 104) andares.push(y);
  const base = `
    <rect x="10" y="${alturaDoTopo}" width="${w - 20}" height="${560 - alturaDoTopo}" fill="${cor}"/><rect x="10" y="${alturaDoTopo}" width="${w - 20}" height="${560 - alturaDoTopo}" fill="url(#ms-tijolos)"/>
    <rect x="2" y="${alturaDoTopo - 14}" width="${w - 4}" height="16" rx="3" fill="${cornija}"/>
    ${Array.from({ length: Math.floor((w - 16) / 24) }, (_, i) => `<rect x="${10 + i * 24}" y="${alturaDoTopo + 2}" width="12" height="8" fill="${cornija}"/>`).join('')}
    ${andares.map((y, i) => `<rect x="24" y="${y - 10}" width="${w - 48}" height="8" fill="${moldura}" opacity=".9"/>`
      + janelaReta(28, y, largura, 74, i % 2 === 0, luzes, moldura, i === 0 ? '#FBE7C4' : null)
      + janelaReta(44 + largura, y, largura, 74, i % 2 === 1, luzes, moldura)).join('')}
    ${floreira(24, 470, w / 2 - 50)}
    <rect x="${w / 2 - 6}" y="414" width="68" height="120" rx="3" fill="${moldura}"/><rect x="${w / 2 + 2}" y="424" width="52" height="110" fill="${porta}"/>
    <path d="M${w / 2 + 2} 424a26 18 0 0 1 52 0" class="vidro"/><circle cx="${w / 2 + 44}" cy="484" r="3.5" fill="#F2B33D"/>
    <rect x="${w / 2 - 14}" y="534" width="84" height="13" fill="#CDBCA4"/><rect x="${w / 2 - 22}" y="547" width="100" height="13" fill="#B8A790"/>`;
  return { w, topo: alturaDoTopo - 14, base, luz: luzes.join('') };
}

/**
 * A entrada de outro bairro, no fim da rua: dois pilares de tijolo com lampiões, a placa verde da esquina com o nome
 * do bairro, bandeirolas e a avenida seguindo em perspectiva entre os pilares, com os prédios dela ao fundo.
 * `comCaminhao`: o caminhão de mudança estacionado na frente (o bairro acabou de abrir para o aluno).
 */
export function predioPortal(bairro: string, codigoDoNivel: string, comCaminhao: boolean): DesenhoDePredio {
  const nivel = codigoDoNivel.replace(/[^A-Za-z0-9]/g, '').slice(0, 3);
  const nome = bairro.replace(/[<>&"]/g, '').toUpperCase().slice(0, 16);
  const luzes: string[] = [];
  const pilar = (x: number) => {
    luzes.push(`<circle cx="${x + 26}" cy="128" r="16" fill="#FFE9A8"/>`);
    return `<rect x="${x}" y="150" width="52" height="410" fill="#A8483A"/><rect x="${x}" y="150" width="52" height="410" fill="url(#ms-tijolos)"/>
      <rect x="${x - 6}" y="142" width="64" height="14" rx="2" fill="#5E2A20"/><path d="M${x + 26} 142v-8" stroke="#22242A" stroke-width="4"/>
      <circle cx="${x + 26}" cy="128" r="13" fill="#F4EFE4" stroke="#22242A" stroke-width="3"/><path d="M${x + 14} 116h24" stroke="#22242A" stroke-width="4"/>`;
  };
  const bandeirolas = Array.from({ length: 11 }, (_, i) => {
    const x = 84 + i * 18;
    const y = 252 + Math.sin((i / 10) * Math.PI) * 18;
    return `<path d="M${x} ${y.toFixed(1)}l9 20 9-20z" fill="${['#E8504A', '#F2B33D', '#2FA39A', '#3B5BA9'][i % 4]}"/>`;
  }).join('');
  const caminhao = comCaminhao ? `
    <g class="caminhao">
      <rect x="40" y="420" width="190" height="112" rx="6" fill="#F4EFE4" stroke="#2A1F17" stroke-width="3"/>
      <rect x="40" y="420" width="190" height="20" rx="6" fill="#E8A42A"/>
      <text x="135" y="476" text-anchor="middle" font-family="Shrikhand, cursive" font-size="26" fill="#C8432E">Maple</text>
      <text x="135" y="504" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="20" letter-spacing="3" fill="#2A1F17">MOVERS</text>
      <path d="M230 452h52l30 36v44h-82z" fill="#E8A42A" stroke="#2A1F17" stroke-width="3"/><path d="M240 462h38l20 26h-58z" class="vidro"/>
      <rect x="296" y="508" width="20" height="10" rx="3" fill="#FFE9A8"/>
      ${[86, 196, 282].map(cx => `<circle cx="${cx}" cy="538" r="20" fill="#2A2A30"/><circle cx="${cx}" cy="538" r="8" fill="#C9CED6"/>`).join('')}
      <g><rect x="250" y="400" width="44" height="34" fill="#C58A4E" stroke="#8B5A2B" stroke-width="2"/><path d="M250 412h44M272 400v12" stroke="#8B5A2B" stroke-width="2"/></g>
    </g>` : '';
  if (comCaminhao) luzes.push('<rect x="296" y="508" width="20" height="10" rx="3" fill="#FFF6C8"/>');
  const base = `
    <g>
      <rect class="f-predio" x="84" y="110" width="62" height="220"/><rect class="f-predio" x="214" y="90" width="62" height="240"/>
      ${[[96, 130], [120, 170], [96, 210], [226, 110], [250, 150], [226, 190], [250, 240]].map(([x, y]) => `<rect class="f-janela" x="${x}" y="${y}" width="12" height="18"/>`).join('')}
      <g opacity=".75">
        <rect class="f-predio" x="146" y="286" width="22" height="44"/><rect class="f-predio" x="170" y="296" width="20" height="34"/><rect class="f-predio" x="192" y="280" width="22" height="50"/>
        ${[[151, 294], [174, 304], [197, 288]].map(([x, y]) => `<rect class="f-janela" x="${x}" y="${y}" width="6" height="8"/>`).join('')}
      </g>
    </g>
    <path d="M84 560L276 560L192 330L168 330Z" fill="#4A4650"/><path d="M180 556v-28M180 508v-24M180 468v-18M180 432v-14M180 404v-10M180 382v-8M180 364v-6M180 350v-4" stroke="#F2D58A" stroke-width="4"/>
    <path d="M84 560L168 330L160 330L60 560Z" fill="#CDB9A0"/><path d="M276 560L192 330L200 330L300 560Z" fill="#CDB9A0"/>
    ${[[128, 446, 1], [150, 388, .7], [232, 446, 1], [210, 388, .7]].map(([x, y, e]) => `<g transform="translate(${x} ${y}) scale(${e})"><path d="M0 0v-46" stroke="#22242A" stroke-width="3"/><circle cx="0" cy="-50" r="6" fill="#F4EFE4" stroke="#22242A" stroke-width="2"/></g>`).join('')}
    ${pilar(30)}${pilar(278)}
    <path d="M82 248Q180 284 278 248" fill="none" stroke="#2A1F17" stroke-width="2"/>${bandeirolas}
    <path d="M100 236V222M260 236V222" stroke="#22242A" stroke-width="4"/>
    <rect x="58" y="168" width="244" height="58" rx="9" fill="#1F5A47" stroke="#0E3328" stroke-width="3"/><rect x="64" y="174" width="232" height="46" rx="5" fill="none" stroke="#F4EAD2" stroke-width="2"/>
    <text x="180" y="208" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="24" letter-spacing="2" fill="#FFFFFF">${nome}</text>
    <circle cx="302" cy="168" r="22" fill="#F2B33D" stroke="#2A1F17" stroke-width="3"/><text x="302" y="177" text-anchor="middle" font-family="Shrikhand, cursive" font-size="22" fill="#2A1F17">${nivel}</text>
    ${caminhao}`;
  return { w: 360, topo: 106, base, luz: luzes.join('') };
}
