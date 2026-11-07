import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

export const marcus: FichaDePersonagem = {
  codigo: 'marcus',
  nome: 'Marcus',
  pele: { base: '#E09A6A', palpebra: '#CC8758', orelha: '#D58F5E', pescoco: '#C9844F', nariz: '#BC7A4C', bochecha: '#EE8A70', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#4B3022', espessura: 8 },
  bracos: { ombros: [102, 258], largura: 27, manga: '#F4EBD6' },
  camadas: {
    pernas: `
      <path d="M110 366 L250 366 L248 512 L184 512 L180 400 L176 512 L112 512 Z" fill="#5A3B2A"/>
      ${sapatos('#2B2B2B')}
      ${CADARCOS}`,
    tronco: `
      <path d="M96 270 C96 248 126 238 156 236 L204 236 C234 238 264 248 264 270 L270 374 L90 374 Z" fill="#F4EBD6"/>
      <path d="M158 236 L172 256 L180 242 L188 256 L202 236 Z" fill="#E6D9BD"/>`,
    frenteDoTronco: `
      <path d="M140 262 L120 240 M220 262 L240 240" stroke="#5E8F4E" stroke-width="6" stroke-linecap="round"/>
      <path d="M140 262 L220 262 L224 332 L136 332 Z" fill="#5E8F4E"/>
      <path d="M112 330 L248 330 L252 456 L108 456 Z" fill="#5E8F4E"/>
      <rect x="150" y="382" width="60" height="40" rx="6" fill="#4F7E41"/>
      <circle cx="196" cy="296" r="11" fill="#C79A5B"/>
      <path d="M190 290 Q196 296 202 302" fill="none" stroke="#5E8F4E" stroke-width="2.5" stroke-linecap="round"/>`,
    rosto: `<ellipse cx="180" cy="174" rx="76" ry="74" fill="#E09A6A"/>`,
    nuca: `<rect x="102" y="134" width="12" height="40" rx="5" fill="#4B3022"/><rect x="246" y="134" width="12" height="40" rx="5" fill="#4B3022"/>`,
    cabeloFrontal: `
      <path d="M108 142 C104 96 140 78 182 80 C226 82 258 100 252 142 C244 124 228 116 212 114 L150 114 C132 118 116 128 108 142 Z" fill="#4B3022"/>
      <path d="M176 84 C168 64 190 54 199 66 C205 75 196 84 188 78" fill="none" stroke="#4B3022" stroke-width="8" stroke-linecap="round"/>`,
    sobreRosto: `<path d="M148 204 C154 192 172 192 180 199 C188 192 206 192 212 204 C216 213 206 217 196 211 C190 207 186 207 180 209 C174 207 170 207 164 211 C154 217 144 213 148 204 Z" fill="#4B3022"/>`,
  },
};
