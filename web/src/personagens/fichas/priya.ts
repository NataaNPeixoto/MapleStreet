import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

export const priya: FichaDePersonagem = {
  codigo: 'priya',
  nome: 'Priya',
  pele: { base: '#C98A55', palpebra: '#B57846', orelha: '#BE7F4B', pescoco: '#B07343', nariz: '#A86C3E', bochecha: '#D9785F', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#1E1A22', espessura: 6 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#E7E3DB', mangaLonga: true, punho: '#D3CCC0' },
  camadas: {
    pernas: `
      <path d="M116 352 L244 352 L244 522 L184 522 L180 392 L176 522 L116 522 Z" fill="#3E9E8E"/>
      ${sapatos('#B9A6E0')}`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L246 356 L114 356 Z" fill="#3E9E8E"/>
      <path d="M166 242 L180 268 L194 242 Z" fill="#B07343"/>`,
    frenteDoTronco: `
      <path d="M114 266 C114 252 132 244 156 242 L170 252 L164 412 L106 412 Z" fill="#F7F6F2"/>
      <path d="M246 266 C246 252 228 244 204 242 L190 252 L196 412 L254 412 Z" fill="#F7F6F2"/>
      <path d="M156 242 L170 252 L160 290 M204 242 L190 252 L200 290" fill="none" stroke="#E2DED6" stroke-width="3"/>
      <rect x="210" y="372" width="30" height="22" rx="3" fill="none" stroke="#E2DED6" stroke-width="3"/>
      <path d="M156 248 C150 292 160 320 170 324 M204 248 C210 292 200 320 190 324 M170 324 Q180 332 190 324" fill="none" stroke="#2E2E3A" stroke-width="4" stroke-linecap="round"/>
      <circle cx="180" cy="336" r="7" fill="#9AA3AE" stroke="#2E2E3A" stroke-width="3"/>`,
    nuca: `
      <circle cx="180" cy="70" r="26" fill="#1E1A22"/>
      <path d="M108 178 C98 120 126 88 180 88 C234 88 262 120 252 178 C246 152 234 136 220 130 L140 130 C126 136 114 152 108 178 Z" fill="#1E1A22"/>`,
    brincos: '<circle cx="112" cy="196" r="4" fill="#E8C25A"/><circle cx="248" cy="196" r="4" fill="#E8C25A"/>',
    cabeloFrontal: '<path d="M110 160 C104 114 136 92 178 92 C222 92 256 114 250 158 C242 136 224 120 196 114 C180 116 168 124 154 128 C136 132 118 144 110 160 Z" fill="#1E1A22"/>',
  },
};
