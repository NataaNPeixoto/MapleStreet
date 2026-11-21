import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/** Mr. Lee, o farmacêutico (figurante): jaleco branco sobre camisa azul, óculos e cabelo grisalho. */
export const farmaceutico: FichaDePersonagem = {
  codigo: 'farmaceutico',
  nome: 'Mr. Lee',
  pele: { base: '#EBC198', palpebra: '#DAAD84', orelha: '#E2B68C', pescoco: '#D6A87F', nariz: '#C99A72', bochecha: '#EE9C84', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#7E8086', espessura: 7 },
  bracos: { ombros: [112, 248], largura: 24, manga: '#F7F7F3', mangaLonga: true, punho: '#E2E2DA' },
  camadas: {
    pernas: `
      <path d="M114 356 L246 356 L246 522 L184 522 L180 392 L176 522 L114 522 Z" fill="#5C6470"/>
      ${sapatos('#5A3A28')}`,
    tronco: `
      <path d="M108 266 C108 250 130 240 156 238 L204 238 C230 240 252 250 252 266 L254 362 L106 362 Z" fill="#7FA6D6"/>
      <path d="M162 238 L180 256 L170 264 Z M198 238 L180 256 L190 264 Z" fill="#A9C4E6"/>
      <path d="M180 254 L172 262 L176 332 L180 340 L184 332 L188 262 Z" fill="#2F4A7A"/>`,
    frenteDoTronco: `
      <path d="M108 266 C108 252 128 242 152 240 L166 254 L160 424 L102 424 Z" fill="#F7F7F3"/>
      <path d="M252 266 C252 252 232 242 208 240 L194 254 L200 424 L258 424 Z" fill="#F7F7F3"/>
      <path d="M152 240 L166 254 L150 300 M208 240 L194 254 L210 300" fill="none" stroke="#DCDCD4" stroke-width="3" stroke-linejoin="round"/>
      <rect x="116" y="318" width="32" height="26" rx="3" fill="none" stroke="#DCDCD4" stroke-width="3"/>
      <path d="M124 320 L124 306 M132 320 L132 304" stroke="#3F6FB5" stroke-width="4" stroke-linecap="round"/>
      <path d="M140 320 L140 308" stroke="#D2504A" stroke-width="4" stroke-linecap="round"/>
      <rect x="208" y="292" width="34" height="14" rx="3" fill="#3FA06A"/>
      <path d="M212 299 L238 299" stroke="#FFFFFF" stroke-width="2" stroke-linecap="round"/>`,
    nuca: `<path d="M104 180 C96 130 124 94 180 94 C236 94 264 130 256 180 Z" fill="#A4A6AB"/>`,
    sobRosto: `<path d="M160 126 Q180 121 200 126 M166 134 Q180 130 194 134" fill="none" stroke="#DAAD84" stroke-width="2.5" stroke-linecap="round"/>`,
    cabeloFrontal: `
      <path d="M110 152 C104 110 134 90 180 90 C226 90 256 110 250 152 C244 132 230 120 216 116 C204 112 196 104 184 104 C170 108 158 112 146 114 C128 120 116 134 110 152 Z" fill="#B9BBC0"/>
      <path d="M142 102 C156 96 172 94 186 96 M196 98 C210 100 224 106 234 116" fill="none" stroke="#D6D8DC" stroke-width="4" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".1" stroke="#3A3F4A" stroke-width="4.5">
        <rect x="129" y="154" width="46" height="36" rx="11"/><rect x="185" y="154" width="46" height="36" rx="11"/>
      </g>
      <path d="M175 168 Q180 164 185 168" fill="none" stroke="#3A3F4A" stroke-width="4" stroke-linecap="round"/>
      <path d="M129 166 L114 162 M231 166 L246 162" stroke="#3A3F4A" stroke-width="4" stroke-linecap="round"/>`,
  },
};
