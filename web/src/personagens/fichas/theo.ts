import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

export const theo: FichaDePersonagem = {
  codigo: 'theo',
  nome: 'Theo',
  escala: 0.84,
  pele: { base: '#E7A26C', palpebra: '#D38F5B', orelha: '#DB955F', pescoco: '#D08A57', nariz: '#C27F4C', bochecha: '#EE8B70', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#2A2230', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 21, manga: '#2F8A6E' },
  camadas: {
    pernas: `
      <path d="M116 346 L244 346 L246 424 L184 424 L180 380 L176 424 L114 424 Z" fill="#E3A93A"/>
      <rect x="128" y="422" width="36" height="70" fill="#E7A26C"/><rect x="196" y="422" width="36" height="70" fill="#E7A26C"/>
      <rect x="126" y="484" width="40" height="34" fill="#FFFFFF"/><rect x="194" y="484" width="40" height="34" fill="#FFFFFF"/>
      <rect x="126" y="490" width="40" height="4" fill="#2F8A6E"/><rect x="194" y="490" width="40" height="4" fill="#2F8A6E"/>
      <rect x="126" y="498" width="40" height="4" fill="#2F8A6E"/><rect x="194" y="498" width="40" height="4" fill="#2F8A6E"/>
      ${sapatos('#3F6FD1')}`,
    tronco: `
      <path d="M118 266 C118 252 136 244 158 242 L202 242 C224 244 242 252 242 266 L244 352 L116 352 Z" fill="#FFFFFF"/>
      <path d="M160 243 Q180 260 200 243" fill="none" stroke="#2F8A6E" stroke-width="6" stroke-linecap="round"/>
      <circle cx="180" cy="294" r="12" fill="#F0A04B"/>
      <ellipse cx="180" cy="294" rx="22" ry="6" fill="none" stroke="#4F7FCF" stroke-width="3" transform="rotate(-15 180 294)"/>`,
    nuca: `<path d="M106 176 C98 120 128 88 180 88 C232 88 262 120 254 176 Z" fill="#2A2230"/>`,
    cabeloFrontal: `<path d="M106 150 C98 106 124 76 158 72 L150 56 L172 66 L180 50 L192 66 L214 58 L208 76 C240 84 262 112 254 152 C248 134 236 122 220 118 L226 134 C210 126 196 120 184 122 L188 136 C170 128 150 128 136 132 L140 120 C124 126 112 136 106 150 Z" fill="#2A2230"/>`,
  },
};
