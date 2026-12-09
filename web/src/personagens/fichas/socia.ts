import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Ava, sócia da Lia no app de receitas (B2), quem escreve as receitas e cuida dos números: blazer verde-esmeralda de
 * mangas compridas sobre blusa preta, colar dourado, tablet com uma receita aberta, rabo de cavalo preto alto com
 * prendedor dourado, brincos pequenos, calça preta e sapatilhas douradas.
 */
export const socia: FichaDePersonagem = {
  codigo: 'socia',
  nome: 'Ava',
  pele: { base: '#7E5038', palpebra: '#6E4430', orelha: '#774B34', pescoco: '#6A422E', nariz: '#603C29', bochecha: '#9A5442', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#140E0C', espessura: 7 },
  bracos: { ombros: [112, 248], largura: 23, manga: '#1F6F5C', mangaLonga: true, punho: '#1A5E4E' },
  camadas: {
    pernas: `
      <path d="M114 354 L246 354 L250 520 L186 520 L180 396 L174 520 L110 520 Z" fill="#1E1E24"/>
      ${sapatos('#C9A24A', '#8E7030')}`,
    costas: `
      <path d="M226 100 C266 96 282 136 268 184 C262 204 250 210 242 198 C256 156 250 124 228 114 Z" fill="#1B1414"/>
      <rect x="222" y="98" width="14" height="18" rx="5" fill="#C9A24A" transform="rotate(-20 229 107)"/>`,
    tronco: `
      <path d="M112 266 C112 252 132 244 156 242 L204 242 C228 244 248 252 248 266 L250 362 L110 362 Z" fill="#1E1E24"/>
      <path d="M164 242 Q180 254 196 242" fill="none" stroke="#2C2C34" stroke-width="4"/>`,
    frenteDoTronco: `
      <path d="M164 248 Q180 270 196 248" fill="none" stroke="#C9A24A" stroke-width="2.5"/>
      <circle cx="180" cy="272" r="5" fill="#C9A24A"/>
      <path d="M116 262 C118 250 136 244 154 242 L166 296 L164 370 L110 370 Z" fill="#1F6F5C"/>
      <path d="M244 262 C242 250 224 244 206 242 L194 296 L196 370 L250 370 Z" fill="#1F6F5C"/>
      <path d="M154 242 L144 256 L156 284 L150 292 L166 330 M206 242 L216 256 L204 284 L210 292 L194 330" fill="none" stroke="#195A4B" stroke-width="3.5" stroke-linejoin="round"/>
      <path d="M124 318 L152 318" stroke="#195A4B" stroke-width="3"/>
      <g transform="rotate(-10 216 336)">
        <rect x="194" y="310" width="44" height="56" rx="5" fill="#2A2A30"/>
        <rect x="198" y="314" width="36" height="48" rx="2" fill="#F4EFE4"/>
        <circle cx="216" cy="328" r="8" fill="#E8A42A"/><path d="M208 328 Q216 340 224 328" fill="#C8432E"/>
        <path d="M204 344 L228 344 M204 351 L222 351" stroke="#9AA3B0" stroke-width="2.5" stroke-linecap="round"/>
      </g>`,
    nuca: '<path d="M106 176 C100 124 128 94 180 94 C232 94 260 124 254 176 C248 154 236 142 222 138 L138 138 C124 142 112 154 106 176 Z" fill="#1B1414"/>',
    brincos: '<circle cx="112" cy="200" r="4" fill="#C9A24A"/><circle cx="248" cy="200" r="4" fill="#C9A24A"/>',
    cabeloFrontal: `
      <path d="M108 160 C104 112 138 88 180 88 C222 88 256 112 252 160 C242 130 214 114 180 114 C146 114 118 130 108 160 Z" fill="#1B1414"/>
      <path d="M140 104 C160 96 200 96 222 106" fill="none" stroke="#3A3034" stroke-width="4" stroke-linecap="round"/>`,
  },
};
