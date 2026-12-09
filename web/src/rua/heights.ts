import { floreira, janelaReta } from './pecas';
import type { DesenhoDePredio } from './predios';

/**
 * Fachadas da Maple Heights (B2, ADR 019), no mesmo sistema das outras (`predios.ts`, `avenida.ts`): viewBox
 * `w × 560`, chão em y = 560, `luz` acende no fim de tarde e à noite, `topo` é o ponto mais alto. A Heights é o
 * bairro alto e moderno da cidade: a redação da Heights Gazette com o letreiro no telhado, o salão da associação de
 * moradores, um prédio de escritórios de vidro e o cineclube com a marquise de letras — e, entre eles, casas
 * modernas de concreto e madeira com varandas de vidro.
 *
 * Mesma regra das letras: nada menor que 20 unidades do desenho.
 */

const FONTE_UI = 'font-family="Schibsted Grotesk, sans-serif" font-weight="900"';

/** Uma mesa com monitor vista pela janela acesa (silhueta escura sobre a luz). */
function mesaComMonitor(x: number, y: number): string {
  return `<rect x="${x}" y="${y}" width="30" height="20" rx="2" fill="#2E3440"/><rect x="${x + 12}" y="${y + 20}" width="6" height="8" fill="#2E3440"/><rect x="${x - 10}" y="${y + 28}" width="52" height="5" fill="#5A4636"/>`;
}

export function predioJornal(): DesenhoDePredio {
  const luzes: string[] = [];
  let janelas = '';
  const acesas = new Set([0, 2, 4, 5]);
  [62, 160].forEach((y, linha) => {
    [40, 150, 260].forEach((x, coluna) => {
      const i = linha * 3 + coluna;
      janelas += `<rect x="${x}" y="${y}" width="100" height="78" class="vidro"/><rect x="${x}" y="${y}" width="100" height="78" fill="url(#ms-reflexo)"/>
        <path d="M${x + 33} ${y}v78M${x + 67} ${y}v78M${x} ${y + 39}h100" stroke="#2F4A3F" stroke-width="3"/>
        <rect x="${x}" y="${y}" width="100" height="78" fill="none" stroke="#2F4A3F" stroke-width="6"/>
        <rect x="${x - 8}" y="${y + 78}" width="116" height="9" rx="2" fill="#C9B994"/>`;
      if (acesas.has(i)) luzes.push(`<rect x="${x}" y="${y}" width="100" height="78" fill="url(#ms-luz-quente)"/>${mesaComMonitor(x + 34, y + 40)}<path d="M${x + 33} ${y}v78M${x + 67} ${y}v78M${x} ${y + 39}h100" stroke="#2F4A3F" stroke-opacity=".6" stroke-width="3"/>`);
    });
  });
  // o letreiro do telhado: "HEIGHTS" numa placa estreita e "Gazette" numa larga, presas em dois postes sobre a cornija
  const letreiro = (cor: string) => `<text x="200" y="-16" text-anchor="middle" ${FONTE_UI} font-size="22" letter-spacing="9" fill="${cor}">HEIGHTS</text>
    <text x="200" y="22" text-anchor="middle" font-family="Young Serif, serif" font-size="34" fill="${cor}">Gazette</text>`;
  const base = `
    <path d="M80 34V-40M320 34V-40" stroke="#22303A" stroke-width="5"/>
    <path d="M100 34l16-28M140 34l16-28M244 34l16-28M284 34l16-28" stroke="#22303A" stroke-width="3"/>
    <rect x="112" y="-40" width="176" height="32" rx="4" fill="#1E2B26"/><rect x="108" y="-6" width="184" height="38" rx="4" fill="#1E2B26"/>
    ${letreiro('#F2E6C8')}
    <rect x="20" y="40" width="360" height="520" fill="#E8DCC4"/><rect x="20" y="40" width="360" height="520" fill="url(#ms-cantaria)"/>
    <rect x="10" y="32" width="380" height="16" rx="3" fill="#2F4A3F"/>
    ${janelas}
    <rect x="14" y="254" width="372" height="34" fill="#1A1A1E"/>
    <g class="letreiro-noticia"><text x="200" y="279" text-anchor="middle" ${FONTE_UI} font-size="21" letter-spacing="2" fill="#FFB84A">LATEST: BRIDGE CLOSED</text></g>
    <rect x="20" y="288" width="360" height="272" fill="#D9CBAE"/><rect x="20" y="288" width="360" height="272" fill="url(#ms-cantaria)"/>
    <rect x="28" y="318" width="186" height="196" fill="#2F4A3F"/><rect x="36" y="326" width="170" height="180" class="vidro"/>
    <g class="rotativa" opacity=".9">
      <circle cx="78" cy="452" r="30" fill="#5A5E66"/><circle cx="78" cy="452" r="12" fill="#2E3238"/>
      <circle cx="156" cy="452" r="30" fill="#5A5E66"/><circle cx="156" cy="452" r="12" fill="#2E3238"/>
      <path d="M48 420h138" stroke="#F4EFE4" stroke-width="8"/><path d="M58 352h120v40H58z" fill="#F4EFE4"/>
      <path d="M68 364h70M68 376h50" stroke="#2A1F17" stroke-opacity=".45" stroke-width="4"/><rect x="146" y="360" width="22" height="22" fill="#B23A48"/>
      <rect x="44" y="486" width="154" height="20" fill="#3A3C44"/>
    </g>
    <rect x="36" y="326" width="170" height="180" fill="url(#ms-reflexo)"/>
    <rect x="28" y="514" width="186" height="10" fill="#C9B994"/>
    <rect x="240" y="300" width="124" height="34" rx="3" fill="#2F4A3F"/>
    <text x="302" y="325" text-anchor="middle" font-family="Young Serif, serif" font-size="22" fill="#E8C677">GAZETTE</text>
    <rect x="244" y="342" width="116" height="218" fill="#2F4A3F"/>
    <rect class="vao" x="254" y="352" width="96" height="208"/>
    <rect class="claridade" x="254" y="352" width="96" height="208" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="254" y="352" width="96" height="208" fill="#24392F"/><rect x="266" y="364" width="72" height="96" rx="3" class="vidro"/><rect x="266" y="364" width="72" height="96" fill="url(#ms-reflexo)"/><circle cx="338" cy="492" r="4.5" fill="#E2B64C"/></g>
    <g class="pacotes"><rect x="214" y="526" width="26" height="34" fill="#F4EFE4" stroke="#8B7A66" stroke-width="2"/><path d="M214 538h26M214 550h26M227 526v34" stroke="#C8432E" stroke-width="2.5"/></g>`;
  luzes.push(`<g>${letreiro('#FFE7A0')}</g>`, '<rect x="36" y="326" width="170" height="180" fill="url(#ms-luz-quente)" opacity=".55"/>');
  return { w: 400, topo: -44, base, luz: luzes.join('') };
}

