import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/** Os cachos curtos e grisalhos da Mrs. Kim: [x, y] (raio 15). */
const CACHOS: [number, number][] = [
  [112, 150], [118, 126], [134, 106], [156, 94], [180, 90], [204, 94], [226, 106], [242, 126], [248, 150],
];

/**
 * Mrs. Kim, moradora antiga da Maple Heights (B2): cardigã verde-azulado de mangas compridas sobre blusa creme, colar
 * de pérolas, broche dourado, óculos gatinho vinho presos numa correntinha, cabelo curto grisalho e cacheado, calça
 * ameixa e sapatos de salto baixo.
 */
export const moradora: FichaDePersonagem = {
  codigo: 'moradora',
  nome: 'Mrs. Kim',
  pele: { base: '#E2BC97', palpebra: '#D4AC86', orelha: '#DBB48F', pescoco: '#CFA884', nariz: '#C49C78', bochecha: '#EC9A88', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#8A8580', espessura: 5 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#2E7D7A', mangaLonga: true, punho: '#256866' },
  camadas: {
    pernas: `
      <path d="M116 354 L244 354 L244 520 L184 520 L180 394 L176 520 L116 520 Z" fill="#5C4E6E"/>
      <path d="M148 400 L148 518 M212 400 L212 518" stroke="#4E4260" stroke-width="2.5"/>
      ${sapatos('#3A2E3A', '#221A22')}`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L246 362 L114 362 Z" fill="#F3EDE2"/>
      <path d="M160 242 Q180 252 200 242 L196 252 Q180 262 164 252 Z" fill="#E6DCCB"/>`,
    frenteDoTronco: `
      <path d="M118 264 C120 250 138 244 156 242 L168 300 L166 370 L114 370 Z" fill="#2E7D7A"/>
      <path d="M242 264 C240 250 222 244 204 242 L192 300 L194 370 L246 370 Z" fill="#2E7D7A"/>
      ${[310, 332, 354].map(y => `<circle cx="162" cy="${y}" r="3.5" fill="#E6DCCB"/>`).join('')}
      <path d="M118 362 L166 362 M194 362 L246 362" stroke="#256866" stroke-width="6"/>
      ${[[158, 250], [164, 258], [172, 263], [180, 265], [188, 263], [196, 258], [202, 250]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="4" fill="#FBF6EC" stroke="#E2D6C2" stroke-width="1"/>`).join('')}
      <circle cx="218" cy="286" r="7" fill="#E2B64C" stroke="#A8822E" stroke-width="2"/><circle cx="218" cy="286" r="2.5" fill="#B3262A"/>`,
    nuca: `
      <path d="M104 200 C98 140 126 100 180 98 C234 100 262 140 256 200 C250 176 238 160 224 154 L136 154 C122 160 110 176 104 200 Z" fill="#B9B6B2"/>
      <circle cx="108" cy="178" r="15" fill="#B9B6B2"/><circle cx="252" cy="178" r="15" fill="#B9B6B2"/>`,
    cabeloFrontal: `
      ${CACHOS.map(([x, y]) => `<circle cx="${x}" cy="${y}" r="15" fill="#C9C6C2"/>`).join('')}
      <path d="M128 112 Q136 104 144 112 M172 92 Q180 86 188 94 M216 104 Q224 98 232 108" fill="none" stroke="#E4E2DE" stroke-width="3.5" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".1" stroke="#8E2B3A" stroke-width="4">
        <path d="M128 164 L172 168 L168 184 Q164 192 154 192 L144 192 Q132 190 130 180 Z"/>
        <path d="M232 164 L188 168 L192 184 Q196 192 206 192 L216 192 Q228 190 230 180 Z"/>
      </g>
      <path d="M172 172 Q180 166 188 172" fill="none" stroke="#8E2B3A" stroke-width="4" stroke-linecap="round"/>
      <path d="M128 166 L114 160 M232 166 L246 160" stroke="#8E2B3A" stroke-width="4" stroke-linecap="round"/>
      <path d="M114 162 C104 196 110 224 132 246 M246 162 C256 196 250 224 228 246" fill="none" stroke="#D9B45A" stroke-width="2" stroke-dasharray="3 3"/>`,
  },
};
