/**
 * Os interiores da Maple Avenue (B1, ADR 018) no palco da história, no mesmo esquema de `cenarios.ts`: peças SVG
 * soltas posicionadas em `historia.css` com unidades do palco, `.interior` com a luz da hora e o móvel da frente
 * (`.cenario-movel`) diante de quem ele serve, pelo `data-lugar` do ator:
 *
 * - hotel: a recepção — quadro de chaves, relógios do mundo, lustre e o balcão de mármore diante da Sofia (ponta);
 * - entrevista: a sala de reunião da Avenue Creative — janelão, mural de referências, planta e a mesa comprida diante
 *   de todos (entrevista é conversa de mesa);
 * - consulta: o consultório — tabela de letras, pôster do coração, armário de vidro e a mesa da Dana (ponta);
 * - apartamento: a sala vazia — marcas dos quadros que saíram, porta da varanda, lâmpada pelada e as caixas de
 *   mudança no canto, diante do Mr. Russo (ponta).
 *
 * Tudo é decorativo (`aria-hidden`); o texto que aparece (números das chaves, letras da tabela) não é necessário.
 */
import { DEFINICOES, SVG, ceuDaJanela, luminaria } from './pecas-do-palco';

// ---------- hotel: a recepção ----------

const HOTEL = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janela-arco">${SVG('0 0 200 250', `
      <defs><clipPath id="pi-recorte-hotel"><path d="M16 236V100a84 84 0 0 1 168 0v136z"/></clipPath></defs>
      <path d="M0 250V100a100 100 0 0 1 200 0v150z" fill="#5E1A27"/>
      ${ceuDaJanela(16, 16, 168, 220, 'pi-recorte-hotel')}
      <path d="M100 16v220M16 140h168" stroke="#5E1A27" stroke-width="7"/>
      <path d="M8 60q-10 90 6 190h22q-14-100 0-190z" fill="#B23A48"/><path d="M192 60q10 90-6 190h-22q14-100 0-190z" fill="#B23A48"/>
      <rect x="-8" y="236" width="216" height="14" rx="4" fill="#C9A043"/>`)}</span>
    <span class="peca peca-chaves">${SVG('0 0 240 170', `
      <rect x="0" y="0" width="240" height="170" rx="8" fill="#6B3A22" stroke="#C9A043" stroke-width="6"/>
      ${Array.from({ length: 12 }, (_, i) => {
        const x = 16 + (i % 4) * 54;
        const y = 16 + Math.floor(i / 4) * 50;
        const chave = i % 5 !== 2
          ? `<path d="M${x + 22} ${y + 10}v16" stroke="#C9A043" stroke-width="2"/><rect x="${x + 16}" y="${y + 24}" width="12" height="16" rx="3" fill="${['#B23A48', '#2B4A7A', '#E2B64C'][i % 3]}"/>`
          : '';
        return `<rect x="${x}" y="${y}" width="46" height="42" rx="3" fill="#4A2715"/><circle cx="${x + 22}" cy="${y + 9}" r="3" fill="#C9A043"/>${chave}`;
      }).join('')}`)}</span>
    <span class="peca peca-relogios">${SVG('0 0 270 100', [40, 135, 230].map((cx, i) => `
      <circle cx="${cx}" cy="44" r="36" fill="#FFF8E7" stroke="#C9A043" stroke-width="6"/>
      <path d="M${cx} 44L${cx + [-14, 10, 18][i]} ${44 + [-16, -18, 6][i]}" stroke="#2A1F17" stroke-width="4" stroke-linecap="round"/>
      <path d="M${cx} 44V${22}" stroke="#2A1F17" stroke-width="2.5" stroke-linecap="round" transform="rotate(${[40, 160, 260][i]} ${cx} 44)"/>
      <circle cx="${cx}" cy="44" r="3.5" fill="#B23A48"/>
      <rect x="${cx - 30}" y="84" width="60" height="14" rx="3" fill="#5E1A27"/>`).join(''))}</span>
    <span class="peca peca-lustre">${SVG('0 0 120 130', `
      <circle class="lampada-luz" cx="60" cy="86" r="64" fill="url(#pi-claridade)"/>
      <path d="M60 0v40" stroke="#8B6A2A" stroke-width="3"/>
      <path d="M14 70q46 26 92 0" fill="none" stroke="#C9A043" stroke-width="5"/><path d="M30 56q30 16 60 0" fill="none" stroke="#C9A043" stroke-width="4"/>
      <circle cx="60" cy="44" r="8" fill="#C9A043"/>
      ${[14, 37, 60, 83, 106].map((x, i) => `<path d="M${x} ${i % 4 === 0 ? 70 : 78}v-12" stroke="#C9A043" stroke-width="3"/><path d="M${x} ${i % 4 === 0 ? 56 : 64}c-4-6 0-10 0-12c0 2 4 6 0 12z" fill="#FFD27A"/>`).join('')}
      ${[22, 44, 76, 98].map(x => `<path d="M${x} 80l3 12-3 8-3-8z" fill="#E9F4FF" opacity=".9"/>`).join('')}`)}</span>
  </div>
  <div class="cenario-movel cenario-recepcao">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="16" fill="#EFE7DA"/><path d="M40 4l30 8M150 2l40 10M230 6l26 6" stroke="#CFC2AE" stroke-width="2"/>
      <rect x="0" y="16" width="300" height="84" fill="#7A2333"/><rect x="0" y="16" width="300" height="84" fill="url(#pi-ripas)"/>
      <rect x="0" y="40" width="300" height="8" fill="#C9A043"/><path d="M0 17h300" stroke="#4A1320" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-recepcao-itens">${SVG('0 0 140 60', `
      <path d="M10 56a18 18 0 0 1 36 0z" fill="#C9A043"/><rect x="6" y="54" width="44" height="6" rx="2" fill="#8B6A2A"/><rect x="25" y="32" width="6" height="6" rx="2" fill="#C9A043"/>
      <g transform="rotate(-6 96 48)"><rect x="66" y="38" width="62" height="20" rx="2" fill="#2B4A7A"/><rect x="96" y="38" width="3" height="20" fill="#1C3358"/><path d="M72 46h18M104 46h18" stroke="#E2B64C" stroke-width="2"/></g>`)}</span>
  </div>`;