export function predioAssembleia(): DesenhoDePredio {
  const luzes: string[] = [];
  const janelaAlta = (x: number, acesa: boolean) => {
    const d = `M${x} 380V290a35 35 0 0 1 70 0V380z`;
    if (acesa) luzes.push(`<path d="${d}" fill="url(#ms-luz-quente)"/>`);
    return `<path d="${d}" class="vidro"/><path d="${d}" fill="url(#ms-reflexo)"/><path d="${d}" fill="none" stroke="#FFFFFF" stroke-width="6"/>
      <path d="M${x + 35} 256V380M${x} 320H${x + 70}" stroke="#FFFFFF" stroke-width="4"/><rect x="${x - 8}" y="380" width="86" height="10" rx="2" fill="#FFFFFF"/>`;
  };
  const bandeirolas = Array.from({ length: 13 }, (_, i) => {
    const x = 36 + i * 24;
    const y = 160 + Math.sin((i / 12) * Math.PI) * 16;
    return `<path d="M${x} ${y.toFixed(1)}l11 22 11-22z" fill="${['#2F7A4A', '#E2B64C', '#3B5BA9', '#E8504A'][i % 4]}"/>`;
  }).join('');
  const base = `
    <path d="M190 40L380 154H0z" fill="#3E5C76"/><path d="M190 58L348 150H32z" fill="#F4EBD8"/>
    <circle cx="190" cy="112" r="26" class="vidro"/><circle cx="190" cy="112" r="26" fill="none" stroke="#FFFFFF" stroke-width="6"/><path d="M190 86v52M164 112h52" stroke="#FFFFFF" stroke-width="4"/>
    <rect x="20" y="150" width="340" height="410" fill="#E6D39E"/><rect x="20" y="150" width="340" height="410" fill="url(#ms-ripas)"/>
    <rect x="10" y="146" width="360" height="12" rx="2" fill="#2F4A62"/>
    <path d="M34 164Q190 196 346 164" fill="none" stroke="#2A1F17" stroke-width="2"/>${bandeirolas}
    <rect x="70" y="196" width="240" height="46" rx="6" fill="#2F4A62"/><rect x="76" y="202" width="228" height="34" rx="4" fill="none" stroke="#E2B64C" stroke-width="2"/>
    <text x="190" y="228" text-anchor="middle" ${FONTE_UI} font-size="22" letter-spacing="2" fill="#FFFFFF">RESIDENTS' HALL</text>
    ${janelaAlta(36, true)}${janelaAlta(274, false)}
    <rect x="140" y="262" width="100" height="72" rx="4" fill="#FFFFFF"/><rect x="148" y="270" width="84" height="56" class="vidro"/><path d="M190 270v56" stroke="#FFFFFF" stroke-width="4"/>
    <g class="quadro-avisos"><rect x="30" y="414" width="96" height="84" rx="3" fill="#8B5A2B"/><rect x="36" y="420" width="84" height="72" fill="#C99A63"/>
      <rect x="42" y="426" width="34" height="26" fill="#FFF6DC" transform="rotate(-4 59 439)"/><rect x="80" y="428" width="32" height="30" fill="#BFE0F2" transform="rotate(5 96 443)"/>
      <rect x="44" y="458" width="70" height="28" fill="#F2B33D"/><text x="79" y="480" text-anchor="middle" ${FONTE_UI} font-size="20" fill="#2A1F17">VOTE</text>
      <circle cx="59" cy="428" r="3" fill="#C8432E"/><circle cx="96" cy="430" r="3" fill="#2F7A4A"/></g>
    <path d="M136 372h108l10 18H126z" fill="#2F4A62"/>
    <rect x="144" y="390" width="92" height="160" fill="#FFFFFF"/>
    <rect class="vao" x="152" y="398" width="76" height="152"/>
    <rect class="claridade" x="152" y="398" width="76" height="152" fill="url(#ms-luz-quente)"/>
    <g class="porta"><rect x="152" y="398" width="76" height="152" fill="#2F7A4A"/><rect x="160" y="408" width="26" height="60" rx="2" fill="none" stroke="#25603A" stroke-width="3"/><rect x="194" y="408" width="26" height="60" rx="2" fill="none" stroke="#25603A" stroke-width="3"/><rect x="160" y="478" width="60" height="62" rx="2" fill="none" stroke="#25603A" stroke-width="3"/><circle cx="216" cy="474" r="4" fill="#E2B64C"/></g>
    <rect x="128" y="548" width="124" height="12" fill="#CDBCA4"/>
    <path d="M252 560l70-20h40v20z" fill="#BDB4A6"/><path d="M252 548l70-20h38" fill="none" stroke="#5A5E66" stroke-width="4"/>
    ${floreira(268, 506, 80, ['#E8504A', '#F2B33D', '#FFFFFF'])}`;
  luzes.push('<rect x="148" y="270" width="84" height="56" fill="url(#ms-luz-quente)"/><circle cx="190" cy="112" r="24" fill="#FFE9A8" opacity=".85"/>');
  return { w: 380, topo: 40, base, luz: luzes.join('') };
}

