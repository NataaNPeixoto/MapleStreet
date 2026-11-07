import type { FichaDePersonagem } from '../tipos';
import { CADARCOS, sapatos } from './comum';

export const oliver: FichaDePersonagem = {
  codigo: 'oliver',
  nome: 'Oliver',
  pele: { base: '#E5A06E', palpebra: '#D18E5E', orelha: '#D9945F', pescoco: '#CF8C5B', nariz: '#BF7C4E', bochecha: '#E38A6E', opacidadeDaBochecha: 0.3 },
  sobrancelha: { cor: '#4A2E1C', espessura: 7 },
  bracos: { ombros: [112, 248], largura: 23, manga: '#3E9283' },
  expressoesProprias: { neutra: { palpebra: 0.3, boca: 'sorrisoTorto' } },
  camadas: {
    pernas: `
      <path d="M110 356 L250 356 L248 512 L184 512 L180 390 L176 512 L112 512 Z" fill="#C9572A"/>
      <rect x="110" y="500" width="68" height="16" rx="4" fill="#B04A22"/><rect x="182" y="500" width="68" height="16" rx="4" fill="#B04A22"/>
      <rect x="128" y="514" width="38" height="14" fill="#D9945F"/><rect x="194" y="514" width="38" height="14" fill="#D9945F"/>
      ${sapatos('#2F7D6B')}
      ${CADARCOS}`,
    tronco: `
      <path d="M108 266 C108 250 130 240 156 238 L204 238 C230 240 252 250 252 266 L254 362 L106 362 Z" fill="#3E9283"/>
      <path d="M160 238 Q180 256 200 238 Z" fill="#CF8C5B"/>
      <g fill="none" stroke="#8CCBBE" stroke-width="3" stroke-linecap="round" stroke-linejoin="round">
        <path d="M168 290 C160 290 160 278 168 278 C168 268 180 266 182 272 C186 266 198 268 196 278 C204 278 204 290 196 290 Z"/>
        <path d="M170 290 L194 290 L194 298 L170 298 Z"/>
        <path d="M168 306 L194 332 M194 306 L168 332"/>
      </g>`,
    rosto: `<ellipse cx="180" cy="174" rx="68" ry="74" fill="#E5A06E"/>`,
    nuca: `<path d="M110 176 C100 120 128 86 180 86 C232 86 260 120 250 176 Z" fill="#5A3A24"/>`,
    sobRosto: `<path d="M116 184 C120 228 150 248 180 248 C210 248 240 228 244 184 C238 206 224 214 212 214 C200 228 160 228 148 214 C136 214 122 206 116 184 Z" fill="#9C6440" opacity=".35"/>`,
    cabeloFrontal: `<path d="M110 150 C102 102 128 72 160 66 L154 50 L174 62 L184 46 L194 64 L214 54 L210 72 C240 80 262 106 252 150 C244 128 226 114 204 110 L208 122 C192 114 176 112 160 116 L162 106 C140 112 120 128 110 150 Z" fill="#5A3A24"/>`,
  },
};
