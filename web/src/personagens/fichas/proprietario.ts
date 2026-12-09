import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Mr. Russo, o proprietário do apartamento (figurante do B1): senhor falante, colete de tweed oliva sobre camisa
 * social rosada, gravata vinho com prendedor dourado, careca com laterais grisalhas, sobrancelhas grossas e bigodão.
 */
export const proprietario: FichaDePersonagem = {
  codigo: 'proprietario',
  nome: 'Mr. Russo',
  pele: { base: '#E8B48E', palpebra: '#D9A27B', orelha: '#E0A982', pescoco: '#D49C76', nariz: '#C98F69', bochecha: '#F0857A', opacidadeDaBochecha: 0.55 },
  sobrancelha: { cor: '#8E8880', espessura: 10 },
  bracos: { ombros: [106, 254], largura: 26, manga: '#F2D7D0', mangaLonga: true, punho: '#E4C2B9' },
  expressoesProprias: { neutra: { boca: 'sorrisoTorto' } },
  camadas: {
    pernas: `
      <path d="M110 362 L250 362 L250 520 L184 520 L180 396 L176 520 L110 520 Z" fill="#5A4E44"/>
      ${sapatos('#4A2E1E', '#2E1C12')}`,
    tronco: `
      <path d="M100 270 C100 250 128 240 156 238 L204 238 C232 240 260 250 260 270 L264 370 L96 370 Z" fill="#F2D7D0"/>
      <path d="M162 238 L180 254 L168 264 Z M198 238 L180 254 L192 264 Z" fill="#FBE9E4"/>
      <path d="M180 252 L172 260 L176 322 L180 330 L184 322 L188 260 Z" fill="#7C2234"/>`,
    frenteDoTronco: `
      <path d="M112 262 Q134 246 158 244 L174 302 L174 376 L138 386 L104 374 L106 292 Z" fill="#6B6A3A"/>
      <path d="M248 262 Q226 246 202 244 L186 302 L186 376 L222 386 L256 374 L254 292 Z" fill="#6B6A3A"/>
      <g stroke="#5A5930" stroke-width="2" opacity=".7"><path d="M112 300 L168 296 M110 330 L172 326 M108 358 L172 354 M252 300 L190 296 M252 330 L188 326 M254 358 L188 354"/></g>
      <path d="M172 300 L188 300" stroke="#D9B45A" stroke-width="3" stroke-linecap="round"/>
      <circle cx="166" cy="318" r="4" fill="#3E2A1E"/><circle cx="166" cy="340" r="4" fill="#3E2A1E"/><circle cx="166" cy="362" r="4" fill="#3E2A1E"/>
      <path d="M204 312 Q214 324 226 312" fill="none" stroke="#D9B45A" stroke-width="3"/>
      <circle cx="226" cy="312" r="5" fill="#D9B45A"/>`,
    nuca: `<path d="M104 196 C98 156 104 134 116 124 L124 170 Z M256 196 C262 156 256 134 244 124 L236 170 Z" fill="#B9B4AC"/>`,
    rosto: `<ellipse cx="180" cy="170" rx="72" ry="76" fill="#E8B48E"/>`,
    sobRosto: `<path d="M150 112 Q168 104 186 108" fill="none" stroke="#F6CCAA" stroke-width="7" stroke-linecap="round" opacity=".8"/>`,
    cabeloFrontal: `
      <path d="M108 172 C104 150 108 134 118 124 C124 144 124 160 122 176 Z M252 172 C256 150 252 134 242 124 C236 144 236 160 238 176 Z" fill="#CFCAC2"/>`,
    sobreRosto: `
      <path d="M144 206 C150 190 170 188 180 198 C190 188 210 190 216 206 C220 216 206 220 194 212 C188 208 184 208 180 210 C176 208 172 208 166 212 C154 220 140 216 144 206 Z" fill="#9C968E"/>
      <path d="M152 202 Q164 196 176 202 M184 202 Q196 196 208 202" fill="none" stroke="#C9C4BC" stroke-width="2.5" stroke-linecap="round"/>`,
  },
};
