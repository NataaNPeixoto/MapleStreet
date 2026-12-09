import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Mr. Hayes, o diretor de criação da Avenue Creative (figurante do B1), no estilo descolado da agência: blazer
 * caramelo sobre gola alta grafite, óculos redondos de tartaruga, topete grisalho, barba curta e tênis brancos.
 */
export const entrevistador: FichaDePersonagem = {
  codigo: 'entrevistador',
  nome: 'Mr. Hayes',
  pele: { base: '#8A5A3C', palpebra: '#784C30', orelha: '#80522F', pescoco: '#724628', nariz: '#683F22', bochecha: '#A85A48', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#2A2220', espessura: 8 },
  bracos: { ombros: [110, 250], largura: 25, manga: '#B98A5A', mangaLonga: true, punho: '#3A3C44' },
  camadas: {
    pernas: `
      <path d="M114 356 L246 356 L246 518 L184 518 L180 392 L176 518 L114 518 Z" fill="#2E3D5C"/>
      <path d="M128 400 L128 516 M232 400 L232 516" stroke="#45577D" stroke-width="2.5" opacity=".7"/>
      <path d="M114 506 L176 506 M184 506 L246 506" stroke="#45577D" stroke-width="5"/>
      ${sapatos('#F2EFE8', '#C9C4B8')}`,
    tronco: `
      <path d="M106 266 C106 250 130 240 156 238 L204 238 C230 240 254 250 254 266 L256 364 L104 364 Z" fill="#3A3C44"/>
      <path d="M162 232 L198 232 L200 258 Q180 266 160 258 Z" fill="#3A3C44"/>
      <path d="M162 244 Q180 252 198 244 M162 252 Q180 260 198 252" fill="none" stroke="#2C2E35" stroke-width="2.5"/>`,
    frenteDoTronco: `
      <path d="M108 266 C108 252 128 242 152 240 L168 262 L162 380 L102 380 Z" fill="#B98A5A"/>
      <path d="M252 266 C252 252 232 242 208 240 L192 262 L198 380 L258 380 Z" fill="#B98A5A"/>
      <path d="M152 240 L168 262 L150 304 L140 272 Z M208 240 L192 262 L210 304 L220 272 Z" fill="#A07446"/>
      <rect x="206" y="320" width="30" height="5" rx="2" fill="#A07446"/>
      <path d="M216 300 L216 318" stroke="#E8504A" stroke-width="4" stroke-linecap="round"/><path d="M224 300 L224 318" stroke="#F2B33D" stroke-width="4" stroke-linecap="round"/>
      <circle cx="160" cy="346" r="3.5" fill="#6E4F30"/>`,
    nuca: `<path d="M104 176 C98 128 126 98 180 98 C234 98 262 128 256 176 C250 158 240 148 226 144 L134 144 C120 148 110 158 104 176 Z" fill="#4A4442"/>`,
    sobRosto: `
      <path d="M112 180 C112 214 128 244 180 252 C232 244 248 214 248 180 C242 206 230 222 214 224 C202 214 192 214 180 216 C168 214 158 214 146 224 C130 222 118 206 112 180 Z" fill="#3A3230"/>
      <path d="M150 212 C160 202 172 202 180 206 C188 202 200 202 210 212 C200 210 190 211 180 213 C170 211 160 210 150 212 Z" fill="#2E2826"/>`,
    cabeloFrontal: `
      <path d="M108 150 C104 108 134 84 172 82 C200 74 236 82 250 112 C256 126 254 140 252 150 C244 132 230 122 212 118 C190 114 158 116 140 122 C124 128 114 138 108 150 Z" fill="#4A4442"/>
      <path d="M150 98 C170 82 204 78 230 92 M140 110 C164 98 196 96 222 104" fill="none" stroke="#8C8682" stroke-width="5" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".08" stroke="#6B3E22" stroke-width="5">
        <circle cx="152" cy="172" r="22"/><circle cx="208" cy="172" r="22"/>
      </g>
      <path d="M174 170 Q180 164 186 170" fill="none" stroke="#6B3E22" stroke-width="4.5" stroke-linecap="round"/>
      <path d="M130 168 L114 164 M230 168 L246 164" stroke="#6B3E22" stroke-width="4.5" stroke-linecap="round"/>`,
  },
};
