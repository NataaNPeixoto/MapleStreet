import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Frank, o bilheteiro da estação (figurante): quepe e colete cor de ameixa com botões dourados, camisa azul-clara,
 * gravata, cabelo e bigode grisalhos.
 */
export const bilheteiro: FichaDePersonagem = {
  codigo: 'bilheteiro',
  nome: 'Frank',
  pele: { base: '#F3C7A9', palpebra: '#E4B192', orelha: '#EBBB9C', pescoco: '#DEAC8C', nariz: '#D29B7C', bochecha: '#F08C82', opacidadeDaBochecha: 0.5 },
  sobrancelha: { cor: '#9A9690', espessura: 8 },
  bracos: { ombros: [110, 250], largura: 25, manga: '#BFD6EE', mangaLonga: true, punho: '#A9C4E2' },
  camadas: {
    pernas: `
      <path d="M112 356 L248 356 L248 522 L184 522 L180 392 L176 522 L112 522 Z" fill="#3A2C48"/>
      <path d="M128 392 L128 520 M232 392 L232 520" stroke="#C9A043" stroke-width="3" opacity=".8"/>
      ${sapatos('#221A1A', '#4A3E3E')}`,
    tronco: `
      <path d="M106 266 C106 250 130 240 156 238 L204 238 C230 240 254 250 254 266 L256 364 L104 364 Z" fill="#BFD6EE"/>
      <path d="M162 238 L180 254 L168 262 Z M198 238 L180 254 L192 262 Z" fill="#DCE8F5"/>
      <path d="M180 252 L172 260 L176 318 L180 326 L184 318 L188 260 Z" fill="#7C2234"/>`,
    frenteDoTronco: `
      <path d="M116 260 Q136 246 158 244 L174 300 L174 372 L140 380 L108 370 L110 292 Z" fill="#5A3F7E"/>
      <path d="M244 260 Q224 246 202 244 L186 300 L186 372 L220 380 L252 370 L250 292 Z" fill="#5A3F7E"/>
      <circle cx="166" cy="320" r="4" fill="#E2B64C"/><circle cx="166" cy="342" r="4" fill="#E2B64C"/><circle cx="166" cy="364" r="4" fill="#E2B64C"/>
      <rect x="206" y="300" width="30" height="20" rx="3" fill="#E2B64C"/><path d="M212 310 L230 310" stroke="#5A3F7E" stroke-width="3" stroke-linecap="round"/>
      <path d="M120 300 L150 300" stroke="#4A3268" stroke-width="3" stroke-linecap="round"/>`,
    nuca: `<path d="M102 196 C96 140 122 106 180 106 C238 106 264 140 258 196 C250 172 240 160 228 154 L132 154 C120 160 110 172 102 196 Z" fill="#B7B3AD"/>`,
    sobRosto: `<path d="M160 124 Q180 119 200 124" fill="none" stroke="#E4B192" stroke-width="2.5" stroke-linecap="round"/>`,
    cabeloFrontal: `
      <path d="M104 166 C100 146 104 132 112 124 L118 160 Z M256 166 C260 146 256 132 248 124 L242 160 Z" fill="#C9C5BF"/>
      <path d="M102 112 C104 78 138 58 180 58 C222 58 256 78 258 112 Z" fill="#5A3F7E"/>
      <path d="M96 106 H264 Q270 106 270 112 Q270 120 262 120 H98 Q90 120 90 112 Q90 106 96 106 Z" fill="#3E2A5A"/>
      <path d="M100 108 H260" stroke="#E2B64C" stroke-width="5"/>
      <path d="M134 120 Q180 132 226 120 Z" fill="#2E1F42"/>
      <circle cx="180" cy="86" r="10" fill="#E2B64C"/><path d="M175 86 h10 M180 81 v10" stroke="#5A3F7E" stroke-width="2.5"/>`,
    sobreRosto: `
      <path d="M158 204 C164 194 174 194 180 200 C186 194 196 194 202 204 C196 202 188 204 180 206 C172 204 164 202 158 204 Z" fill="#C9C5BF"/>
      <path d="M164 200 Q172 196 178 201 M182 201 Q188 196 196 200" fill="none" stroke="#A9A49D" stroke-width="2" stroke-linecap="round"/>`,
  },
};
