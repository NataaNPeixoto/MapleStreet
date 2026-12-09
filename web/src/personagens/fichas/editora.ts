import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Nora, a editora da Heights Gazette (figurante do B2): cardigã azul-marinho de mangas compridas sobre blusa branca,
 * crachá de imprensa vermelho no cordão, lápis atrás da orelha, óculos de leitura vermelhos e chanel curto grisalho
 * com uma mecha branca na frente; calça de alfaiataria cinza e mocassins.
 */
export const editora: FichaDePersonagem = {
  codigo: 'editora',
  nome: 'Nora',
  pele: { base: '#B98462', palpebra: '#A97455', orelha: '#B07B5A', pescoco: '#A4704F', nariz: '#98664A', bochecha: '#CF7E68', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#6E6A66', espessura: 6 },
  bracos: { ombros: [114, 246], largura: 23, manga: '#2B3F63', mangaLonga: true, punho: '#22334F' },
  camadas: {
    pernas: `
      <path d="M116 354 L244 354 L244 520 L184 520 L180 394 L176 520 L116 520 Z" fill="#6B6E74"/>
      <path d="M146 400 L146 518 M214 400 L214 518" stroke="#5A5D63" stroke-width="2.5"/>
      ${sapatos('#5A2E22', '#3A1E16')}`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 362 L112 362 Z" fill="#2B3F63"/>
      <path d="M158 242 L202 242 L194 306 L180 318 L166 306 Z" fill="#F7F4EE"/>
      <path d="M166 244 L180 262 L194 244" fill="none" stroke="#DCD6CA" stroke-width="3"/>`,
    frenteDoTronco: `
      <path d="M158 242 L166 306 L180 318 M202 242 L194 306 L180 318" fill="none" stroke="#223250" stroke-width="3"/>
      <path d="M180 318 L180 362" stroke="#223250" stroke-width="3"/>
      <circle cx="173" cy="330" r="3.5" fill="#E7DCC6"/><circle cx="173" cy="348" r="3.5" fill="#E7DCC6"/>
      <path d="M118 354 L176 354 M184 354 L242 354" stroke="#223250" stroke-width="4" stroke-dasharray="3 3"/>
      <path d="M162 246 C170 282 178 296 188 304 M198 246 C196 276 192 292 188 304" fill="none" stroke="#C8322E" stroke-width="3.5"/>
      <rect x="176" y="302" width="26" height="34" rx="3" fill="#FFFFFF" stroke="#C8322E" stroke-width="2.5"/>
      <rect x="176" y="302" width="26" height="9" rx="2" fill="#C8322E"/>
      <path d="M181 320 L197 320 M181 327 L193 327" stroke="#6E6A66" stroke-width="2.5" stroke-linecap="round"/>
      <rect x="216" y="276" width="4" height="26" rx="1.5" fill="#2E2E3A" transform="rotate(-8 218 289)"/><rect x="224" y="278" width="4" height="22" rx="1.5" fill="#E8B53A" transform="rotate(6 226 289)"/>`,
    nuca: '<path d="M100 214 C90 146 118 92 180 92 C242 92 270 146 260 214 C252 226 238 224 234 212 L126 212 C122 224 108 226 100 214 Z" fill="#7C7672"/>',
    brincos: '<circle cx="112" cy="200" r="4.5" fill="#C8322E"/><circle cx="248" cy="200" r="4.5" fill="#C8322E"/>',
    cabeloFrontal: `
      <path d="M106 168 C100 114 136 90 180 90 C226 90 260 114 254 166 C246 142 230 126 208 120 C184 116 160 120 140 132 C124 140 112 152 106 168 Z" fill="#7C7672"/>
      <path d="M136 120 C150 104 170 98 190 100 C176 106 162 118 152 134 Z" fill="#E9E6E0"/>
      <path d="M196 100 C218 102 238 112 246 128 M206 112 C224 116 238 126 244 138" fill="none" stroke="#9A948E" stroke-width="4" stroke-linecap="round"/>
      <path d="M246 150 L262 118" stroke="#E8B53A" stroke-width="6" stroke-linecap="round"/><path d="M262 118 L266 110" stroke="#2E2E3A" stroke-width="4" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".1" stroke="#B3262A" stroke-width="4.5">
        <path d="M132 168 L170 168 L168 184 Q166 192 156 192 L144 192 Q134 192 133 182 Z"/>
        <path d="M228 168 L190 168 L192 184 Q194 192 204 192 L216 192 Q226 192 227 182 Z"/>
      </g>
      <path d="M170 172 Q180 166 190 172" fill="none" stroke="#B3262A" stroke-width="4" stroke-linecap="round"/>
      <path d="M132 170 L114 166 M228 170 L246 166" stroke="#B3262A" stroke-width="4" stroke-linecap="round"/>`,
  },
};
