import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/**
 * Rosa, a caixa do mercado (figurante): coque alto com lenço verde, camiseta listrada de vermelho sob o avental
 * oliva do Fresh Market, crachá e caneta no bolso.
 */
export const caixa: FichaDePersonagem = {
  codigo: 'caixa',
  nome: 'Rosa',
  pele: { base: '#C68A5E', palpebra: '#B3774D', orelha: '#BA7F53', pescoco: '#AE7349', nariz: '#A06840', bochecha: '#DA7A63', opacidadeDaBochecha: 0.4 },
  sobrancelha: { cor: '#2E1A12', espessura: 6 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#F4EFE4' },
  camadas: {
    pernas: `
      <path d="M116 354 L244 354 L246 518 L184 518 L180 392 L176 518 L114 518 Z" fill="#2F3A52"/>
      ${sapatos('#F2F0EA', '#C9C4B8')}
      ${CADARCOS.replace(/#fff/g, '#9BA3B5')}`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 358 L112 358 Z" fill="#F4EFE4"/>
      <g stroke="#D2504A" stroke-width="7">
        <path d="M114 262 H246"/><path d="M113 282 H247"/><path d="M112 302 H248"/><path d="M112 322 H248"/><path d="M112 342 H248"/>
      </g>
      <path d="M160 242 Q180 258 200 242" fill="none" stroke="#AE7349" stroke-width="6"/>`,
    frenteDoTronco: `
      <path d="M146 262 L214 262 L222 366 L138 366 Z" fill="#6B8E23"/>
      <path d="M146 262 L132 242 M214 262 L228 242" stroke="#6B8E23" stroke-width="7" stroke-linecap="round"/>
      <path d="M138 330 L222 330" stroke="#55731A" stroke-width="4"/>
      <rect x="152" y="300" width="30" height="22" rx="3" fill="#55731A"/>
      <path d="M160 300 L160 284" stroke="#2F3A52" stroke-width="4" stroke-linecap="round"/>
      <rect x="190" y="278" width="26" height="16" rx="3" fill="#FFFFFF"/><path d="M195 286 L211 286" stroke="#6B8E23" stroke-width="3" stroke-linecap="round"/>
      <path d="M164 280 Q172 272 180 280 Q188 288 196 280" fill="none" stroke="#F2E7C9" stroke-width="3" stroke-linecap="round" opacity=".8"/>`,
    nuca: `
      <circle cx="180" cy="66" r="30" fill="#2E1A12"/>
      <path d="M150 74 Q180 60 210 74 L206 86 Q180 76 154 86 Z" fill="#6B8E23"/>
      <path d="M104 190 C96 128 124 92 180 92 C236 92 264 128 256 190 C248 160 236 146 224 140 L136 140 C124 146 112 160 104 190 Z" fill="#2E1A12"/>`,
    brincos: '<circle cx="112" cy="203" r="5" fill="#F2B33D"/><circle cx="248" cy="203" r="5" fill="#F2B33D"/>',
    cabeloFrontal: `
      <path d="M108 158 C104 112 138 90 182 90 C226 90 258 112 252 158 C244 134 226 120 200 116 C176 112 150 114 134 122 C120 130 112 142 108 158 Z" fill="#2E1A12"/>
      <path d="M146 104 C166 96 196 96 218 106" fill="none" stroke="#4E3022" stroke-width="4" stroke-linecap="round"/>
      <path d="M112 150 C108 170 110 190 116 204" fill="none" stroke="#2E1A12" stroke-width="6" stroke-linecap="round"/>`,
  },
};