// ---------- entrevista: a sala de reunião da Avenue Creative ----------

const ENTREVISTA = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janelao">${SVG('0 0 340 210', `
      <defs><clipPath id="pi-recorte-agencia"><rect x="10" y="10" width="320" height="186"/></clipPath></defs>
      <rect x="0" y="0" width="340" height="206" rx="4" fill="#2B2D33"/>
      ${ceuDaJanela(10, 10, 320, 186, 'pi-recorte-agencia')}
      <path d="M90 10v186M170 10v186M250 10v186" stroke="#2B2D33" stroke-width="6"/>
      <rect x="-6" y="200" width="352" height="10" rx="3" fill="#1E2026"/>`)}</span>
    <span class="peca peca-mural">${SVG('0 0 230 160', `
      <rect x="0" y="0" width="230" height="160" rx="6" fill="#E9E4DA" stroke="#2B2D33" stroke-width="5"/>
      <rect x="14" y="14" width="70" height="56" fill="#3B5BA9"/><circle cx="36" cy="42" r="14" fill="#F2B33D"/><path d="M14 70l26-22 18 14 26-24v32z" fill="#2FA39A"/>
      ${['#E8504A', '#F2B33D', '#2FA39A', '#3B5BA9', '#2B2D33'].map((cor, i) => `<rect x="${98 + i * 24}" y="16" width="20" height="40" rx="3" fill="${cor}"/>`).join('')}
      <rect x="98" y="66" width="116" height="10" rx="3" fill="#2B2D33" opacity=".25"/>
      ${[[16, 88, '#FFE27A', -3], [70, 92, '#FF9FB2', 4], [126, 88, '#8FD3C1', -2], [178, 94, '#9CC2F2', 3]]
        .map(([x, y, cor, r]) => `<g transform="rotate(${r} ${Number(x) + 20} ${Number(y) + 20})"><rect x="${x}" y="${y}" width="40" height="40" rx="2" fill="${cor}"/><path d="M${Number(x) + 7} ${Number(y) + 14}h24M${Number(x) + 7} ${Number(y) + 23}h16" stroke="#2A1F17" stroke-opacity=".35" stroke-width="3" stroke-linecap="round"/></g>`).join('')}
      <path d="M60 30c30 10 40 40 70 30" fill="none" stroke="#E8504A" stroke-width="3" stroke-dasharray="6 5"/>`)}</span>
    <span class="peca peca-planta">${SVG('0 0 110 230', `
      <path d="M55 200V60" stroke="#4E3A22" stroke-width="5"/>
      ${[[55, 40, -20], [30, 80, -40], [80, 70, 35], [26, 130, -30], [84, 120, 30], [40, 170, -20], [72, 165, 25]]
        .map(([x, y, r]) => `<ellipse cx="${x}" cy="${y}" rx="22" ry="30" fill="${Number(y) % 20 ? '#4C7A3C' : '#5E8C4A'}" transform="rotate(${r} ${x} ${y})"/>`).join('')}
      <path d="M26 196h58l-8 34H34z" fill="#F4F1EA" stroke="#2B2D33" stroke-width="4"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2B2D33', 'cone')}</span>
    <span class="peca peca-luminaria peca-luminaria-2">${luminaria('#F2B33D', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-reuniao">
    ${SVG('0 0 400 100', `<rect x="0" y="0" width="400" height="12" fill="#F4F1EA"/><rect x="0" y="12" width="400" height="88" fill="#2B2D33"/><path d="M0 13h400" stroke="#C9C4B8" stroke-width="3"/><rect x="0" y="30" width="400" height="6" fill="#F2B33D" opacity=".85"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-mesa-reuniao-itens">${SVG('0 0 260 60', `
      <path d="M10 56l14-34h56l-10 34z" fill="#C9CED6"/><path d="M16 52l11-26h46l-8 26z" fill="#9FC2F0"/><rect x="6" y="54" width="84" height="6" rx="2" fill="#8A9099"/>
      <g transform="rotate(4 150 48)"><rect x="118" y="34" width="70" height="24" rx="2" fill="#E8504A"/><rect x="124" y="40" width="40" height="5" fill="#FFFFFF" opacity=".8"/></g>
      <path d="M214 26h22l-3 32h-16z" fill="#D8F0FF" opacity=".8" stroke="#9FC3DB" stroke-width="2"/><rect x="218" y="40" width="14" height="16" fill="#9FD3FF" opacity=".6"/>`)}</span>
  </div>`;

// ---------- consulta: o consultório ----------

const CONSULTA = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela">${SVG('0 0 200 180', `
      <defs><clipPath id="pi-recorte-clinica"><rect x="12" y="12" width="176" height="150" rx="4"/></clipPath></defs>
      <rect x="0" y="0" width="200" height="174" rx="10" fill="#FFFFFF"/>
      ${ceuDaJanela(12, 12, 176, 150, 'pi-recorte-clinica')}
      <rect x="12" y="98" width="176" height="64" fill="url(#pi-fosco)"/>
      <path d="M100 12v150" stroke="#FFFFFF" stroke-width="8"/>
      <rect x="-6" y="166" width="212" height="12" rx="4" fill="#9FC3DB"/>`)}</span>
    <span class="peca peca-tabela">${SVG('0 0 120 170', `
      <rect x="0" y="0" width="120" height="170" rx="4" fill="#FFFFFF" stroke="#C9D6DC" stroke-width="5"/>
      <text x="60" y="52" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="44" fill="#2A1F17">E</text>
      <text x="60" y="88" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="26" letter-spacing="6" fill="#2A1F17">F P</text>
      <text x="60" y="114" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="18" letter-spacing="5" fill="#2A1F17">T O Z</text>
      <text x="60" y="134" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="12" letter-spacing="4" fill="#2A1F17">L P E D</text>
      <path d="M22 150h76" stroke="#E5534B" stroke-width="3"/>`)}</span>
    <span class="peca peca-coracao">${SVG('0 0 150 170', `
      <rect x="0" y="0" width="150" height="170" rx="6" fill="#F7FBFD" stroke="#2F7FB5" stroke-width="5"/>
      <path d="M75 132C36 104 26 80 34 62c8-18 32-20 41 0c9-20 33-18 41 0c8 18-2 42-41 70z" fill="#E5534B"/>
      <path d="M58 70q8-10 16 0M76 88h26M88 76v24" fill="none" stroke="#FFFFFF" stroke-width="4" stroke-linecap="round" opacity=".7"/>
      <path d="M12 150h30l8-14 10 24 8-10h70" fill="none" stroke="#2F7FB5" stroke-width="4" stroke-linejoin="round"/>`)}</span>
    <span class="peca peca-armario">${SVG('0 0 160 190', `
      <rect x="0" y="0" width="160" height="190" rx="6" fill="#FFFFFF" stroke="#B9CCD6" stroke-width="5"/>
      <rect x="10" y="10" width="68" height="110" fill="#D8ECF5"/><rect x="82" y="10" width="68" height="110" fill="#D8ECF5"/>
      ${[50, 90].map(y => `<path d="M10 ${y}h140" stroke="#B9CCD6" stroke-width="4"/>`).join('')}
      ${[[16, 30, '#F28B82'], [34, 26, '#7FB3E8'], [52, 34, '#FFFFFF'], [90, 30, '#7FC9A7'], [110, 22, '#F7D36B'], [128, 32, '#FFFFFF'], [18, 70, '#B79BDB'], [40, 74, '#FFFFFF'], [96, 70, '#F2A65E'], [120, 74, '#7FB3E8']]
        .map(([x, y, cor]) => `<rect x="${x}" y="${y}" width="16" height="${y === 30 || y === 70 ? 18 : 22}" rx="3" fill="${cor}" stroke="#C9D6DC" stroke-width="1.5"/>`).join('')}
      <rect x="10" y="128" width="140" height="52" rx="3" fill="#EEF4F7"/><path d="M80 128v52" stroke="#B9CCD6" stroke-width="4"/><path d="M66 150v10M94 150v10" stroke="#9AA6AA" stroke-width="4" stroke-linecap="round"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2F7FB5', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-consultorio">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="12" fill="#E6EEF2"/><rect x="0" y="12" width="300" height="88" fill="#FFFFFF"/><rect x="0" y="50" width="300" height="10" fill="#2F7FB5"/><path d="M0 13h300" stroke="#B9CCD6" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-consultorio-itens">${SVG('0 0 150 60', `
      <rect x="8" y="22" width="40" height="38" rx="3" fill="#8B5E3C"/><rect x="14" y="28" width="28" height="30" fill="#FFFFFF"/><rect x="20" y="18" width="16" height="8" rx="2" fill="#C9CED6"/><path d="M18 36h20M18 44h16M18 52h18" stroke="#9AA6AA" stroke-width="2.5"/>
      <rect x="70" y="30" width="44" height="30" rx="4" fill="#3A3F4A"/><rect x="76" y="36" width="32" height="12" rx="2" fill="#9BF0C2"/><path d="M114 44q20 0 24 16" fill="none" stroke="#3A3F4A" stroke-width="4"/>`)}</span>
  </div>`;

// ---------- apartamento: a sala vazia ----------

const APARTAMENTO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-porta-varanda">${SVG('0 0 170 250', `
      <defs><clipPath id="pi-recorte-apartamento"><rect x="12" y="12" width="146" height="226"/></clipPath></defs>
      <rect x="0" y="0" width="170" height="250" rx="4" fill="#FFFFFF"/>
      ${ceuDaJanela(12, 12, 146, 226, 'pi-recorte-apartamento')}
      <g clip-path="url(#pi-recorte-apartamento)"><path d="M12 190h146" stroke="#22242A" stroke-width="4"/>${Array.from({ length: 9 }, (_, i) => `<path d="M${18 + i * 17} 190v48" stroke="#22242A" stroke-width="3"/>`).join('')}
        <rect x="120" y="160" width="26" height="30" rx="3" fill="#C8432E"/><circle cx="127" cy="152" r="12" fill="#5E8C4A"/><circle cx="140" cy="148" r="10" fill="#6FA055"/></g>
      <path d="M85 12v226" stroke="#FFFFFF" stroke-width="8"/><circle cx="76" cy="132" r="4" fill="#9AA6AA"/>`)}</span>
    <span class="peca peca-marcas">${SVG('0 0 260 140', `
      <rect x="6" y="10" width="90" height="70" fill="#FFFFFF" opacity=".35"/><rect x="118" y="0" width="56" height="76" fill="#FFFFFF" opacity=".35"/><rect x="190" y="20" width="66" height="50" fill="#FFFFFF" opacity=".35"/>
      ${[[51, 10], [146, 0], [223, 20]].map(([x, y]) => `<circle cx="${x}" cy="${y + 4}" r="3" fill="#8C7B68"/>`).join('')}
      <path d="M30 120h80" stroke="#8C7B68" stroke-width="3" stroke-dasharray="2 8" stroke-linecap="round"/>`)}</span>
    <span class="peca peca-placa-aluguel">${SVG('0 0 110 96', `
      <path d="M18 34L55 6L92 34" fill="none" stroke="#8B5A2B" stroke-width="2.5"/><circle cx="55" cy="6" r="4" fill="#5A4E44"/>
      <rect x="4" y="30" width="102" height="64" rx="6" fill="#FFFDF6" stroke="#C8432E" stroke-width="4"/>
      <text x="55" y="58" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" fill="#C8432E">FOR</text>
      <text x="55" y="83" text-anchor="middle" font-family="Schibsted Grotesk, sans-serif" font-weight="900" font-size="22" fill="#C8432E">RENT</text>`)}</span>
    <span class="peca peca-lampada">${SVG('0 0 80 150', `
      <circle class="lampada-luz" cx="40" cy="110" r="60" fill="url(#pi-claridade)"/>
      <path d="M40 0v86" stroke="#2A1F17" stroke-width="2.5"/><rect x="33" y="84" width="14" height="12" rx="2" fill="#5A4E44"/>
      <path d="M40 96c-14 0-16 22 0 30c16-8 14-30 0-30z" fill="#FFF3C4" stroke="#C9B68A" stroke-width="2"/>`)}</span>
  </div>
  <div class="cenario-movel cenario-caixas">
    ${SVG('0 0 300 100', `
      <rect x="10" y="30" width="120" height="70" fill="#C58A4E"/><path d="M10 52h120M70 30v22" stroke="#8B5A2B" stroke-width="3"/><path d="M10 30l18-14h84l18 14z" fill="#D9A066"/>
      <rect x="30" y="66" width="44" height="16" rx="2" fill="#FFFDF6"/><path d="M36 74h32" stroke="#2A1F17" stroke-width="3" stroke-linecap="round" opacity=".6"/>
      <rect x="140" y="50" width="150" height="50" fill="#B57A40"/><path d="M140 70h150M215 50v20" stroke="#8B5A2B" stroke-width="3"/>
      <rect x="168" y="8" width="96" height="42" fill="#D9A066"/><path d="M168 26h96M216 8v18" stroke="#8B5A2B" stroke-width="3"/>
      <path d="M180 0q10 10 24 4" fill="none" stroke="#E5534B" stroke-width="3"/>`, ' preserveAspectRatio="xMaxYMax meet"')}
  </div>`;

/** Os interiores da Maple Avenue, pelo código do tema no banco. */
export const CENARIOS_DA_AVENIDA: Readonly<Record<string, string>> = {
  hotel: HOTEL,
  entrevista: ENTREVISTA,
  consulta: CONSULTA,
  apartamento: APARTAMENTO,
};
