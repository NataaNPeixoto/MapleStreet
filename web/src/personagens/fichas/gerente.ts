import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

/**
 * Kenji, o gerente de projeto do escritório da Maple Heights (figurante do B2): colete acolchoado grafite sobre camisa
 * azul-clara de mangas compridas, crachá azul no cordão, óculos retangulares de aro fino, cabelo preto curto com
 * risca de lado, calça chino cáqui e tênis.
 */
export const gerente: FichaDePersonagem = {
  codigo: 'gerente',
  nome: 'Kenji',
  pele: { base: '#E3B68C', palpebra: '#D4A47A', orelha: '#DCAD83', pescoco: '#D0A077', nariz: '#C4946C', bochecha: '#EC9A80', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#1A1618', espessura: 7 },
  bracos: { ombros: [110, 250], largura: 24, manga: '#A9C4E2', mangaLonga: true, punho: '#95B2D4' },
  camadas: {
    pernas: `
      <path d="M114 356 L246 356 L246 520 L184 520 L180 394 L176 520 L114 520 Z" fill="#B9A27C"/>
      <path d="M114 510 L176 510 M184 510 L246 510" stroke="#A48E6A" stroke-width="5"/>
      ${sapatos('#2E3440', '#F2EFE8')}
      ${CADARCOS}`,
    tronco: `
      <path d="M106 266 C106 250 130 240 156 238 L204 238 C230 240 254 250 254 266 L256 364 L104 364 Z" fill="#A9C4E2"/>
      <path d="M162 236 L180 262 L172 268 Z M198 236 L180 262 L188 268 Z" fill="#BCD2EA" stroke="#8FAACB" stroke-width="2"/>`,
    frenteDoTronco: `
      <path d="M124 262 C126 250 140 244 156 242 L176 290 L174 370 L118 370 Z" fill="#454B56"/>
      <path d="M236 262 C234 250 220 244 204 242 L184 290 L186 370 L242 370 Z" fill="#454B56"/>
      ${[284, 306, 328, 350].map(y => `<path d="M122 ${y} L174 ${y} M186 ${y} L238 ${y}" stroke="#383D47" stroke-width="2.5"/>`).join('')}
      <path d="M176 290 L174 370 M184 290 L186 370" stroke="#2E323A" stroke-width="3"/>
      <path d="M162 244 C166 276 170 292 176 300 M198 244 C194 276 190 292 184 300" fill="none" stroke="#2F6FBF" stroke-width="3.5"/>
      <rect x="166" y="298" width="28" height="36" rx="3" fill="#FFFFFF" stroke="#2F6FBF" stroke-width="2.5"/>
      <circle cx="180" cy="311" r="6" fill="#9FB6D2"/><path d="M171 326 L189 326" stroke="#2F6FBF" stroke-width="3" stroke-linecap="round"/>`,
    nuca: '<path d="M106 172 C100 122 128 94 180 94 C232 94 260 122 254 172 C248 150 236 140 222 136 L138 136 C124 140 112 150 106 172 Z" fill="#1A1618"/>',
    cabeloFrontal: `
      <path d="M108 158 C104 112 136 88 182 88 C228 88 258 112 252 156 C246 136 236 126 222 120 C200 128 172 128 150 120 L146 122 C128 128 114 140 108 158 Z" fill="#1A1618"/>
      <path d="M146 122 C156 108 170 100 186 98" fill="none" stroke="#3A3438" stroke-width="3.5" stroke-linecap="round"/>
      <path d="M190 102 C210 104 232 112 242 126" fill="none" stroke="#3A3438" stroke-width="3.5" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".08" stroke="#2A2A30" stroke-width="3.5">
        <rect x="130" y="160" width="42" height="28" rx="6"/><rect x="188" y="160" width="42" height="28" rx="6"/>
      </g>
      <path d="M172 170 Q180 165 188 170" fill="none" stroke="#2A2A30" stroke-width="3.5" stroke-linecap="round"/>
      <path d="M130 168 L114 164 M230 168 L246 164" stroke="#2A2A30" stroke-width="3.5" stroke-linecap="round"/>`,
  },
};
