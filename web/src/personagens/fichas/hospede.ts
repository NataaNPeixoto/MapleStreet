import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Walter, o hóspede do Avenue Hotel (B1): engenheiro aposentado que já viajou o mundo todo. Chapéu-panamá de palha com
 * fita marrom, colete de viagem cáqui cheio de bolsos sobre camisa verde-água de manga curta, câmera antiga no peito,
 * laterais brancas, bigode branco aparado, calça marrom e botas de caminhada.
 */
export const hospede: FichaDePersonagem = {
  codigo: 'hospede',
  nome: 'Walter',
  pele: { base: '#E6B391', palpebra: '#D7A17E', orelha: '#DFAA88', pescoco: '#D29C7A', nariz: '#C69070', bochecha: '#EE8E7E', opacidadeDaBochecha: 0.5 },
  sobrancelha: { cor: '#ECEAE4', espessura: 9 },
  bracos: { ombros: [108, 252], largura: 25, manga: '#5FA8A0' },
  camadas: {
    pernas: `
      <path d="M112 358 L248 358 L248 516 L184 516 L180 396 L176 516 L112 516 Z" fill="#7A6248"/>
      <path d="M118 470 L174 470 M186 470 L242 470" stroke="#6A543C" stroke-width="3"/>
      <path d="M118 516 L176 516 L178 532 L116 532 Z M184 516 L242 516 L244 532 L182 532 Z" fill="#6B4A2E"/>
      ${sapatos('#6B4A2E', '#3A2818')}`,
    tronco: `
      <path d="M104 268 C104 252 128 242 156 240 L204 240 C232 242 256 252 256 268 L258 366 L102 366 Z" fill="#5FA8A0"/>
      <path d="M160 240 L180 262 L170 270 Z M200 240 L180 262 L190 270 Z" fill="#7CBDB5" stroke="#4E8F88" stroke-width="2"/>`,
    frenteDoTronco: `
      <path d="M116 262 C120 250 138 244 156 242 L170 300 L168 372 L112 372 Z" fill="#C9B183"/>
      <path d="M244 262 C240 250 222 244 204 242 L190 300 L192 372 L248 372 Z" fill="#C9B183"/>
      <rect x="122" y="312" width="36" height="30" rx="3" fill="#B89F70"/><path d="M122 322 L158 322" stroke="#A48C5E" stroke-width="2.5"/>
      <rect x="202" y="312" width="36" height="30" rx="3" fill="#B89F70"/><path d="M202 322 L238 322" stroke="#A48C5E" stroke-width="2.5"/>
      <rect x="128" y="276" width="26" height="22" rx="3" fill="#B89F70"/><rect x="206" y="276" width="26" height="22" rx="3" fill="#B89F70"/>
      <path d="M150 246 C156 276 168 292 172 300 M210 246 C204 276 192 292 188 300" fill="none" stroke="#3A2A20" stroke-width="3.5"/>
      <rect x="160" y="296" width="40" height="28" rx="5" fill="#2E2A28"/>
      <rect x="166" y="291" width="12" height="7" rx="2" fill="#2E2A28"/>
      <circle cx="180" cy="310" r="10" fill="#5E6670"/><circle cx="180" cy="310" r="6" fill="#1E2228"/><circle cx="183" cy="307" r="2" fill="#C9D3DE"/>`,
    nuca: '<path d="M102 198 C96 160 106 134 122 122 L128 172 Z M258 198 C264 160 254 134 238 122 L232 172 Z" fill="#EEEBE6"/>',
    cabeloFrontal: `
      <path d="M126 124 C126 92 150 78 180 78 C210 78 234 92 234 124 Z" fill="#E9D9A8"/>
      <path d="M140 96 C160 90 200 90 220 96 M134 110 C160 104 200 104 226 110" fill="none" stroke="#D6C48E" stroke-width="2.5"/>
      <rect x="126" y="108" width="108" height="14" fill="#5A3A2A"/>
      <ellipse cx="180" cy="124" rx="86" ry="12" fill="#DCCB96"/>
      <path d="M100 124 Q180 140 260 124" fill="none" stroke="#C9B57E" stroke-width="3"/>`,
    sobreRosto: `
      <path d="M158 205 C164 195 175 195 180 200 C185 195 196 195 202 205 C194 207 187 205 180 203 C173 205 166 207 158 205 Z" fill="#F2F0EA"/>`,
  },
};
