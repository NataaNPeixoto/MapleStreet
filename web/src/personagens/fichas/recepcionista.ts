import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Sofia, a recepcionista do Avenue Hotel (figurante do B1): blazer bordô do hotel com botões dourados, lenço de seda
 * mostarda no pescoço, crachá dourado, saia lápis e cabelo castanho-escuro preso num coque baixo, com franja de lado.
 */
export const recepcionista: FichaDePersonagem = {
  codigo: 'recepcionista',
  nome: 'Sofia',
  pele: { base: '#D9A07A', palpebra: '#C88D66', orelha: '#CF956E', pescoco: '#C48A63', nariz: '#B87E58', bochecha: '#E98C78', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#3A2218', espessura: 6 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#7A2333', mangaLonga: true, punho: '#F4EDE2' },
  camadas: {
    pernas: `
      <path d="M118 352 L242 352 L246 446 L114 446 Z" fill="#5E1A27"/>
      <path d="M180 404 L180 446" stroke="#4A1320" stroke-width="3"/>
      <rect x="134" y="442" width="28" height="88" fill="#C48A63"/><rect x="198" y="442" width="28" height="88" fill="#C48A63"/>
      ${sapatos('#1E1416', '#3A2A2C')}`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 360 L112 360 Z" fill="#7A2333"/>
      <path d="M160 242 L200 242 L192 292 L180 300 L168 292 Z" fill="#F4EDE2"/>`,
    frenteDoTronco: `
      <path d="M160 242 L146 254 L168 300 L180 306 Z" fill="#651B2A"/>
      <path d="M200 242 L214 254 L192 300 L180 306 Z" fill="#651B2A"/>
      <path d="M164 246 Q180 262 196 246 L190 258 Q180 266 170 258 Z" fill="#E8B53A"/>
      <path d="M180 260 L172 284 L180 280 L188 284 Z" fill="#D9A02C"/>
      <path d="M180 306 L180 360" stroke="#4A1320" stroke-width="2.5"/>
      <circle cx="186" cy="322" r="4" fill="#E2B64C"/><circle cx="186" cy="344" r="4" fill="#E2B64C"/>
      <rect x="206" y="280" width="30" height="14" rx="3" fill="#E2B64C"/><path d="M211 287 L231 287" stroke="#7A2333" stroke-width="2.5" stroke-linecap="round"/>
      <path d="M120 346 L174 346 M186 346 L240 346" stroke="#4A1320" stroke-width="3" stroke-linecap="round"/>`,
    nuca: `
      <circle cx="232" cy="222" r="24" fill="#3A2218"/><path d="M216 214 Q232 204 248 216" fill="none" stroke="#5A3626" stroke-width="3" stroke-linecap="round"/>
      <path d="M104 186 C96 126 124 92 180 92 C236 92 264 126 256 186 C250 162 238 148 224 142 L136 142 C122 148 110 162 104 186 Z" fill="#3A2218"/>`,
    brincos: '<circle cx="112" cy="200" r="4.5" fill="#F3F0EA"/><circle cx="248" cy="200" r="4.5" fill="#F3F0EA"/>',
    cabeloFrontal: `
      <path d="M108 164 C102 114 136 90 182 90 C226 90 258 112 252 160 C246 138 232 122 212 116 C190 112 168 118 150 132 C134 140 116 150 108 164 Z" fill="#3A2218"/>
      <path d="M150 104 C176 96 206 100 226 112 M136 126 C156 116 180 112 200 114" fill="none" stroke="#5A3626" stroke-width="4" stroke-linecap="round"/>`,
  },
};
