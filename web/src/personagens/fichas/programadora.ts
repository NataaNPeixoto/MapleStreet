import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/** As cinco perfurações do rolo de filme do broche, em volta do centro. */
const FUROS_DO_ROLO = [0, 72, 144, 216, 288]
  .map(graus => `<circle cx="${(5.5 * Math.cos((graus * Math.PI) / 180)).toFixed(1)}" cy="${(5.5 * Math.sin((graus * Math.PI) / 180)).toFixed(1)}" r="2.4" fill="#2A2A36"/>`)
  .join('');

/**
 * Ruby, a programadora do cineclube da Maple Heights (figurante do B2), quem escolhe os filmes da semana: jaqueta de
 * veludo cotelê ferrugem sobre blusa listrada, broche de rolo de filme, argolas douradas, cabelo ruivo cacheado com
 * franja, saia midi verde-escura e botinhas.
 */
export const programadora: FichaDePersonagem = {
  codigo: 'programadora',
  nome: 'Ruby',
  pele: { base: '#EFC2A0', palpebra: '#E0B08C', orelha: '#E8B996', pescoco: '#DDAD8A', nariz: '#D29F7C', bochecha: '#F08A76', opacidadeDaBochecha: 0.5 },
  sobrancelha: { cor: '#8E3A1E', espessura: 6 },
  bracos: { ombros: [114, 246], largura: 23, manga: '#B5532F', mangaLonga: true, punho: '#9C4526' },
  camadas: {
    pernas: `
      <path d="M118 352 L242 352 L256 478 L104 478 Z" fill="#2E5A48"/>
      <path d="M150 360 L140 476 M180 360 L180 476 M210 360 L220 476" stroke="#25493A" stroke-width="2.5"/>
      <rect x="136" y="474" width="28" height="52" fill="#DDAD8A"/><rect x="196" y="474" width="28" height="52" fill="#DDAD8A"/>
      <path d="M132 506 L166 506 L168 540 L130 540 Z M194 506 L228 506 L230 540 L192 540 Z" fill="#4A2A1C"/>
      ${sapatos('#4A2A1C', '#2A170E')}`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 360 L112 360 Z" fill="#F4EFE4"/>
      ${[260, 278, 296, 314, 332, 350].map(y => `<path d="M150 ${y} L210 ${y}" stroke="#2A2A36" stroke-width="7"/>`).join('')}
      <path d="M160 242 Q180 256 200 242" fill="none" stroke="#2A2A36" stroke-width="5"/>`,
    frenteDoTronco: `
      <path d="M114 266 C114 252 132 244 156 242 L164 254 L156 368 L110 368 Z" fill="#B5532F"/>
      <path d="M246 266 C246 252 228 244 204 242 L196 254 L204 368 L250 368 Z" fill="#B5532F"/>
      ${[124, 134, 144, 216, 226, 236].map(x => `<path d="M${x} 280 L${x} 364" stroke="#9C4526" stroke-width="2.5"/>`).join('')}
      <path d="M156 242 L164 254 L150 290 L142 262 Z M204 242 L196 254 L210 290 L218 262 Z" fill="#9C4526"/>
      <rect x="120" y="316" width="30" height="24" rx="3" fill="#9C4526"/>
      <g transform="translate(226 296)"><circle r="12" fill="#2A2A36"/><circle r="9" fill="#C9CED6"/>${FUROS_DO_ROLO}</g>`,
    nuca: `
      <path d="M96 236 C70 170 92 92 180 86 C268 92 290 170 264 236 C256 250 240 246 236 230 L124 230 C120 246 104 250 96 236 Z" fill="#B8441E"/>
      ${[[92, 200], [100, 230], [268, 200], [260, 230], [96, 166], [264, 166]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="16" fill="#B8441E"/>`).join('')}`,
    brincos: '<circle cx="112" cy="208" r="9" fill="none" stroke="#E2B64C" stroke-width="3.5"/><circle cx="248" cy="208" r="9" fill="none" stroke="#E2B64C" stroke-width="3.5"/>',
    cabeloFrontal: `
      <path d="M104 166 C96 108 132 82 180 82 C228 82 264 108 256 166 C250 148 240 138 230 134 C218 146 200 140 190 132 C178 144 160 144 150 134 C138 142 120 140 112 134 C108 144 106 154 104 166 Z" fill="#C24E24"/>
      ${[[132, 104], [164, 94], [198, 94], [230, 106]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="15" fill="#C24E24"/>`).join('')}
      <path d="M128 100 Q138 92 146 102 M186 92 Q196 86 204 96 M222 104 Q232 98 238 110" fill="none" stroke="#E0743E" stroke-width="3.5" stroke-linecap="round"/>`,
  },
};