export function predioEscritorio(): DesenhoDePredio {
  const luzes: string[] = [];
  const acesas = new Set([1, 3, 4, 8, 10, 13, 14, 17, 19].map(i => i - 8).filter(i => i >= 0).concat([2, 5]));
  let vidros = '';
  for (let andar = 0; andar < 4; andar++) {
    for (let coluna = 0; coluna < 4; coluna++) {
      const x = 42 + coluna * 70;
      const y = 48 + andar * 72;
      const i = andar * 4 + coluna;
      vidros += `<rect x="${x}" y="${y}" width="66" height="64" class="vidro"/>`;
      if (acesas.has(i)) luzes.push(`<rect x="${x}" y="${y}" width="66" height="64" fill="#FFF3D6"/>${i % 2 ? mesaComMonitor(x + 18, y + 26) : `<circle cx="${x + 22}" cy="${y + 36}" r="9" fill="#3A3C44"/><rect x="${x + 12}" y="${y + 46}" width="22" height="18" rx="6" fill="#3A3C44"/><rect x="${x + 38}" y="${y + 40}" width="20" height="24" rx="3" fill="#4C7A3C"/>`}`);
    }
  }
  const base = `
    <path d="M250 8V-30" stroke="#2E3440" stroke-width="5"/><circle cx="250" cy="-32" r="5" fill="#E8504A"/>
    <rect x="22" y="8" width="316" height="28" rx="3" fill="#2E3440"/>
    <rect x="30" y="36" width="300" height="524" fill="#3D5A73"/>
    ${vidros}
    <rect x="30" y="36" width="300" height="296" fill="url(#ms-reflexo)"/>
    ${[38, 108, 178, 248, 318].map(x => `<rect x="${x}" y="36" width="6" height="296" fill="#2E3440"/>`).join('')}
    ${Array.from({ length: 5 }, (_, i) => `<rect x="30" y="${40 + i * 72}" width="300" height="6" fill="#2E3440"/>`).join('')}
    <rect x="30" y="332" width="300" height="56" fill="#2E3440"/>
    <rect x="50" y="340" width="260" height="40" rx="5" fill="#F4F1EA"/>
    <circle cx="76" cy="360" r="11" fill="none" stroke="#2F6FBF" stroke-width="5"/><path d="M70 360h12M76 354v12" stroke="#2F6FBF" stroke-width="3"/>
    <text x="194" y="369" text-anchor="middle" ${FONTE_UI} font-size="22" letter-spacing="1" fill="#2E3440">HEIGHTS HUB</text>
    <rect x="30" y="388" width="300" height="172" fill="#2E3440"/>
    <rect x="38" y="396" width="88" height="164" class="vidro"/><rect x="234" y="396" width="88" height="164" class="vidro"/>
    <g opacity=".85"><rect x="50" y="500" width="64" height="30" rx="3" fill="#C9B994"/><rect x="62" y="486" width="20" height="14" fill="#2E3440"/><rect x="254" y="510" width="24" height="50" rx="4" fill="#5A5E66"/><circle cx="266" cy="496" r="16" fill="#4C7A3C"/><circle cx="296" cy="506" r="12" fill="#5E8C4A"/><rect x="288" y="516" width="16" height="44" rx="3" fill="#5A5E66"/></g>
    <rect x="38" y="396" width="88" height="164" fill="url(#ms-reflexo)"/><rect x="234" y="396" width="88" height="164" fill="url(#ms-reflexo)"/>
    <rect x="18" y="386" width="324" height="10" rx="2" fill="#8C96A3"/>
    <rect class="vao" x="134" y="402" width="92" height="158"/>
    <rect class="claridade" x="134" y="402" width="92" height="158" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="134" y="402" width="46" height="158" class="vidro" stroke="#1E232B" stroke-width="3"/><rect x="134" y="402" width="46" height="158" fill="url(#ms-reflexo)"/><path d="M174 456v50" stroke="#C9CED6" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="180" y="402" width="46" height="158" class="vidro" stroke="#1E232B" stroke-width="3"/><rect x="180" y="402" width="46" height="158" fill="url(#ms-reflexo)"/><path d="M186 456v50" stroke="#C9CED6" stroke-width="4" stroke-linecap="round"/></g>`;
  luzes.push('<rect x="38" y="396" width="88" height="164" fill="#FFF3D6" opacity=".5"/><rect x="234" y="396" width="88" height="164" fill="#FFF3D6" opacity=".5"/><rect x="50" y="340" width="260" height="40" rx="5" fill="none" stroke="#BFE0FF" stroke-width="4"/><circle cx="250" cy="-32" r="8" fill="#FF6B5D"/>');
  return { w: 360, topo: -40, base, luz: luzes.join('') };
}

