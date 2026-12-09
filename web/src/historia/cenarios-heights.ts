/**
 * Os interiores da Maple Heights (B2, ADR 019) no palco da história, no mesmo esquema de `cenarios.ts` e
 * `cenarios-avenida.ts`: peças SVG soltas posicionadas em `historia.css` com unidades do palco, `.interior` com a luz
 * da hora (o céu nas janelas, as luminárias que acendem) e o móvel da frente (`.cenario-movel`):
 *
 * - jornal: a redação da Heights Gazette — janelão com a cidade, mural de primeiras páginas, relógio do fechamento,
 *   pilhas de jornal e a mesa da editora (máquina de escrever, provas) diante da ponta;
 * - assembleia: o salão da associação de moradores — lambri, janela em arco, bandeirolas, quadro de avisos e a mesa
 *   da diretoria (sineta, jarra d'água) diante da ponta;
 * - escritorio: a sala de reunião envidraçada — parede de vidro com a vista, quadro branco com o gráfico, tela com
 *   as barras e a mesa de vidro comprida diante de todos (reunião é conversa de mesa);
 * - cineclube: a sala do cineclube — cortinas de veludo, a tela com o facho do projetor, arandelas, uma janelinha
 *   alta e a fileira de poltronas na frente de todos.
 *
 * Tudo é decorativo (`aria-hidden`).
 */
import { DEFINICOES, SVG, ceuDaJanela, luminaria } from './pecas-do-palco';

const FONTE = 'font-family="Schibsted Grotesk, sans-serif" font-weight="900"';

// ---------- jornal: a redação ----------

