/** Ícones de interface (24×24, `currentColor`) da identidade Rua ilustrada. Sempre decorativos (`aria-hidden`). */
const svg = (conteudo: string, viewBox = '0 0 24 24') =>
  `<svg class="icone" viewBox="${viewBox}" aria-hidden="true" focusable="false">${conteudo}</svg>`;

const TRACO = 'fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round"';

export const ICONES = {
  casa: svg('<path d="M3.5 10.6 12 3.5l8.5 7.1V19a1.6 1.6 0 0 1-1.6 1.6H15v-6.1H9v6.1H5.1A1.6 1.6 0 0 1 3.5 19z" fill="currentColor"/>'),
  relogio: svg(`<path d="M3.8 12a8.2 8.2 0 1 0 2.4-5.8L3.8 8.6" ${TRACO} stroke-width="2"/><path d="M3.8 4.2v4.4h4.4M12 7.6V12l3 2" ${TRACO} stroke-width="2"/>`),
  brilho: svg('<path d="M12 2.5c.8 4.6 2.9 6.7 7.5 7.5-4.6.8-6.7 2.9-7.5 7.5-.8-4.6-2.9-6.7-7.5-7.5 4.6-.8 6.7-2.9 7.5-7.5zM19 15.5c.4 2 1.3 2.9 3.3 3.3-2 .4-2.9 1.3-3.3 3.3-.4-2-1.3-2.9-3.3-3.3 2-.4 2.9-1.3 3.3-3.3z" fill="currentColor"/>'),
  reforco: svg(`<path d="M20 12a8 8 0 0 1-13.7 5.6M4 12a8 8 0 0 1 13.7-5.6" ${TRACO} stroke-width="2.2"/><path d="M18.5 2.8v4.4h-4.4M5.5 21.2v-4.4h4.4" ${TRACO} stroke-width="2.2"/>`),
  play: svg('<path d="M7 4.5v15a1 1 0 0 0 1.5.9l12-7.5a1 1 0 0 0 0-1.8l-12-7.5A1 1 0 0 0 7 4.5z" fill="currentColor"/>'),
  check: svg(`<path d="M4.5 12.5l5 5 10-11" ${TRACO} stroke-width="3"/>`),
  x: svg(`<path d="M5 5l14 14M19 5 5 19" ${TRACO} stroke-width="2.4"/>`),
  som: svg(`<path d="M3.5 9.2v5.6a1 1 0 0 0 1 1h3.2l4.6 3.9a.8.8 0 0 0 1.3-.6V4.9a.8.8 0 0 0-1.3-.6L7.7 8.2H4.5a1 1 0 0 0-1 1z" fill="currentColor"/><path d="M16.5 8.5a5 5 0 0 1 0 7M19.3 5.8a9 9 0 0 1 0 12.4" ${TRACO} stroke-width="2"/>`),
  devagar: svg(`<path d="M3 18.5h12.5a5.5 5.5 0 1 0-5.5-5.5v1.5a2.5 2.5 0 0 0 5 0V13" ${TRACO} stroke-width="2"/><path d="M15.5 18.5c3 0 5.5-1 5.5-4M19 9.5V6.5M21.5 10V7.5" ${TRACO} stroke-width="2"/>`),
  balao: svg('<path d="M6 4h20a4 4 0 0 1 4 4v12a4 4 0 0 1-4 4H14l-6.5 5.2A.9.9 0 0 1 6 28.5V24a4 4 0 0 1-4-4V8a4 4 0 0 1 4-4z" fill="currentColor"/><path d="M10 12.5h12M10 17h8" stroke="#FFFCF6" stroke-width="2.4" stroke-linecap="round"/>', '0 0 32 32'),
  sair: svg(`<path d="M14 4.5h3.5a2 2 0 0 1 2 2v11a2 2 0 0 1-2 2H14" ${TRACO} stroke-width="2.2"/><path d="M10.5 8 6.5 12l4 4M6.5 12H15" ${TRACO} stroke-width="2.2"/>`),
  usuario: svg('<circle cx="12" cy="8.2" r="4.2" fill="currentColor"/><path d="M4 20.2c.6-4.3 3.9-6.7 8-6.7s7.4 2.4 8 6.7a.8.8 0 0 1-.8.9H4.8a.8.8 0 0 1-.8-.9z" fill="currentColor"/>'),
  cadeado: svg(`<rect x="4.5" y="10.5" width="15" height="10.5" rx="2.6" fill="currentColor"/><path d="M8 10.5V8a4 4 0 0 1 8 0v2.5" ${TRACO} stroke-width="2.2"/>`),
  olho: svg(`<path d="M2.5 12S6 5.5 12 5.5 21.5 12 21.5 12 18 18.5 12 18.5 2.5 12 2.5 12z" ${TRACO} stroke-width="2"/><circle cx="12" cy="12" r="3" fill="currentColor"/>`),
  olhoFechado: svg(`<path d="M4 9.5c2 2.6 4.8 4 8 4s6-1.4 8-4M12 13.5V17M7 12.3l-1.8 2.8M17 12.3l1.8 2.8" ${TRACO} stroke-width="2"/>`),
  trocar: svg(`<path d="M4 8.5h13.5M14 4.5l4 4-4 4M20 15.5H6.5M10 11.5l-4 4 4 4" ${TRACO} stroke-width="2.2"/>`),
  seta: svg(`<path d="M4.5 12h14M13 6.5l5.5 5.5-5.5 5.5" ${TRACO} stroke-width="2.4"/>`),
  abaixo: svg(`<path d="M6.5 9.5 12 15l5.5-5.5" ${TRACO} stroke-width="2.4"/>`),
  alerta: svg('<path d="M10.3 3.9a2 2 0 0 1 3.4 0l8 13.6a2 2 0 0 1-1.7 3H4a2 2 0 0 1-1.7-3z" fill="currentColor"/><path d="M12 9v4.5" stroke="#FFFCF6" stroke-width="2.4" stroke-linecap="round"/><circle cx="12" cy="17" r="1.4" fill="#FFFCF6"/>'),
} as const;