export function predioCineclube(): DesenhoDePredio {
  const luzes: string[] = [];
  const lampadasDaPlaca = Array.from({ length: 9 }, (_, i) => -60 + i * 24);
  const lampadasDaMarquise = Array.from({ length: 17 }, (_, i) => 48 + i * 19);
  const lampada = (cx: number, cy: number, cor: string) => `<circle cx="${cx}" cy="${cy}" r="4" fill="${cor}"/>`;
  luzes.push(
    `<g class="lampadas">${lampadasDaPlaca.map(y => lampada(168, y, '#FFF1B8') + lampada(232, y, '#FFF1B8')).join('')}${lampadasDaMarquise.map(x => lampada(x, 264, '#FFF1B8') + lampada(x, 346, '#FFF1B8')).join('')}</g>`,
  );
  const janelasDeco = [64, 170, 276].map(x => `<path d="M${x} 236V160l30-24 30 24v76z" class="vidro"/><path d="M${x} 236V160l30-24 30 24v76z" fill="none" stroke="#E2B64C" stroke-width="4"/><path d="M${x + 30} 140v96" stroke="#E2B64C" stroke-width="3"/>`).join('');
  const cartaz = (x: number, fundo: string, forma: string) => `<rect x="${x}" y="388" width="74" height="110" rx="3" fill="#E2B64C"/><rect x="${x + 6}" y="394" width="62" height="98" fill="${fundo}"/>${forma}`;
  const letrasDaMarquise = `<text x="200" y="295" text-anchor="middle" ${FONTE_UI} font-size="20" letter-spacing="6" fill="#B23A48">TONIGHT</text>
    <text x="200" y="330" text-anchor="middle" ${FONTE_UI} font-size="28" letter-spacing="4" fill="#1E1A22">THE LETTER</text>`;
  const base = `
    <rect x="20" y="70" width="360" height="490" fill="#7A2E3A"/>
    ${[44, 356].map(x => `<rect x="${x - 6}" y="70" width="12" height="490" fill="#64242F"/>`).join('')}
    <path d="M20 70h360v-18l-20-12H40l-20 12z" fill="#5A1E28"/>
    ${[100, 140, 180, 220, 260, 300].map(x => `<path d="M${x} 40v-16h12v16" fill="#E2B64C"/>`).join('')}
    ${janelasDeco}
    <g class="placa-cine"><rect x="168" y="-72" width="64" height="232" rx="8" fill="#B23A48" stroke="#E2B64C" stroke-width="4"/>
      ${['C', 'I', 'N', 'E'].map((letra, i) => `<text x="200" y="${-30 + i * 50}" text-anchor="middle" ${FONTE_UI} font-size="38" fill="#FFF3D6">${letra}</text>`).join('')}
      ${lampadasDaPlaca.map(y => lampada(168, y, '#F3E2B4') + lampada(232, y, '#F3E2B4')).join('')}</g>
    <path d="M28 256h344l-16 98H44z" fill="#2A1F17"/>
    <rect x="44" y="268" width="312" height="72" fill="#FFF8EA"/>
    ${letrasDaMarquise}
    ${lampadasDaMarquise.map(x => lampada(x, 264, '#F3E2B4') + lampada(x, 346, '#F3E2B4')).join('')}
    <rect x="20" y="354" width="360" height="206" fill="#64242F"/>
    ${cartaz(34, '#1E2B4A', '<circle cx="71" cy="430" r="18" fill="#F2D58A"/><path d="M48 492l23-40 23 40z" fill="#0E1426"/>')}
    ${cartaz(292, '#E8A42A', '<rect x="312" y="420" width="34" height="44" fill="#FFF8EA" transform="rotate(-8 329 442)"/><path d="M316 426l17 12 17-12" fill="none" stroke="#B23A48" stroke-width="3" transform="rotate(-8 329 442)"/>')}
    <rect x="126" y="372" width="148" height="188" fill="#2A1F17"/>
    <rect class="vao" x="134" y="380" width="132" height="180"/>
    <rect class="claridade" x="134" y="380" width="132" height="180" fill="url(#ms-luz-quente)"/>
    <g class="porta-desliza e"><rect x="134" y="380" width="66" height="180" fill="#B23A48" stroke="#E2B64C" stroke-width="3"/><rect x="146" y="394" width="42" height="80" rx="20" class="vidro"/><path d="M192 470v40" stroke="#E2B64C" stroke-width="4" stroke-linecap="round"/></g>
    <g class="porta-desliza d"><rect x="200" y="380" width="66" height="180" fill="#B23A48" stroke="#E2B64C" stroke-width="3"/><rect x="212" y="394" width="42" height="80" rx="20" class="vidro"/><path d="M208 470v40" stroke="#E2B64C" stroke-width="4" stroke-linecap="round"/></g>
    <path d="M110 560v-36M290 560v-36" stroke="#C9A043" stroke-width="5"/><path d="M110 532q90 14 180 0" fill="none" stroke="#B23A48" stroke-width="6"/>
    <circle cx="110" cy="522" r="6" fill="#E2B64C"/><circle cx="290" cy="522" r="6" fill="#E2B64C"/>`;
  // a placa da marquise acende por trás das letras: as letras são redesenhadas por cima da luz, para continuarem legíveis
  luzes.push(`<rect x="44" y="268" width="312" height="72" fill="#FFF3C8" opacity=".55"/>${letrasDaMarquise}`, ['C', 'I', 'N', 'E'].map((letra, i) => `<text x="200" y="${-30 + i * 50}" text-anchor="middle" ${FONTE_UI} font-size="38" fill="#FFFFFF">${letra}</text>`).join(''));
  return { w: 400, topo: -76, base, luz: luzes.join('') };
}