const JORNAL = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janelao">${SVG('0 0 300 200', `
      <defs><clipPath id="pi-recorte-redacao"><rect x="10" y="10" width="280" height="176"/></clipPath></defs>
      <rect x="0" y="0" width="300" height="196" rx="3" fill="#2F4A3F"/>
      ${ceuDaJanela(10, 10, 280, 176, 'pi-recorte-redacao')}
      <path d="M103 10v176M196 10v176M10 70h280M10 128h280" stroke="#2F4A3F" stroke-width="5"/>
      <rect x="-6" y="190" width="312" height="10" rx="3" fill="#C9B994"/>`)}</span>
    <span class="peca peca-mural-capas">${SVG('0 0 240 170', `
      <rect x="0" y="0" width="240" height="170" rx="5" fill="#C99A63" stroke="#8B5A2B" stroke-width="6"/>
      ${[[14, 14, -3], [88, 10, 2], [164, 16, -2], [20, 92, 3], [96, 88, -2], [170, 94, 2]].map(([x, y, r], i) => `
        <g transform="rotate(${r} ${Number(x) + 30} ${Number(y) + 34})"><rect x="${x}" y="${y}" width="60" height="68" fill="#FBF7EE"/>
        <rect x="${Number(x) + 6}" y="${Number(y) + 6}" width="48" height="8" fill="#2A1F17"/>
        <rect x="${Number(x) + 6}" y="${Number(y) + 20}" width="${i % 2 ? 22 : 48}" height="18" fill="${['#9FB6D2', '#E8B53A', '#B23A48'][i % 3]}"/>
        <path d="M${Number(x) + 6} ${Number(y) + 46}h48M${Number(x) + 6} ${Number(y) + 54}h40M${Number(x) + 6} ${Number(y) + 62}h44" stroke="#2A1F17" stroke-opacity=".35" stroke-width="3"/>
        <circle cx="${Number(x) + 30}" cy="${Number(y) + 3}" r="3.5" fill="#C8322E"/></g>`).join('')}`)}</span>
    <span class="peca peca-relogio-fechamento">${SVG('0 0 120 150', `
      <circle cx="60" cy="60" r="54" fill="#FBF7EE" stroke="#2F4A3F" stroke-width="8"/>
      ${Array.from({ length: 12 }, (_, i) => `<path d="M60 14v10" stroke="#2A1F17" stroke-width="4" transform="rotate(${i * 30} 60 60)"/>`).join('')}
      <path d="M60 60L60 26M60 60L86 70" stroke="#2A1F17" stroke-width="5" stroke-linecap="round"/><circle cx="60" cy="60" r="5" fill="#C8322E"/>
      <rect x="6" y="122" width="108" height="26" rx="4" fill="#C8322E"/>
      <text x="60" y="142" text-anchor="middle" ${FONTE} font-size="18" letter-spacing="2" fill="#FFFFFF">DEADLINE</text>`)}</span>
    <span class="peca peca-pilhas">${SVG('0 0 150 120', `
      ${[[0, 70], [44, 40], [92, 60]].map(([x, h]) => Array.from({ length: Math.round(Number(h) / 10) }, (_, k) => `<rect x="${Number(x) + (k % 2) * 3}" y="${120 - (k + 1) * 10}" width="52" height="9" fill="${k % 3 ? '#F4EFE4' : '#E6DCCB'}" stroke="#B8A790" stroke-width="1.5"/>`).join('')).join('')}
      <path d="M44 80h56M70 80v40" stroke="#C8432E" stroke-width="3"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2F4A3F', 'sino')}</span>
    <span class="peca peca-luminaria peca-luminaria-2">${luminaria('#2F4A3F', 'sino')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-redacao">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="14" fill="#8B5E3C"/><rect x="0" y="14" width="300" height="86" fill="#5A3E2B"/><rect x="0" y="14" width="300" height="86" fill="url(#pi-ripas)"/><path d="M0 15h300" stroke="#3A281B" stroke-width="3"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-redacao-itens">${SVG('0 0 160 64', `
      <rect x="8" y="26" width="64" height="34" rx="5" fill="#2F4A3F"/><rect x="14" y="10" width="52" height="22" fill="#FBF7EE"/><path d="M20 18h40M20 24h30" stroke="#2A1F17" stroke-opacity=".4" stroke-width="2.5"/>
      ${[16, 26, 36, 46, 56].map(x => `<circle cx="${x}" cy="44" r="3" fill="#D9D4CC"/><circle cx="${x + 4}" cy="52" r="3" fill="#D9D4CC"/>`).join('')}
      <g transform="rotate(-5 116 50)"><rect x="86" y="38" width="60" height="24" fill="#FBF7EE" stroke="#B8A790" stroke-width="2"/><path d="M92 46h40M92 54h28" stroke="#C8322E" stroke-width="2.5"/></g>
      <path d="M150 16l6 44" stroke="#E8B53A" stroke-width="5" stroke-linecap="round"/>`)}</span>
  </div>`;

// ---------- assembleia: o salão da associação ----------

const ASSEMBLEIA = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janela-arco">${SVG('0 0 180 240', `
      <defs><clipPath id="pi-recorte-salao"><path d="M14 228V90a76 76 0 0 1 152 0v138z"/></clipPath></defs>
      <path d="M0 240V90a90 90 0 0 1 180 0v150z" fill="#FFFFFF"/>
      ${ceuDaJanela(14, 14, 152, 214, 'pi-recorte-salao')}
      <path d="M90 14v214M14 120h152" stroke="#FFFFFF" stroke-width="7"/>
      <rect x="-6" y="228" width="192" height="12" rx="3" fill="#2F4A62"/>`)}</span>
    <span class="peca peca-bandeirolas">${SVG('0 0 400 50', `
      <path d="M0 6Q200 40 400 6" fill="none" stroke="#2A1F17" stroke-width="2"/>
      ${Array.from({ length: 15 }, (_, i) => { const x = 10 + i * 26; const y = 6 + Math.sin((x / 400) * Math.PI) * 17; return `<path d="M${x} ${y.toFixed(1)}l11 22 11-22z" fill="${['#2F7A4A', '#E2B64C', '#3B5BA9', '#E8504A'][i % 4]}"/>`; }).join('')}`, ' preserveAspectRatio="none"')}</span>
    <span class="peca peca-avisos">${SVG('0 0 200 150', `
      <rect x="0" y="0" width="200" height="150" rx="5" fill="#8B5A2B"/><rect x="8" y="8" width="184" height="134" fill="#C99A63"/>
      <rect x="18" y="16" width="70" height="52" fill="#FFF6DC" transform="rotate(-3 53 42)"/><path d="M26 30h50M26 40h40M26 50h46" stroke="#2A1F17" stroke-opacity=".35" stroke-width="3"/>
      <rect x="104" y="18" width="78" height="46" fill="#BFE0F2" transform="rotate(4 143 41)"/><circle cx="124" cy="40" r="10" fill="#4C7A3C"/><rect x="138" y="32" width="34" height="18" fill="#8B5A2B" opacity=".6"/>
      <rect x="22" y="80" width="156" height="50" fill="#F2B33D"/>
      <text x="100" y="114" text-anchor="middle" ${FONTE} font-size="26" letter-spacing="3" fill="#2A1F17">VOTE!</text>
      <circle cx="53" cy="18" r="4" fill="#C8432E"/><circle cx="143" cy="20" r="4" fill="#2F7A4A"/><circle cx="100" cy="82" r="4" fill="#3B5BA9"/>`)}</span>
    <span class="peca peca-bandeira-salao">${SVG('0 0 90 220', `
      <path d="M10 220V10" stroke="#C9A043" stroke-width="5"/><circle cx="10" cy="8" r="6" fill="#E2B64C"/>
      <path d="M13 16h66q-10 30 0 60h-66z" fill="#2F7A4A"/><circle cx="44" cy="46" r="14" fill="#E2B64C"/><path d="M36 50l8-14 8 14z" fill="#2F7A4A"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#2F4A62', 'sino')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-diretoria">
    ${SVG('0 0 300 100', `<rect x="0" y="0" width="300" height="12" fill="#6B4A32"/><rect x="0" y="12" width="300" height="88" fill="#2F7A4A"/><path d="M0 13h300" stroke="#1F5A36" stroke-width="3"/><path d="M0 24h300" stroke="#E2B64C" stroke-width="5"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-diretoria-itens">${SVG('0 0 150 64', `
      <path d="M18 60v-8h28v8z" fill="#6B4A32"/><path d="M22 52a10 10 0 0 1 20 0z" fill="#E2B64C"/><path d="M32 42v-8" stroke="#6B4A32" stroke-width="4"/><circle cx="32" cy="32" r="4" fill="#6B4A32"/>
      <path d="M70 60V26q0-6 6-6h18q6 0 6 6v34z" fill="#D8F0FF" opacity=".85" stroke="#9FC3DB" stroke-width="2"/><rect x="72" y="38" width="26" height="22" fill="#9FD3FF" opacity=".6"/><path d="M100 30q10 4 0 16" fill="none" stroke="#9FC3DB" stroke-width="3"/>
      <g transform="rotate(-4 128 54)"><rect x="110" y="44" width="38" height="18" fill="#FBF7EE" stroke="#B8A790" stroke-width="2"/><path d="M114 50h28M114 56h20" stroke="#2A1F17" stroke-opacity=".4" stroke-width="2"/></g>`)}</span>
  </div>`;

// ---------- escritorio: a sala de reunião envidraçada ----------

const ESCRITORIO = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-parede-vidro">${SVG('0 0 360 220', `
      <defs><clipPath id="pi-recorte-escritorio"><rect x="6" y="6" width="348" height="208"/></clipPath></defs>
      <rect x="0" y="0" width="360" height="220" fill="#2E3440"/>
      ${ceuDaJanela(6, 6, 348, 208, 'pi-recorte-escritorio')}
      <path d="M93 6v208M180 6v208M267 6v208" stroke="#2E3440" stroke-width="5"/>
      <rect x="6" y="6" width="348" height="208" fill="#BFE0FF" opacity=".12"/>`)}</span>
    <span class="peca peca-quadro-branco">${SVG('0 0 220 150', `
      <rect x="0" y="0" width="220" height="140" rx="5" fill="#FFFFFF" stroke="#C9CED6" stroke-width="6"/>
      <path d="M20 120h180M20 120V20" stroke="#2E3440" stroke-width="3"/>
      <path d="M24 108l34-20 30 10 34-34 30 8 40-44" fill="none" stroke="#2F6FBF" stroke-width="5" stroke-linejoin="round"/>
      <path d="M190 28l12 0 0 12" fill="none" stroke="#2F6FBF" stroke-width="5"/>
      ${[[30, 30, '#FFE27A'], [70, 26, '#8FD3C1']].map(([x, y, cor]) => `<rect x="${x}" y="${y}" width="30" height="30" fill="${cor}"/>`).join('')}
      <rect x="60" y="140" width="100" height="8" rx="3" fill="#C9CED6"/><rect x="74" y="134" width="18" height="6" rx="2" fill="#E8504A"/>`)}</span>
    <span class="peca peca-tela-reuniao">${SVG('0 0 170 120', `
      <rect x="0" y="0" width="170" height="104" rx="6" fill="#1E232B"/><rect x="8" y="8" width="154" height="88" rx="3" fill="#F4F8FC"/>
      ${[[22, 50], [48, 36], [74, 58], [100, 28], [126, 70]].map(([x, h]) => `<rect x="${x}" y="${84 - Number(h)}" width="18" height="${h}" fill="${Number(x) === 126 ? '#2F7A4A' : '#2F6FBF'}"/>`).join('')}
      <path d="M16 86h138" stroke="#2E3440" stroke-width="2"/>
      <rect x="78" y="104" width="14" height="14" fill="#2E3440"/>`)}</span>
    <span class="peca peca-planta">${SVG('0 0 110 230', `
      <path d="M55 200V60" stroke="#4E3A22" stroke-width="5"/>
      ${[[55, 40, -20], [30, 80, -40], [80, 70, 35], [26, 130, -30], [84, 120, 30], [40, 170, -20], [72, 165, 25]]
        .map(([x, y, r]) => `<ellipse cx="${x}" cy="${y}" rx="22" ry="30" fill="${Number(y) % 20 ? '#4C7A3C' : '#5E8C4A'}" transform="rotate(${r} ${x} ${y})"/>`).join('')}
      <rect x="28" y="196" width="54" height="34" rx="4" fill="#5A5E66"/>`)}</span>
    <span class="peca peca-luminaria peca-luminaria-1">${luminaria('#E4E1DA', 'cone')}</span>
    <span class="peca peca-luminaria peca-luminaria-2">${luminaria('#E4E1DA', 'cone')}</span>
  </div>
  <div class="cenario-movel cenario-mesa-vidro">
    ${SVG('0 0 400 100', `<rect x="0" y="0" width="400" height="12" fill="#CFE6F5" opacity=".95"/><path d="M0 12h400" stroke="#8FB0C8" stroke-width="3"/><rect x="0" y="14" width="400" height="86" fill="#3D4652"/><rect x="0" y="30" width="400" height="5" fill="#2F6FBF" opacity=".85"/>`, ' preserveAspectRatio="none"')}
    <span class="cenario-mesa-vidro-itens">${SVG('0 0 260 60', `
      <path d="M10 56l14-34h56l-10 34z" fill="#C9CED6"/><path d="M16 52l11-26h46l-8 26z" fill="#BFD6EE"/><rect x="6" y="54" width="84" height="6" rx="2" fill="#8A9099"/>
      <path d="M128 36h22v22h-22z" fill="#FFFFFF" stroke="#C9CED6" stroke-width="2"/><path d="M150 42q8 2 0 10" fill="none" stroke="#C9CED6" stroke-width="3"/><path d="M134 30q3-6 0-10M142 30q3-6 0-10" fill="none" stroke="#C9CED6" stroke-width="2"/>
      <g transform="rotate(4 210 50)"><rect x="180" y="40" width="64" height="18" rx="2" fill="#FFFFFF" stroke="#C9CED6" stroke-width="2"/><path d="M186 46h40M186 52h26" stroke="#2F6FBF" stroke-width="2.5"/></g>`)}</span>
  </div>`;

// ---------- cineclube: a sala ----------

const CORTINA = (x: number, espelhada: boolean) => `<g transform="${espelhada ? `translate(${2 * x + 90} 0) scale(-1 1)` : ''}">
  <path d="M${x} 0h90v230q-30 10-50 0q-20-60-40-40z" fill="#8E2433"/>
  ${[18, 38, 58, 76].map(dx => `<path d="M${x + dx} 0v${210 - dx}" stroke="#6E1A27" stroke-width="6"/>`).join('')}
  <path d="M${x + 4} 120q40 14 80 0" fill="none" stroke="#E2B64C" stroke-width="6"/></g>`;

const CINECLUBE = `
  <div class="interior">
    ${DEFINICOES}
    <span class="peca peca-janela peca-janelinha">${SVG('0 0 120 90', `
      <defs><clipPath id="pi-recorte-cine"><rect x="10" y="10" width="100" height="66" rx="30"/></clipPath></defs>
      <rect x="0" y="0" width="120" height="86" rx="40" fill="#E2B64C"/>
      ${ceuDaJanela(10, 10, 100, 66, 'pi-recorte-cine')}
      <path d="M60 10v66" stroke="#E2B64C" stroke-width="5"/>`)}</span>
    <span class="peca peca-tela">${SVG('0 0 420 250', `
      <rect x="40" y="20" width="340" height="190" rx="4" fill="#F4F1EA" stroke="#2A1F17" stroke-width="6"/>
      <rect x="40" y="20" width="340" height="190" fill="url(#pi-claridade)" class="tela-luz"/>
      <g opacity=".55"><circle cx="270" cy="80" r="26" fill="#F2D58A"/><path d="M60 200l80-70 50 40 60-60 110 90z" fill="#3B4A6B"/></g>
      ${CORTINA(0, false)}${CORTINA(330, true)}
      <path d="M0 0h420v24H0z" fill="#6E1A27"/>${Array.from({ length: 14 }, (_, i) => `<path d="M${i * 30} 24q15 18 30 0" fill="#8E2433"/>`).join('')}`)}</span>
    <span class="peca peca-facho">${SVG('0 0 200 120', '<path d="M200 0L0 50v20L200 120z" fill="#FFF6D6" opacity=".22"/><circle cx="196" cy="60" r="10" fill="#FFF6D6" opacity=".8"/>', ' preserveAspectRatio="none"')}</span>
    <span class="peca peca-arandela peca-arandela-1">${SVG('0 0 60 110', '<circle class="lampada-luz" cx="30" cy="40" r="34" fill="url(#pi-claridade)"/><path d="M14 30h32l-6 26H20z" fill="#E2B64C"/><rect x="26" y="56" width="8" height="30" fill="#C9A043"/>')}</span>
    <span class="peca peca-arandela peca-arandela-2">${SVG('0 0 60 110', '<circle class="lampada-luz" cx="30" cy="40" r="34" fill="url(#pi-claridade)"/><path d="M14 30h32l-6 26H20z" fill="#E2B64C"/><rect x="26" y="56" width="8" height="30" fill="#C9A043"/>')}</span>
  </div>
  <div class="cenario-movel cenario-poltronas">
    ${SVG('0 0 400 100', Array.from({ length: 6 }, (_, i) => {
      const x = 4 + i * 66;
      return `<path d="M${x} 100V30q0-24 30-24t30 24v70z" fill="#B23A48"/><path d="M${x + 6} 96V34q0-20 24-20t24 20v62" fill="none" stroke="#8E2433" stroke-width="4"/><rect x="${x - 2}" y="64" width="64" height="12" rx="4" fill="#6E1A27"/>`;
    }).join(''), ' preserveAspectRatio="none"')}
  </div>`;

/** Os interiores da Maple Heights, pelo código do tema no banco. */
export const CENARIOS_DA_HEIGHTS: Readonly<Record<string, string>> = {
  jornal: JORNAL,
  assembleia: ASSEMBLEIA,
  escritorio: ESCRITORIO,
  cineclube: CINECLUBE,
};
