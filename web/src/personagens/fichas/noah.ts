import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/** As folhas da planta que vai na mochila, por cima do ombro: [cx, cy, rx, ry, rotação, cor]. */
const FOLHAS: [number, number, number, number, number, string][] = [
  [108, 214, 16, 9, -15, '#6BB55C'],
  [94, 197, 20, 11, -32, '#5AA34E'],
  [86, 176, 18, 10, -58, '#4C9444'],
  [112, 186, 13, 8, -80, '#6BB55C'],
];

/** As linhas do xadrez da camisa, no painel esquerdo (o direito é o espelho, x → 360 − x). */
const XADREZ_HORIZONTAL: [number, number, number][] = [[115, 159, 290], [113, 161, 322], [111, 163, 352]];
const XADREZ_VERTICAL = [130, 146];

const espelho = (x: number) => 360 - x;

const xadrez = [
  ...XADREZ_HORIZONTAL.flatMap(([de, ate, y]) => [`M${de} ${y} L${ate} ${y}`, `M${espelho(ate)} ${y} L${espelho(de)} ${y}`]),
].join(' ');
const xadrezVertical = XADREZ_VERTICAL.flatMap(x => [`M${x} 248 L${x} 360`, `M${espelho(x)} 248 L${espelho(x)} 360`]).join(' ');

/**
 * Noah, o outro protagonista (entrega 20, ADR 021): designer de 24 anos, recém-chegado à Maple Street como a Lia.
 * Camisa de flanela xadrez cor de tijolo, aberta e de mangas compridas, sobre camiseta clara com uma casinha
 * desenhada; o "acessório de mudança" é a mochila azul-grafite — as alças no peito, uma planta saindo por cima do
 * ombro e o chaveiro da casa nova (chave e etiqueta em forma de casa) pendurado na alça. Cabelo preto com um topete
 * ondulado, sobrancelhas marcadas, sorriso de canto na expressão neutra, jeans grafite com a barra dobrada, meias
 * claras e tênis verde-oliva.
 */
export const noah: FichaDePersonagem = {
  codigo: 'noah',
  nome: 'Noah',
  pele: { base: '#D39A70', palpebra: '#C48A62', orelha: '#CC9268', pescoco: '#C28862', nariz: '#B57A55', bochecha: '#E08A70', opacidadeDaBochecha: 0.32 },
  sobrancelha: { cor: '#1C1719', espessura: 7 },
  bracos: { ombros: [114, 246], largura: 23, manga: '#C0453B', mangaLonga: true, punho: '#8E2F29' },
  expressoesProprias: { neutra: { boca: 'sorrisoTorto' } },
  camadas: {
    pernas: `
      <path d="M114 354 L246 354 L246 512 L184 512 L180 392 L176 512 L114 512 Z" fill="#33363F"/>
      <path d="M134 430 L152 434 M208 446 L226 442" stroke="#454955" stroke-width="3" stroke-linecap="round"/>
      <rect x="112" y="498" width="66" height="14" rx="3" fill="#4A4E5A"/><rect x="182" y="498" width="66" height="14" rx="3" fill="#4A4E5A"/>
      <rect x="128" y="512" width="38" height="16" fill="#F2EBDD"/><rect x="194" y="512" width="38" height="16" fill="#F2EBDD"/>
      ${sapatos('#7C8A3A', '#F4EFE4')}
      ${CADARCOS}`,
    costas: `
      <rect x="120" y="228" width="120" height="130" rx="26" fill="#2E3A4A"/>
      <path d="M140 232 Q180 220 220 232" fill="none" stroke="#3E4C60" stroke-width="5" stroke-linecap="round"/>
      <path d="M134 240 C128 222 118 208 104 200 M130 238 C124 214 110 194 92 184 M136 238 C134 220 124 200 114 186" fill="none" stroke="#3F7A3A" stroke-width="4" stroke-linecap="round"/>
      ${FOLHAS.map(([cx, cy, rx, ry, rotacao, cor]) => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="${cor}" transform="rotate(${rotacao} ${cx} ${cy})"/>`).join('')}
      <path d="M84 206 L104 192 M78 186 L94 168" stroke="#8CCB7E" stroke-width="2" stroke-linecap="round"/>`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 360 L112 360 Z" fill="#F4F1EA"/>
      <path d="M162 243 Q180 258 198 243" fill="none" stroke="#DCD5C8" stroke-width="5" stroke-linecap="round"/>
      <path d="M168 302 L180 291 L192 302 L192 318 L168 318 Z" fill="none" stroke="#2F4F7F" stroke-width="3" stroke-linejoin="round"/>
      <rect x="177" y="308" width="6" height="10" fill="#2F4F7F"/>`,
    frenteDoTronco: `
      <path d="M116 262 C118 250 136 244 156 242 L164 362 L110 364 Z" fill="#C0453B"/>
      <path d="M244 262 C242 250 224 244 204 242 L196 362 L250 364 Z" fill="#C0453B"/>
      <path d="${xadrez}" stroke="#8E2F29" stroke-width="5" opacity=".7"/>
      <path d="${xadrezVertical}" stroke="#8E2F29" stroke-width="4" opacity=".5"/>
      <path d="M156 242 L148 258 L162 268 Z M204 242 L212 258 L198 268 Z" fill="#A33A32"/>
      <path d="M134 248 C138 282 140 320 138 358" fill="none" stroke="#2E3A4A" stroke-width="12" stroke-linecap="round"/>
      <path d="M226 248 C222 282 220 320 222 358" fill="none" stroke="#2E3A4A" stroke-width="12" stroke-linecap="round"/>
      <rect x="130" y="300" width="16" height="9" rx="2" fill="#9AA3B0"/><rect x="214" y="300" width="16" height="9" rx="2" fill="#9AA3B0"/>
      <circle cx="221" cy="320" r="6" fill="none" stroke="#C9A24A" stroke-width="3"/>
      <g transform="rotate(14 221 326)">
        <circle cx="224" cy="331" r="5" fill="#D9B45A"/><rect x="222" y="334" width="4" height="15" fill="#D9B45A"/><rect x="226" y="343" width="4" height="3" fill="#D9B45A"/>
      </g>
      <path d="M204 330 L212 322 L220 330 L220 342 L204 342 Z" fill="#E8B33A" stroke="#7A5A10" stroke-width="1.5" stroke-linejoin="round"/>`,
    nuca: '<path d="M108 178 C100 122 130 90 180 90 C230 90 260 122 252 178 C246 156 236 144 222 140 L138 140 C124 144 114 156 108 178 Z" fill="#1C1719"/>',
    cabeloFrontal: `
      <path d="M110 158 C102 110 134 82 178 80 C206 78 236 88 250 112 C258 126 256 146 252 160 C246 140 236 128 224 122 C214 132 196 136 176 132 C164 140 146 142 132 138 C122 144 114 150 110 158 Z" fill="#1C1719"/>
      <path d="M176 90 C152 94 140 112 146 130 C152 114 164 106 182 104 Z" fill="#2B2428"/>
      <path d="M150 98 C170 88 204 88 228 100" fill="none" stroke="#3A3236" stroke-width="4" stroke-linecap="round"/>`,
  },
};
