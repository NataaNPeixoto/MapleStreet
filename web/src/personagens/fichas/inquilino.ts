import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/** Os cachos do cabelo do Leo: [x, y, raio]. */
const CACHOS_DE_CIMA: [number, number, number][] = [
  [122, 132, 16], [134, 110, 17], [156, 96, 17], [180, 92, 18], [204, 96, 17], [226, 110, 17], [238, 132, 16],
];

/**
 * Leo, o amigo músico que vai dividir o apartamento com a Lia (B1): jaqueta jeans de mangas compridas sobre camiseta
 * clara com uma nota musical, alça de violão atravessada no peito e o braço do violão aparecendo atrás do ombro, cabelo
 * preto cacheado, calça preta e tênis vermelhos.
 */
export const inquilino: FichaDePersonagem = {
  codigo: 'inquilino',
  nome: 'Leo',
  pele: { base: '#A8714D', palpebra: '#98633F', orelha: '#A06A46', pescoco: '#936040', nariz: '#875838', bochecha: '#C0705C', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#1E1612', espessura: 7 },
  bracos: { ombros: [112, 248], largura: 24, manga: '#4F7CAC', mangaLonga: true, punho: '#43699A' },
  camadas: {
    pernas: `
      <path d="M114 354 L246 354 L246 520 L184 520 L180 392 L176 520 L114 520 Z" fill="#2B2B33"/>
      <path d="M136 440 L156 444 M204 452 L222 448" stroke="#3E3E48" stroke-width="3" stroke-linecap="round"/>
      ${sapatos('#C8432E')}
      ${CADARCOS}`,
    costas: `
      <g transform="rotate(20 244 230)">
        <rect x="236" y="130" width="16" height="120" rx="3" fill="#7A4A26"/>
        <rect x="232" y="108" width="24" height="28" rx="5" fill="#5A3418"/>
        <circle cx="236" cy="116" r="3" fill="#D9D4CC"/><circle cx="252" cy="116" r="3" fill="#D9D4CC"/>
        <circle cx="236" cy="128" r="3" fill="#D9D4CC"/><circle cx="252" cy="128" r="3" fill="#D9D4CC"/>
      </g>`,
    tronco: `
      <path d="M112 266 C112 252 132 244 156 242 L204 242 C228 244 248 252 248 266 L250 360 L110 360 Z" fill="#ECE6DA"/>
      <circle cx="176" cy="312" r="8" fill="#2B2B33"/><path d="M183 312 L183 284 L196 290" fill="none" stroke="#2B2B33" stroke-width="4" stroke-linecap="round"/>`,
    frenteDoTronco: `
      <path d="M116 262 C118 250 136 244 154 242 L162 360 L110 362 Z" fill="#4F7CAC"/>
      <path d="M244 262 C242 250 224 244 206 242 L198 360 L250 362 Z" fill="#4F7CAC"/>
      <path d="M154 242 L146 258 L158 270 Z M206 242 L214 258 L202 270 Z" fill="#43699A"/>
      <path d="M118 300 L156 300 M204 300 L242 300" stroke="#E0A84A" stroke-width="2" stroke-dasharray="4 3"/>
      <rect x="126" y="304" width="24" height="18" rx="2" fill="#43699A"/><rect x="210" y="304" width="24" height="18" rx="2" fill="#43699A"/>
      <circle cx="138" cy="310" r="2.5" fill="#D9B45A"/><circle cx="222" cy="310" r="2.5" fill="#D9B45A"/>
      <path d="M140 246 L234 366" stroke="#6B3F22" stroke-width="11" stroke-linecap="round"/>
      <path d="M146 256 L226 356" stroke="#8E5A32" stroke-width="3" stroke-dasharray="6 6"/>`,
    nuca: `
      <path d="M104 196 C96 140 124 96 180 94 C236 96 264 140 256 196 C248 170 236 154 222 148 L138 148 C124 154 112 170 104 196 Z" fill="#1E1612"/>
      ${[[106, 168], [254, 168], [110, 192], [250, 192]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="14" fill="#1E1612"/>`).join('')}`,
    cabeloFrontal: `
      ${CACHOS_DE_CIMA.map(([x, y, r]) => `<circle cx="${x}" cy="${y}" r="${r}" fill="#1E1612"/>`).join('')}
      <path d="M132 104 Q140 98 146 106 M172 88 Q180 82 188 90 M214 98 Q222 94 228 104" fill="none" stroke="#3E302A" stroke-width="3.5" stroke-linecap="round"/>`,
  },
};
