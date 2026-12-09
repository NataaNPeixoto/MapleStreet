import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Mr. Okafor, o presidente da associação de moradores da Maple Heights (figurante do B2): senhor elegante que morou
 * em Londres, terno cinza-chumbo com colete, gravata-borboleta verde e dourada, broche da associação na lapela,
 * cabelo grisalho bem curto, barba branca aparada e sapatos sociais engraxados.
 */
export const presidente: FichaDePersonagem = {
  codigo: 'presidente',
  nome: 'Mr. Okafor',
  pele: { base: '#6B4430', palpebra: '#5C3A28', orelha: '#633F2C', pescoco: '#583726', nariz: '#503222', bochecha: '#8A4C3C', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#D9D4CC', espessura: 8 },
  bracos: { ombros: [106, 254], largura: 26, manga: '#4A4F5C', mangaLonga: true, punho: '#F4F1EA' },
  expressoesProprias: { neutra: { boca: 'sorrisoTorto' } },
  camadas: {
    pernas: `
      <path d="M110 360 L250 360 L250 520 L184 520 L180 396 L176 520 L110 520 Z" fill="#3E424C"/>
      <path d="M142 404 L142 518 M218 404 L218 518" stroke="#4E535E" stroke-width="2.5"/>
      ${sapatos('#1A1414', '#0E0A0A')}
      <path d="M128 530 Q140 526 150 530 M206 530 Q218 526 230 530" stroke="#FFFFFF" stroke-opacity=".35" stroke-width="3" stroke-linecap="round"/>`,
    tronco: `
      <path d="M100 270 C100 250 128 240 156 238 L204 238 C232 240 260 250 260 270 L262 372 L98 372 Z" fill="#4A4F5C"/>
      <path d="M156 238 L204 238 L198 310 L180 322 L162 310 Z" fill="#F4F1EA"/>`,
    frenteDoTronco: `
      <path d="M160 270 L200 270 L202 352 L180 362 L158 352 Z" fill="#6E5A44"/>
      <circle cx="180" cy="292" r="3" fill="#E2C77A"/><circle cx="180" cy="314" r="3" fill="#E2C77A"/><circle cx="180" cy="336" r="3" fill="#E2C77A"/>
      <path d="M156 238 L140 252 L166 330 L170 372 L98 372 L100 270 C100 250 128 240 156 238 Z" fill="#4A4F5C"/>
      <path d="M204 238 L220 252 L194 330 L190 372 L262 372 L260 270 C260 250 232 240 204 238 Z" fill="#4A4F5C"/>
      <path d="M156 238 L140 252 L150 282 L144 290 L166 330 M204 238 L220 252 L210 282 L216 290 L194 330" fill="none" stroke="#3A3E48" stroke-width="3.5" stroke-linejoin="round"/>
      <path d="M160 246 L180 256 L160 266 Z M200 246 L180 256 L200 266 Z" fill="#2F7A4A"/>
      <path d="M163 252 L172 256 L163 260 M197 252 L188 256 L197 260" stroke="#E2B64C" stroke-width="2.5" fill="none"/>
      <rect x="175" y="250" width="10" height="12" rx="3" fill="#25603A"/>
      <circle cx="222" cy="280" r="7" fill="#E2B64C" stroke="#A8822E" stroke-width="2"/><path d="M218 281 L222 275 L226 281 Z" fill="#2F7A4A"/>
      <path d="M226 318 L246 316" stroke="#F4F1EA" stroke-width="5" stroke-linecap="round"/>`,
    nuca: '<path d="M106 170 C100 124 130 96 180 96 C230 96 260 124 254 170 C248 150 236 140 222 136 L138 136 C124 140 112 150 106 170 Z" fill="#B9B4AC"/>',
    sobRosto: `
      <path d="M116 192 C118 224 136 248 180 254 C224 248 242 224 244 192 C236 214 224 226 210 226 C200 218 190 218 180 220 C170 218 160 218 150 226 C136 226 124 214 116 192 Z" fill="#E6E2DA"/>
      <path d="M152 214 C162 206 172 206 180 209 C188 206 198 206 208 214 C198 212 189 213 180 215 C171 213 162 212 152 214 Z" fill="#D2CDC4"/>`,
    cabeloFrontal: `
      <path d="M110 152 C108 116 138 96 180 96 C222 96 252 116 250 152 C240 132 222 122 200 120 C186 118 172 118 158 120 C136 124 118 134 110 152 Z" fill="#B9B4AC"/>
      <path d="M140 112 C160 104 196 102 222 110" fill="none" stroke="#D9D4CC" stroke-width="3.5" stroke-linecap="round" stroke-dasharray="2 6"/>`,
  },
};
