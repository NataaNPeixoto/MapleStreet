import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/**
 * Dana, a enfermeira da clínica da Maple Avenue (figurante do B1): pijama cirúrgico azul-petróleo com gola em V,
 * estetoscópio no pescoço, crachá no bolso, rabo de cavalo castanho-claro e tênis brancos.
 */
export const enfermeira: FichaDePersonagem = {
  codigo: 'enfermeira',
  nome: 'Dana',
  pele: { base: '#EDB999', palpebra: '#DDA584', orelha: '#E4AE8D', pescoco: '#D9A281', nariz: '#CC9472', bochecha: '#F2907E', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#7A5A3A', espessura: 6 },
  bracos: { ombros: [116, 244], largura: 22, manga: '#2F7F8F' },
  camadas: {
    pernas: `
      <path d="M116 352 L244 352 L246 520 L184 520 L180 392 L176 520 L114 520 Z" fill="#2F7F8F"/>
      <path d="M114 512 L176 512 M184 512 L246 512" stroke="#266A78" stroke-width="5"/>
      ${sapatos('#F7F7F3', '#D9D9D2')}
      ${CADARCOS.replace(/#fff/g, '#9FB7BE')}`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 362 L112 362 Z" fill="#2F7F8F"/>
      <path d="M160 242 L180 276 L200 242 Z" fill="#D9A281"/>
      <path d="M160 242 L180 276 L200 242" fill="none" stroke="#266A78" stroke-width="5" stroke-linejoin="round"/>`,
    frenteDoTronco: `
      <rect x="196" y="296" width="36" height="30" rx="4" fill="#266A78"/>
      <path d="M204 296 L204 282 M212 296 L212 286" stroke="#F2B33D" stroke-width="4" stroke-linecap="round"/>
      <rect x="128" y="300" width="30" height="40" rx="4" fill="#FFFFFF" stroke="#C9D6DA" stroke-width="2"/>
      <rect x="134" y="306" width="18" height="12" rx="2" fill="#9FC9D3"/><path d="M134 326 L152 326 M134 332 L148 332" stroke="#9AA6AA" stroke-width="2.5" stroke-linecap="round"/>
      <path d="M143 300 L143 288" stroke="#266A78" stroke-width="3"/>
      <path d="M154 244 C142 286 150 312 166 318 M206 244 C222 286 214 314 196 318" fill="none" stroke="#2E2E3A" stroke-width="4" stroke-linecap="round"/>
      <path d="M166 318 Q172 336 180 338" fill="none" stroke="#2E2E3A" stroke-width="4" stroke-linecap="round"/>
      <circle cx="184" cy="342" r="8" fill="#C9CED6" stroke="#2E2E3A" stroke-width="3"/>
      <circle cx="196" cy="318" r="4" fill="#2E2E3A"/>`,
    nuca: `
      <path d="M244 112 C276 120 284 168 270 210 C264 228 250 236 244 226 C256 196 258 150 236 126 Z" fill="#9C7348"/>
      <path d="M252 130 C268 150 270 186 258 214" fill="none" stroke="#B88E5E" stroke-width="3" stroke-linecap="round"/>
      <path d="M106 178 C98 122 126 90 180 90 C234 90 262 122 254 178 C248 152 236 138 222 132 L138 132 C124 138 112 152 106 178 Z" fill="#9C7348"/>`,
    brincos: '<circle cx="112" cy="198" r="4" fill="#2F7F8F"/><circle cx="248" cy="198" r="4" fill="#2F7F8F"/>',
    cabeloFrontal: `
      <path d="M108 158 C102 112 136 88 182 88 C226 88 258 112 252 158 C240 128 216 112 188 110 C160 110 132 124 108 158 Z" fill="#9C7348"/>
      <rect x="236" y="110" width="18" height="12" rx="5" fill="#2F7F8F" transform="rotate(30 245 116)"/>
      <path d="M140 108 C162 98 192 96 214 104" fill="none" stroke="#B88E5E" stroke-width="4" stroke-linecap="round"/>`,
  },
};
