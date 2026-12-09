import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Zoe, a amiga cinéfila da Lia (B2): boina ameixa, gola alta preta de mangas compridas, broche de ingresso de cinema,
 * óculos escuros pendurados na gola, cabelo castanho-escuro comprido e ondulado, calça de veludo mostarda e botinhas.
 */
export const cinefila: FichaDePersonagem = {
  codigo: 'cinefila',
  nome: 'Zoe',
  pele: { base: '#D4A684', palpebra: '#C69676', orelha: '#CD9E7D', pescoco: '#C29274', nariz: '#B6886A', bochecha: '#E58A78', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#3A2418', espessura: 6 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#2B2630', mangaLonga: true, punho: '#221E27' },
  camadas: {
    pernas: `
      <path d="M116 354 L244 354 L248 520 L184 520 L180 394 L176 520 L112 520 Z" fill="#C68B2E"/>
      ${[132, 148, 164, 196, 212, 228].map(x => `<path d="M${x} 400 L${x} 516" stroke="#B07A26" stroke-width="2.5"/>`).join('')}
      <path d="M118 500 L176 500 L178 534 L116 534 Z M184 500 L242 500 L244 534 L182 534 Z" fill="#3A2418"/>
      ${sapatos('#3A2418', '#22140C')}`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L246 360 L114 360 Z" fill="#2B2630"/>`,
    frenteDoTronco: `
      <rect x="158" y="226" width="44" height="26" rx="9" fill="#2B2630"/>
      <path d="M162 236 L198 236 M162 244 L198 244" stroke="#3A3440" stroke-width="2.5"/>
      <g transform="rotate(-12 140 296)">
        <rect x="124" y="286" width="34" height="20" rx="2" fill="#F08A3A"/>
        <circle cx="124" cy="296" r="4" fill="#2B2630"/><circle cx="158" cy="296" r="4" fill="#2B2630"/>
        <path d="M134 292 L148 292 M134 300 L144 300" stroke="#FFF3DA" stroke-width="2.5" stroke-linecap="round"/>
      </g>
      <g fill="#1A1A1E" stroke="#C9A24A" stroke-width="2">
        <ellipse cx="170" cy="262" rx="11" ry="8"/><ellipse cx="194" cy="262" rx="11" ry="8"/>
      </g>
      <path d="M181 260 L183 260" stroke="#C9A24A" stroke-width="3"/>`,
    nuca: `
      <path d="M96 252 C76 180 96 96 180 92 C264 96 284 180 264 252 C256 264 242 260 238 246 L122 246 C118 260 104 264 96 252 Z" fill="#4A2C1E"/>
      <path d="M98 214 C90 228 94 244 104 252 M262 214 C270 228 266 244 256 252" fill="none" stroke="#5E3A28" stroke-width="5" stroke-linecap="round"/>`,
    cabeloFrontal: `
      <path d="M108 170 C104 134 122 112 148 108 C134 126 124 148 118 178 Z M252 170 C256 134 238 112 212 108 C226 126 236 148 242 178 Z" fill="#4A2C1E"/>
      <path d="M118 116 C130 104 150 100 168 104 C150 112 138 122 128 134 Z" fill="#4A2C1E"/>
      <ellipse cx="174" cy="100" rx="80" ry="22" fill="#6B2D5C" transform="rotate(-8 174 100)"/>
      <ellipse cx="174" cy="96" rx="66" ry="12" fill="#7E3A6E" transform="rotate(-8 174 96)"/>
      <rect x="168" y="70" width="8" height="12" rx="3" fill="#6B2D5C"/>`,
  },
};
