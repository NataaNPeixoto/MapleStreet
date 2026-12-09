import type { FichaDePersonagem } from '../tipos';
import { sapatos } from './comum';

/**
 * Dr. Bennett, o médico da clínica da Maple Avenue (B1): jaleco branco de mangas compridas sobre camisa azul-clara e
 * gravata azul-petróleo, estetoscópio no pescoço, canetas no bolso, crachá da clínica, cabelo castanho curto com as
 * têmporas grisalhas, barba curta grisalha, calça azul-marinho e sapatos pretos.
 */
export const medico: FichaDePersonagem = {
  codigo: 'medico',
  nome: 'Dr. Bennett',
  pele: { base: '#C9936B', palpebra: '#B9835D', orelha: '#C18B64', pescoco: '#B47E58', nariz: '#A87450', bochecha: '#D88470', opacidadeDaBochecha: 0.35 },
  sobrancelha: { cor: '#3A2E28', espessura: 8 },
  bracos: { ombros: [106, 254], largura: 26, manga: '#F2F4F7', mangaLonga: true, punho: '#E2E6EC' },
  camadas: {
    pernas: `
      <path d="M112 360 L248 360 L248 520 L184 520 L180 396 L176 520 L112 520 Z" fill="#2E3A55"/>
      <path d="M144 404 L144 518 M216 404 L216 518" stroke="#3A4766" stroke-width="2.5"/>
      ${sapatos('#1C1C20', '#0C0C10')}`,
    tronco: `
      <path d="M100 270 C100 250 128 240 156 238 L204 238 C232 240 260 250 260 270 L262 396 L98 396 Z" fill="#F2F4F7"/>
      <path d="M156 238 L204 238 L196 300 L180 312 L164 300 Z" fill="#B9D3EC"/>
      <path d="M180 248 L173 256 L176 300 L180 306 L184 300 L187 256 Z" fill="#2F5E7A"/>`,
    frenteDoTronco: `
      <path d="M156 238 L142 252 L152 286 L144 294 L170 372 M204 238 L218 252 L208 286 L216 294 L190 372" fill="none" stroke="#D3D8E0" stroke-width="3.5" stroke-linejoin="round"/>
      <path d="M180 312 L180 396" stroke="#D3D8E0" stroke-width="3"/>
      <circle cx="172" cy="340" r="3.5" fill="#C9CED6"/><circle cx="172" cy="366" r="3.5" fill="#C9CED6"/>
      <path d="M150 244 C140 292 160 322 174 326 M210 244 C220 292 206 318 198 326" fill="none" stroke="#3A3E48" stroke-width="5" stroke-linecap="round"/>
      <circle cx="198" cy="332" r="9" fill="#AEB6C2" stroke="#3A3E48" stroke-width="3"/>
      <rect x="216" y="290" width="28" height="22" rx="2" fill="#E2E6EC"/>
      <rect x="220" y="278" width="4" height="18" rx="1.5" fill="#2F5E7A"/><rect x="228" y="280" width="4" height="16" rx="1.5" fill="#C8322E"/>
      <rect x="118" y="300" width="30" height="16" rx="2" fill="#FFFFFF" stroke="#2F7FB5" stroke-width="2"/>
      <path d="M123 308 L143 308" stroke="#2F7FB5" stroke-width="2.5" stroke-linecap="round"/>`,
    nuca: '<path d="M106 170 C100 122 128 94 180 94 C232 94 260 122 254 170 C248 150 236 140 222 136 L138 136 C124 140 112 150 106 170 Z" fill="#4A3A30"/>',
    sobRosto: `
      <path d="M118 196 C122 226 140 246 180 250 C220 246 238 226 242 196 C232 214 220 222 206 222 C196 216 188 216 180 218 C172 216 164 216 154 222 C140 222 128 214 118 196 Z" fill="#6E625A"/>
      <path d="M154 212 C164 206 172 206 180 209 C188 206 196 206 206 212 C196 211 188 212 180 214 C172 212 164 211 154 212 Z" fill="#5A4E46"/>`,
    cabeloFrontal: `
      <path d="M108 156 C104 112 136 90 180 90 C224 90 256 112 252 156 C244 134 228 122 206 118 C186 114 166 116 148 122 C128 128 114 140 108 156 Z" fill="#4A3A30"/>
      <path d="M108 156 C108 144 112 134 118 128 L122 162 Z M252 156 C252 144 248 134 242 128 L238 162 Z" fill="#A8A29A"/>
      <path d="M150 108 C168 100 196 100 216 108" fill="none" stroke="#6A584C" stroke-width="3.5" stroke-linecap="round"/>`,
  },
};
