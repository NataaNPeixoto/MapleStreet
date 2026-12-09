import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Chloe, a assistente da Avenue Creative (B1), que recebe e prepara os candidatos: blusa coral de manga curta, prancheta
 * com a lista das entrevistas do dia, crachá azul da agência, chanel loiro com franja reta, brincos de pérola, saia lápis
 * preta e sapatilhas.
 */
export const assistente: FichaDePersonagem = {
  codigo: 'assistente',
  nome: 'Chloe',
  pele: { base: '#F6D2B8', palpebra: '#EBC0A2', orelha: '#F0C8AC', pescoco: '#E6BB9E', nariz: '#DCA98A', bochecha: '#F4968C', opacidadeDaBochecha: 0.5 },
  sobrancelha: { cor: '#B8913E', espessura: 5 },
  bracos: { ombros: [118, 242], largura: 22, manga: '#F2876E' },
  camadas: {
    pernas: `
      <path d="M120 350 L240 350 L244 472 L116 472 Z" fill="#26262E"/>
      <path d="M180 430 L180 472" stroke="#3A3A44" stroke-width="3"/>
      <rect x="136" y="470" width="28" height="58" fill="#E6BB9E"/><rect x="196" y="470" width="28" height="58" fill="#E6BB9E"/>
      ${sapatos('#26262E', '#111116')}`,
    tronco: `
      <path d="M116 266 C116 252 134 244 158 242 L202 242 C226 244 244 252 244 266 L246 358 L114 358 Z" fill="#F2876E"/>
      <path d="M162 242 Q180 258 198 242 Z" fill="#E6BB9E"/>
      <path d="M114 348 L246 348" stroke="#26262E" stroke-width="8"/>`,
    frenteDoTronco: `
      <path d="M200 248 C204 276 210 292 214 300" fill="none" stroke="#2F7FB5" stroke-width="3"/>
      <rect x="204" y="298" width="22" height="28" rx="3" fill="#FFFFFF" stroke="#2F7FB5" stroke-width="2.5"/>
      <rect x="204" y="298" width="22" height="8" rx="2" fill="#2F7FB5"/>
      <rect x="126" y="286" width="50" height="66" rx="4" fill="#B98A5A"/>
      <rect x="132" y="296" width="38" height="52" fill="#FFFFFF"/>
      <rect x="142" y="280" width="18" height="10" rx="3" fill="#8E8E96"/>
      <path d="M138 308 L164 308 M138 318 L160 318 M138 328 L164 328 M138 338 L156 338" stroke="#9AA3B0" stroke-width="2.5" stroke-linecap="round"/>
      <path d="M134 306 l3 3 5 -6 M134 316 l3 3 5 -6" fill="none" stroke="#2F9A6E" stroke-width="2.5" stroke-linecap="round"/>`,
    nuca: '<path d="M102 222 C92 150 120 94 180 94 C240 94 268 150 258 222 C250 232 238 230 234 220 L126 220 C122 230 110 232 102 222 Z" fill="#E2C07A"/>',
    brincos: '<circle cx="112" cy="198" r="5" fill="#FFF6E8" stroke="#E8DCC8" stroke-width="1.5"/><circle cx="248" cy="198" r="5" fill="#FFF6E8" stroke="#E8DCC8" stroke-width="1.5"/>',
    cabeloFrontal: `
      <path d="M106 164 C100 112 136 90 180 90 C224 90 260 112 254 164 C248 152 242 142 236 134 L124 134 C118 142 112 152 106 164 Z" fill="#E2C07A"/>
      <path d="M124 128 L236 128 L234 136 L126 136 Z" fill="#D4B06A"/>
      <path d="M140 104 C160 96 200 96 222 106" fill="none" stroke="#F2DCA4" stroke-width="4" stroke-linecap="round"/>`,
  },
};
