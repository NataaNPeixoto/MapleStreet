import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Sam, o repórter estagiário da Heights Gazette (B2): moletom verde-limão com capuz e bolso canguru, crachá de imprensa
 * no cordão laranja, bloquinho de anotações no bolso, cabelo castanho-claro bagunçado, sardas, jeans escuro e tênis
 * brancos.
 */
export const estagiario: FichaDePersonagem = {
  codigo: 'estagiario',
  nome: 'Sam',
  pele: { base: '#F0CBAA', palpebra: '#E3B996', orelha: '#EAC2A0', pescoco: '#E0B492', nariz: '#D4A584', bochecha: '#F08F80', opacidadeDaBochecha: 0.55 },
  sobrancelha: { cor: '#7A5A30', espessura: 6 },
  bracos: { ombros: [114, 246], largura: 23, manga: '#8DB04A', mangaLonga: true, punho: '#7C9C40' },
  camadas: {
    pernas: `
      <path d="M116 354 L244 354 L244 520 L184 520 L180 392 L176 520 L116 520 Z" fill="#3B4E6E"/>
      <path d="M116 508 L176 508 M184 508 L244 508" stroke="#4E6284" stroke-width="5"/>
      ${sapatos('#F4F4F0', '#C9C9C0')}
      <path d="M140 532 L152 530 M144 538 L156 536 M208 530 L220 532 M204 536 L216 538" stroke="#F08A3A" stroke-width="2" stroke-linecap="round"/>`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 362 L112 362 Z" fill="#8DB04A"/>
      <path d="M144 236 Q180 266 216 236 L212 250 Q180 276 148 250 Z" fill="#7C9C40"/>
      <path d="M140 316 L220 316 L230 356 L130 356 Z" fill="#7C9C40"/>
      <path d="M112 352 L248 352" stroke="#7C9C40" stroke-width="10"/>`,
    frenteDoTronco: `
      <path d="M166 256 L164 290 M194 256 L196 290" stroke="#F4F4F0" stroke-width="3" stroke-linecap="round"/>
      <path d="M156 248 C162 278 170 292 178 300 M204 248 C200 276 194 292 186 300" fill="none" stroke="#F08A3A" stroke-width="3.5"/>
      <rect x="168" y="298" width="26" height="22" rx="3" fill="#FFFFFF" stroke="#2E2E3A" stroke-width="2"/>
      <rect x="168" y="298" width="26" height="7" rx="2" fill="#2E2E3A"/>
      <path d="M173 311 L189 311" stroke="#F08A3A" stroke-width="3" stroke-linecap="round"/>
      <rect x="196" y="322" width="22" height="28" rx="2" fill="#F7E9B8" transform="rotate(8 207 336)"/>
      <path d="M200 330 L214 332 M199 337 L213 339" stroke="#B8A26A" stroke-width="2" transform="rotate(8 207 336)"/>`,
    nuca: '<path d="M106 176 C100 124 128 94 180 94 C232 94 260 124 254 176 C248 154 236 142 222 138 L138 138 C124 142 112 154 106 176 Z" fill="#8A6A3A"/>',
    sobRosto: `
      ${[[132, 194], [140, 202], [128, 204], [146, 196], [214, 196], [222, 204], [230, 194], [218, 206]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="2.2" fill="#C88A5E" opacity=".7"/>`).join('')}`,
    cabeloFrontal: `
      <path d="M108 160 C102 112 136 88 180 88 C224 88 258 112 252 160 C246 146 238 136 228 130 L222 144 L208 126 L198 140 L184 122 L172 138 L160 124 L150 140 L138 128 L130 142 C120 144 112 150 108 160 Z" fill="#8A6A3A"/>
      <path d="M150 96 L142 80 L162 90 Z M188 90 L196 74 L204 94 Z" fill="#8A6A3A"/>
      <path d="M140 108 C160 98 196 98 220 108" fill="none" stroke="#A8864E" stroke-width="3.5" stroke-linecap="round"/>`,
  },
};
