import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/** Ben, o garçom do restaurante (figurante): camisa branca, colete e gravata-borboleta pretos. */
export const garcom: FichaDePersonagem = {
  codigo: 'garcom',
  nome: 'Ben',
  pele: { base: '#9A6243', palpebra: '#875336', orelha: '#8E5A3C', pescoco: '#80502F', nariz: '#744828', bochecha: '#B5604F', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#1B1412', espessura: 7 },
  bracos: { ombros: [112, 248], largura: 23, manga: '#FAFAF6', mangaLonga: true, punho: '#E4E4DD' },
  camadas: {
    pernas: `
      <path d="M112 356 L248 356 L248 522 L184 522 L180 392 L176 522 L112 522 Z" fill="#26262C"/>
      ${sapatos('#1A1A1E', '#55555C')}`,
    tronco: `
      <path d="M108 266 C108 250 130 240 156 238 L204 238 C230 240 252 250 252 266 L254 362 L106 362 Z" fill="#FAFAF6"/>`,
    frenteDoTronco: `
      <path d="M118 258 Q138 246 158 244 L176 302 L176 370 L142 380 L110 368 L112 292 Z" fill="#26262C"/>
      <path d="M242 258 Q222 246 202 244 L184 302 L184 370 L218 380 L250 368 L248 292 Z" fill="#26262C"/>
      <circle cx="170" cy="318" r="3.5" fill="#8A8A94"/><circle cx="170" cy="338" r="3.5" fill="#8A8A94"/><circle cx="170" cy="358" r="3.5" fill="#8A8A94"/>
      <path d="M208 322 L232 322" stroke="#3A3A42" stroke-width="3" stroke-linecap="round"/>
      <path d="M162 238 L180 252 L168 262 Z M198 238 L180 252 L192 262 Z" fill="#FFFFFF" stroke="#DCDCD4" stroke-width="2" stroke-linejoin="round"/>
      <path d="M180 252 L160 242 L160 262 Z M180 252 L200 242 L200 262 Z" fill="#1C1C22"/>
      <rect x="174" y="246" width="12" height="12" rx="3" fill="#3A3A44"/>`,
    nuca: `<rect x="106" y="136" width="12" height="36" rx="5" fill="#1B1412"/><rect x="242" y="136" width="12" height="36" rx="5" fill="#1B1412"/>`,
    cabeloFrontal: `
      <path d="M108 150 C102 100 138 80 180 80 C222 80 258 100 252 150 C246 130 232 118 214 114 C196 110 164 110 146 114 C128 118 114 130 108 150 Z" fill="#1B1412"/>
      <path d="M150 96 C170 90 196 90 214 98" fill="none" stroke="#3A2C28" stroke-width="4" stroke-linecap="round"/>`,
  },
};
