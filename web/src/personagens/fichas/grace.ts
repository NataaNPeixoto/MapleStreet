import type { FichaDePersonagem } from '../tipos';

export const grace: FichaDePersonagem = {
  codigo: 'grace',
  nome: 'Grace',
  pele: { base: '#F2BE8E', palpebra: '#E2A877', orelha: '#E9B07F', pescoco: '#DFA273', nariz: '#D29468', bochecha: '#F09A8A', opacidadeDaBochecha: 0.45 },
  sobrancelha: { cor: '#A8A2B0', espessura: 7 },
  bracos: { ombros: [116, 244], largura: 23, manga: '#A98BCB', mangaLonga: true, punho: '#9A7BBE' },
  camadas: {
    pernas: `
      <path d="M116 356 L244 356 L246 522 L184 522 L180 392 L176 522 L114 522 Z" fill="#F2EADB"/>
      <rect x="128" y="520" width="36" height="12" fill="#E9B07F"/><rect x="196" y="520" width="36" height="12" fill="#E9B07F"/>
      <path d="M116 546 C114 534 128 528 148 528 C166 528 176 536 178 546 Z" fill="#4D2340"/>
      <path d="M182 546 C184 536 194 528 212 528 C232 528 246 534 244 546 Z" fill="#4D2340"/>`,
    tronco: `
      <path d="M114 266 C114 252 134 244 158 242 L202 242 C226 244 246 252 246 266 L248 362 L112 362 Z" fill="#A98BCB"/>
      <rect x="112" y="350" width="136" height="12" rx="4" fill="#9A7BBE"/>
      <path d="M160 244 L180 264 L200 244 L198 258 L180 272 L162 258 Z" fill="#FBF7F2"/>`,
    frenteDoTronco: `
      <path d="M156 238 C164 252 196 252 204 238 L208 248 C196 262 164 262 152 248 Z" fill="#F08A5D"/>
      <path d="M152 246 L128 236 L134 256 Z" fill="#F2A05E"/><path d="M152 248 L134 264 L148 264 Z" fill="#E97A4C"/>
      <path d="M236 250 L118 360" stroke="#4A2340" stroke-width="4" stroke-linecap="round"/>
      <rect x="86" y="350" width="58" height="48" rx="8" fill="#5B2847"/>
      <path d="M86 364 Q115 378 144 364 L144 356 Q144 350 138 350 L92 350 Q86 350 86 356 Z" fill="#6B3256"/>
      <path d="M115 362 l3 6 6 1 -5 4 2 6 -6 -3 -6 3 2 -6 -5 -4 6 -1 Z" fill="#E9B44C"/>`,
    nuca: `
      <circle cx="148" cy="84" r="26" fill="#D8D5DE"/>
      <path d="M100 200 C88 136 116 90 180 90 C244 90 272 136 260 200 C252 170 240 152 226 144 L134 144 C120 152 108 170 100 200 Z" fill="#D8D5DE"/>`,
    brincos: '<circle cx="112" cy="203" r="7" fill="#E58FB0"/><circle cx="248" cy="203" r="7" fill="#E58FB0"/>',
    cabeloFrontal: `
      <path d="M106 164 C100 116 136 92 182 92 C230 92 262 118 254 162 C246 140 230 124 206 120 C186 132 150 128 128 122 C116 132 110 146 106 164 Z" fill="#D8D5DE"/>
      <path d="M140 108 C160 100 190 100 214 110" fill="none" stroke="#EEECF2" stroke-width="5" stroke-linecap="round"/>`,
    sobreRosto: `
      <g fill="#FFFFFF" fill-opacity=".12" stroke="#EE8FAE" stroke-width="4">
        <circle cx="152" cy="172" r="22"/><circle cx="208" cy="172" r="22"/>
      </g>
      <path d="M174 170 Q180 165 186 170" fill="none" stroke="#EE8FAE" stroke-width="4" stroke-linecap="round"/>
      <path d="M130 168 L114 164 M230 168 L246 164" stroke="#EE8FAE" stroke-width="4" stroke-linecap="round"/>`,
  },
};