export interface EstiloDeResidencia {
  w: number;
  cor: string;
  madeira: string;
  moldura: string;
  porta: string;
  alturaDoTopo: number;
}

/** Casa moderna da Heights (entre as lojas, sem interação): concreto claro, ripas de madeira, varanda de vidro e telhado reto. */
export function residencia({ w, cor, madeira, moldura, porta, alturaDoTopo }: EstiloDeResidencia): DesenhoDePredio {
  const luzes: string[] = [];
  const meio = Math.round(w * 0.55);
  const andares: number[] = [];
  for (let y = alturaDoTopo + 30; y < 360; y += 120) andares.push(y);
  const base = `
    <rect x="10" y="${alturaDoTopo}" width="${w - 20}" height="${560 - alturaDoTopo}" fill="${cor}"/>
    <rect x="${meio}" y="${alturaDoTopo}" width="${w - 10 - meio}" height="${560 - alturaDoTopo}" fill="${madeira}"/>
    ${Array.from({ length: Math.floor((w - 10 - meio) / 10) }, (_, i) => `<path d="M${meio + 6 + i * 10} ${alturaDoTopo}V560" stroke="#000" stroke-opacity=".12" stroke-width="2"/>`).join('')}
    <rect x="4" y="${alturaDoTopo - 12}" width="${w - 8}" height="14" fill="${moldura}"/>
    ${andares.map((y, i) => janelaReta(24, y, meio - 44, 84, i % 2 === 0, luzes, moldura, i === 0 ? '#E9E2D2' : null)
      + `<rect x="18" y="${y + 70}" width="${meio - 32}" height="26" fill="#BFE0F2" fill-opacity=".45" stroke="${moldura}" stroke-width="3"/>`
      + `<rect x="${meio + 14}" y="${y + 14}" width="${w - meio - 38}" height="56" class="vidro"/>`).join('')}
    ${floreira(20, 470, meio - 36, ['#9C7CE0', '#F2B33D', '#FFFFFF'])}
    <rect x="${meio - 10}" y="420" width="${w - meio - 6}" height="10" fill="${moldura}"/>
    <rect x="${meio + 6}" y="430" width="52" height="118" fill="${porta}"/><rect x="${meio + 46}" y="474" width="4" height="28" rx="2" fill="#C9CED6"/>
    <rect x="${meio - 4}" y="548" width="80" height="12" fill="#BDB4A6"/>`;
  return { w, topo: alturaDoTopo - 12, base, luz: luzes.join('') };
}
