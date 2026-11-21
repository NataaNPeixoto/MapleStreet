import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/** Mrs. Carter, a chefe da Lia (figurante): blazer azul-marinho, cabelo loiro-acinzentado em corte chanel e óculos. */
export const chefe: FichaDePersonagem = {
  codigo: 'chefe',
  nome: 'Mrs. Carter',
  pele: { base: '#F4CBB0', palpebra: '#E6B79A', orelha: '#EDBFA3', pescoco: '#E2AE92', nariz: '#D69C80', bochecha: '#EE9A92', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#9C845A', espessura: 6 },
  bracos: { ombros: [114, 246], largura: 24, manga: '#2A3A66', mangaLonga: true, punho: '#22305A' },
  camadas: {
    pernas: `
      <path d="M118 352 L242 352 L252 452 L108 452 Z" fill="#2A3A66"/>
      <rect x="134" y="448" width="30" height="82" fill="#E2AE92"/><rect x="196" y="448" width="30" height="82" fill="#E2AE92"/>
      ${sapatos('#7A2338', '#5A1A2A')}`,
    tronco: `
      <path d="M112 266 C112 250 132 242 156 240 L204 240 C228 242 248 250 248 266 L250 362 L110 362 Z" fill="#2A3A66"/>
      <path d="M156 240 L204 240 L196 300 L180 312 L164 300 Z" fill="#F5EFE6"/>`,
    frenteDoTronco: `
      <path d="M156 240 L144 252 L164 300 L180 312 Z" fill="#22305A"/>
      <path d="M204 240 L216 252 L196 300 L180 312 Z" fill="#22305A"/>
      <path d="M180 312 L180 376" stroke="#1C2850" stroke-width="3"/>
      <circle cx="186" cy="330" r="4" fill="#D8B45A"/><circle cx="186" cy="352" r="4" fill="#D8B45A"/>
      <path d="M118 360 L176 360 M184 360 L242 360" stroke="#1C2850" stroke-width="3" stroke-linecap="round"/>
      <path d="M216 290 L236 290" stroke="#1C2850" stroke-width="3" stroke-linecap="round"/>
      <path d="M166 252 Q180 268 194 252" fill="none" stroke="#B9A48C" stroke-width="4.5" stroke-dasharray="1 6" stroke-linecap="round"/>`,
    nuca: `<path d="M98 226 C86 150 112 92 180 92 C248 92 274 150 262 226 C252 238 234 236 230 222 L130 222 C126 236 108 238 98 226 Z" fill="#CDB27A"/>`,
    brincos: '<circle cx="112" cy="198" r="5" fill="#F3F0EA"/><circle cx="248" cy="198" r="5" fill="#F3F0EA"/>',
    cabeloFrontal: `
      <path d="M108 170 C100 116 136 92 180 92 C226 92 260 116 252 168 C242 142 226 126 204 120 C184 134 148 142 120 146 C114 154 110 162 108 170 Z" fill="#D8C08C"/>
      <path d="M150 104 C176 98 206 102 226 114 M132 124 C150 116 176 112 196 116" fill="none" stroke="#EAD9B0" stroke-width="4" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".1" stroke="#24365E" stroke-width="4">
        <path d="M130 162 Q130 156 138 156 L168 156 Q176 156 175 164 L172 182 Q170 190 160 190 L142 190 Q132 190 131 180 Z"/>
        <path d="M230 162 Q230 156 222 156 L192 156 Q184 156 185 164 L188 182 Q190 190 200 190 L218 190 Q228 190 229 180 Z"/>
      </g>
      <path d="M175 166 Q180 162 185 166" fill="none" stroke="#24365E" stroke-width="4" stroke-linecap="round"/>
      <path d="M130 164 L114 162 M230 164 L246 162" stroke="#24365E" stroke-width="4" stroke-linecap="round"/>`,
  },
};
