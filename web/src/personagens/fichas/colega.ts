import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/** Maya, a colega de trabalho da Lia (figurante): cabelo cacheado volumoso, blusa mostarda e brincos de argola. */
export const colega: FichaDePersonagem = {
  codigo: 'colega',
  nome: 'Maya',
  pele: { base: '#B5784F', palpebra: '#A2663F', orelha: '#AA6E46', pescoco: '#9C6340', nariz: '#8F5A38', bochecha: '#D06E5A', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#2B1B14', espessura: 6 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#D29A2C' },
  camadas: {
    pernas: `
      <path d="M114 352 L246 352 L248 512 L184 512 L180 390 L176 512 L112 512 Z" fill="#3B4256"/>
      <rect x="128" y="510" width="38" height="18" fill="#9C6340"/><rect x="194" y="510" width="38" height="18" fill="#9C6340"/>
      ${sapatos('#E2654F')}
      ${CADARCOS}`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L248 356 L112 356 Z" fill="#D29A2C"/>
      <path d="M160 242 L180 270 L200 242 Z" fill="#9C6340"/>
      <path d="M160 242 L180 270 L200 242" fill="none" stroke="#B98420" stroke-width="4" stroke-linejoin="round"/>
      <rect x="112" y="346" width="136" height="10" rx="3" fill="#B98420"/>`,
    frenteDoTronco: `
      <path d="M152 246 C156 282 170 300 196 312 M208 246 C206 282 204 296 200 310" fill="none" stroke="#4E78C9" stroke-width="4" stroke-linecap="round"/>
      <rect x="186" y="310" width="26" height="34" rx="4" fill="#FFFFFF" stroke="#4E78C9" stroke-width="3"/>
      <rect x="192" y="318" width="14" height="10" rx="2" fill="#9DB7E6"/><path d="M192 334 L206 334" stroke="#C7CCD6" stroke-width="2.5" stroke-linecap="round"/>`,
    nuca: `
      <g fill="#2B1B14">
        <circle cx="180" cy="90" r="46"/><circle cx="140" cy="84" r="34"/><circle cx="220" cy="84" r="34"/>
        <circle cx="114" cy="116" r="38"/><circle cx="246" cy="116" r="38"/>
        <circle cx="96" cy="160" r="38"/><circle cx="264" cy="160" r="38"/>
        <circle cx="98" cy="208" r="34"/><circle cx="262" cy="208" r="34"/>
        <circle cx="112" cy="240" r="24"/><circle cx="248" cy="240" r="24"/>
      </g>
      <g fill="none" stroke="#4A3226" stroke-width="3" stroke-linecap="round">
        <path d="M84 150 q8 -8 14 0"/><path d="M262 150 q8 -8 14 0"/><path d="M90 200 q8 -8 14 0"/><path d="M256 202 q8 -8 14 0"/>
        <path d="M130 70 q8 -8 14 0"/><path d="M206 66 q8 -8 14 0"/>
      </g>`,
    brincos: '<circle cx="112" cy="204" r="9" fill="none" stroke="#E8B53A" stroke-width="3.5"/><circle cx="248" cy="204" r="9" fill="none" stroke="#E8B53A" stroke-width="3.5"/>',
    cabeloFrontal: `
      <path d="M108 160 C100 108 136 84 180 84 C224 84 260 108 252 160 C250 146 242 136 232 134 C230 122 220 116 210 120 C204 108 190 106 182 116 C172 106 158 108 152 120 C140 116 130 122 128 134 C118 136 110 146 108 160 Z" fill="#2B1B14"/>
      <g fill="none" stroke="#4A3226" stroke-width="3" stroke-linecap="round"><path d="M150 98 q8 -8 14 0"/><path d="M190 96 q8 -8 14 0"/></g>`,
  },
};
