import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

export const lia: FichaDePersonagem = {
  codigo: 'lia',
  nome: 'Lia',
  pele: { base: '#F3C29C', palpebra: '#E8AF86', orelha: '#EDB48C', pescoco: '#E3A982', nariz: '#D9946E', bochecha: '#F29A8A', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#3B2219', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#F3B947' },
  camadas: {
    pernas: `
      <rect x="112" y="346" width="136" height="12" fill="#4F76BB"/>
      <path d="M112 352 L248 352 L250 508 L184 508 L180 384 L176 508 L110 508 Z" fill="#5B83C9"/>
      <rect x="108" y="498" width="70" height="20" rx="4" fill="#7FA3DE"/><rect x="182" y="498" width="70" height="20" rx="4" fill="#7FA3DE"/>
      <rect x="126" y="516" width="40" height="12" fill="#FFFFFF"/><rect x="194" y="516" width="40" height="12" fill="#FFFFFF"/>
      ${sapatos('#F07C9B')}`,
    costas: `
      <rect x="82" y="298" width="12" height="42" rx="5" fill="#E9A6C4" transform="rotate(-12 88 320)"/>
      <rect x="97" y="292" width="12" height="46" rx="5" fill="#9DB7E6" transform="rotate(-5 103 316)"/>
      <rect x="70" y="326" width="68" height="78" rx="10" fill="#F6F0E4"/>
      <rect x="84" y="352" width="26" height="22" rx="6" fill="#DCCDB9"/>`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L248 356 L112 356 Z" fill="#F3B947"/>
      <path d="M162 242 Q180 260 198 242 Z" fill="#E3A982"/>
      <path d="M150 304 L166 276 L182 304 Z" fill="#F28AA0"/>
      <circle cx="202" cy="282" r="7" fill="#6E95D6"/><circle cx="216" cy="292" r="4" fill="#6E95D6"/>
      <path d="M196 306 L205 297 L214 306 L205 315 Z" fill="#4FA59A"/>`,
    frenteDoTronco: `
      <path d="M122 252 C110 278 100 304 94 330" fill="none" stroke="#EFE6D6" stroke-width="6" stroke-linecap="round"/>
      <path d="M134 256 C132 284 130 308 128 330" fill="none" stroke="#EFE6D6" stroke-width="6" stroke-linecap="round"/>`,
    nuca: `
      <circle cx="180" cy="74" r="27" fill="#4A2C21"/>
      <path d="M196 56 Q216 46 210 70" fill="none" stroke="#4A2C21" stroke-width="3" stroke-linecap="round"/>
      <path d="M94 232 C82 150 110 88 180 88 C250 88 278 150 266 232 C258 246 240 246 234 236 L126 236 C120 246 102 246 94 232 Z" fill="#4A2C21"/>`,
    brincos: '<circle cx="112" cy="199" r="6" fill="#FDFBF6"/><circle cx="248" cy="199" r="6" fill="#FDFBF6"/>',
    cabeloFrontal: '<path d="M110 160 C104 116 138 94 182 94 C228 94 258 120 252 162 C244 140 226 124 204 118 C192 127 168 131 140 129 C126 133 116 145 110 160 Z" fill="#4A2C21"/>',
  },
};
