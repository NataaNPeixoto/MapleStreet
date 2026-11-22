/**
 * Registro visual dos temas na identidade "Rua ilustrada" (ADR 014): cada tema é uma fachada da Maple Street,
 * com a cor que pinta as barras de progresso e o "céu" (fundo suave) atrás da fachada.
 *
 * As fachadas são SVG inline (viewBox 160×130), desenhadas aqui mesmo, sem arquivo externo. Um tema sem fachada
 * registrada (ex.: um tema novo do B1) cai na fachada genérica, então a tela nunca quebra por falta de desenho.
 */
export interface AparenciaDoTema {
  /** Cor do tema: barra de progresso, segmento do nível, rótulo "Continuar · …". */
  cor: string;
  /** Fundo suave atrás da fachada (o "céu" do cartão). */
  ceu: string;
  /** Desenho da fachada (conteúdo do `<svg>`); `id` deixa únicos os padrões de listras quando há várias na página. */
  desenho: (id: string) => string;
}

/** Toldo listrado com a borda ondulada, comum às lojas da rua. */
function toldo(id: string, clara: string, escura: string): string {
  return `
    <defs><pattern id="${id}" width="12" height="20" patternUnits="userSpaceOnUse" patternTransform="translate(14 0)"><rect width="6" height="20" fill="${clara}"/><rect x="6" width="6" height="20" fill="${escura}"/></pattern></defs>
    <path d="M18 50h124l4 12H14z" fill="url(#${id})"/>
    <path d="M14 62q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0q5.5 7 11 0z" fill="url(#${id})"/>`;
}

const CALCADA = '<rect x="0" y="122" width="160" height="8" fill="#D9C6AC"/>';

const CAFE: AparenciaDoTema = {
  cor: '#C8553D',
  ceu: '#F9DDC6',
  desenho: id => `
    <rect x="14" y="16" width="132" height="108" fill="#E9A57A"/>
    <rect x="10" y="10" width="140" height="10" rx="2" fill="#8E3B26"/>
    <rect x="36" y="25" width="88" height="18" rx="3" fill="#2A1F17"/>
    <text x="80" y="37.6" text-anchor="middle" font-family="Fraunces, serif" font-size="10" font-weight="700" letter-spacing="1.6" fill="#F8E7C9">MAPLE CAFÉ</text>
    ${toldo(id, '#FBEBD3', '#C8553D')}
    <rect x="22" y="74" width="72" height="44" rx="2" fill="#FFEBC4" stroke="#8E3B26" stroke-width="3"/>
    <ellipse cx="58" cy="110" rx="17" ry="3.6" fill="#FFFDF8" stroke="#8E3B26" stroke-width="1.4"/>
    <path d="M46 92h24v6a12 12 0 0 1-24 0z" fill="#FFFDF8" stroke="#8E3B26" stroke-width="1.6"/>
    <path d="M70 94.5a5 5 0 0 1 0 9.4" fill="none" stroke="#8E3B26" stroke-width="2"/>
    <ellipse cx="58" cy="92.4" rx="10.6" ry="1.7" fill="#7A3F22"/>
    <path d="M53 87c-3-3.5 3-5.5 0-9.5M60 87c-3-3.5 3-5.5 0-9.5" fill="none" stroke="#C9846A" stroke-width="1.8" stroke-linecap="round"/>
    <circle cx="34" cy="105" r="5" fill="#E8A93B"/><circle cx="34" cy="105" r="2" fill="#B5762A"/>
    <rect x="104" y="72" width="34" height="50" rx="2" fill="#5A2A1C"/>
    <rect x="109" y="77" width="24" height="20" rx="1.5" fill="#FFEBC4" opacity=".92"/>
    <rect x="111" y="100" width="20" height="8" rx="1.5" fill="#FBF3E6"/>
    <text x="121" y="106.2" text-anchor="middle" font-family="Figtree, sans-serif" font-size="5.6" font-weight="800" fill="#B5402A">OPEN</text>
    <circle cx="133" cy="112" r="1.6" fill="#E8A93B"/>
    <rect x="6" y="110" width="12" height="12" rx="1.5" fill="#8E3B26"/>
    <circle cx="9" cy="106" r="4" fill="#5E8C4A"/><circle cx="15" cy="105" r="4.5" fill="#6FA055"/>
    ${CALCADA}
    <rect x="100" y="121" width="42" height="3" fill="#B89C7E"/>`,
};

const RESTAURANTE: AparenciaDoTema = {
  cor: '#2F5D50',
  ceu: '#DCE9DF',
  desenho: id => `
    <rect x="14" y="16" width="132" height="108" fill="#2F5D50"/>
    <rect x="10" y="10" width="140" height="10" rx="2" fill="#1D3B33"/>
    <rect x="40" y="25" width="80" height="18" rx="9" fill="#F3E3C3"/>
    <text x="80" y="38" text-anchor="middle" font-family="Fraunces, serif" font-size="11" font-style="italic" font-weight="700" fill="#2F5D50">Bistro</text>
    ${toldo(id, '#F3E3C3', '#B8442F')}
    <rect x="22" y="74" width="72" height="44" rx="2" fill="#FFDFA0" stroke="#1D3B33" stroke-width="3"/>
    <path d="M24 82q34 8 68 0" fill="none" stroke="#1D3B33" stroke-width=".8"/>
    <g fill="#FFF4D6"><circle cx="32" cy="84" r="1.6"/><circle cx="44" cy="86" r="1.6"/><circle cx="58" cy="86.6" r="1.6"/><circle cx="72" cy="86" r="1.6"/><circle cx="84" cy="84" r="1.6"/></g>
    <rect x="24" y="111" width="68" height="3" fill="#B8442F"/>
    <ellipse cx="58" cy="109" rx="16" ry="3" fill="#FFFDF8" stroke="#1D3B33" stroke-width="1.2"/>
    <path d="M46 108a12 11.5 0 0 1 24 0z" fill="#E9ECEF" stroke="#1D3B33" stroke-width="1.5"/>
    <circle cx="58" cy="95" r="1.8" fill="#1D3B33"/>
    <path d="M51 102a8 8 0 0 1 4-4.6" fill="none" stroke="#fff" stroke-width="1.6" stroke-linecap="round"/>
    <path d="M37 98v13M35 98v4.5q2 2 4 0V98" fill="none" stroke="#1D3B33" stroke-width="1.3" stroke-linecap="round"/>
    <path d="M79 98c3 0 3 7 0 7v6" fill="none" stroke="#1D3B33" stroke-width="1.5" stroke-linecap="round"/>
    <rect x="104" y="72" width="34" height="50" rx="2" fill="#6B3B23"/>
    <path d="M109 98v-12a12 12 0 0 1 24 0v12z" fill="#FFDFA0" opacity=".92"/>
    <circle cx="133" cy="110" r="1.6" fill="#E8A93B"/>
    <circle cx="99" cy="80" r="3.4" fill="#FFE29A"/><rect x="97.5" y="72" width="3" height="5" fill="#1D3B33"/>
    ${CALCADA}
    <rect x="100" y="121" width="42" height="3" fill="#B89C7E"/>
    <path d="M144 122l5-18h8l-1 18" fill="#2A1F17"/><rect x="146.5" y="107" width="8" height="8" fill="#F3E3C3"/>`,
};

const SAUDE: AparenciaDoTema = {
  cor: '#1E7767',
  ceu: '#D8EFE8',
  desenho: id => `
    <rect x="14" y="16" width="132" height="108" fill="#F4F1EA"/>
    <rect x="14" y="110" width="132" height="14" fill="#9CD3C3"/>
    <rect x="10" y="10" width="140" height="10" rx="2" fill="#1E7767"/>
    <rect x="22" y="25" width="86" height="18" rx="3" fill="#1E7767"/>
    <text x="65" y="37.6" text-anchor="middle" font-family="Figtree, sans-serif" font-size="9.4" font-weight="800" letter-spacing="1.8" fill="#FFFFFF">PHARMACY</text>
    <rect x="116" y="23" width="22" height="22" rx="5" fill="#2E9C7E"/>
    <path d="M123.8 23.6h6v6h6v6h-6v6h-6v-6h-6v-6h6z" fill="#FFFFFF"/>
    ${toldo(id, '#E4F4EE', '#1E7767')}
    <rect x="22" y="74" width="72" height="44" rx="2" fill="#E6F4EF" stroke="#1E7767" stroke-width="3"/>
    <path d="M24 95h68M24 112h68" stroke="#1E7767" stroke-width="2"/>
    <rect x="30" y="81" width="8" height="13" rx="2" fill="#D98A2B"/><rect x="30" y="79" width="8" height="3.4" rx="1" fill="#fff" stroke="#1E7767" stroke-width=".6"/>
    <rect x="43" y="84" width="7" height="10" rx="2" fill="#5B8FD9"/><rect x="43" y="82" width="7" height="3" rx="1" fill="#fff"/>
    <rect x="55" y="80" width="16" height="14" rx="1.5" fill="#fff" stroke="#1E7767" stroke-width=".8"/><path d="M61.5 83.5h3v3h3v3h-3v3h-3v-3h-3v-3h3z" fill="#E5534B"/>
    <rect x="76" y="83" width="10" height="11" rx="5" fill="#F2B8C6"/>
    <g transform="rotate(-24 40 106)"><rect x="32" y="102" width="16" height="7" rx="3.5" fill="#fff" stroke="#1E7767" stroke-width=".8"/><path d="M35.5 102h4.5v7h-4.5a3.5 3.5 0 0 1 0-7z" fill="#E5534B"/></g>
    <rect x="56" y="100" width="18" height="11" rx="1.5" fill="#FBD38D"/><rect x="58" y="103" width="14" height="2" fill="#fff"/>
    <circle cx="83" cy="107" r="4" fill="#fff" stroke="#1E7767" stroke-width=".8"/><path d="M80 107h6" stroke="#1E7767" stroke-width=".7"/>
    <rect x="104" y="72" width="34" height="50" rx="2" fill="#1E7767"/>
    <rect x="108" y="76" width="26" height="42" rx="1.5" fill="#CFEDE4"/>
    <path d="M114 80l10 30" stroke="#fff" stroke-width="2" opacity=".7"/>
    <rect x="129" y="92" width="2.4" height="12" rx="1.2" fill="#1E7767"/>
    ${CALCADA}`,
};

const TRABALHO: AparenciaDoTema = {
  cor: '#3E5578',
  ceu: '#DCE3F0',
  desenho: () => `
    <rect x="14" y="8" width="132" height="116" fill="#3E5578"/>
    <g stroke="#34496A" stroke-width="1"><path d="M14 30h132M14 52h132M14 74h132M14 96h132"/></g>
    <rect x="10" y="3" width="140" height="9" rx="2" fill="#2A3B57"/>
    <rect x="20" y="16" width="76" height="102" rx="2" fill="#FFF1C9" stroke="#2A3B57" stroke-width="3"/>
    <path d="M45.3 16v102M70.6 16v102M20 50h76M20 84h76" stroke="#2A3B57" stroke-width="2"/>
    <rect x="27" y="24" width="12" height="12" fill="#FFD95A" transform="rotate(-6 33 30)"/>
    <rect x="77" y="56" width="11" height="11" fill="#FF9EC4" transform="rotate(7 82 61)"/>
    <rect x="52" y="27" width="11" height="11" fill="#9EE0C8" transform="rotate(4 57 32)"/>
    <rect x="24" y="106" width="68" height="3" fill="#8C6A4F"/>
    <rect x="38" y="88" width="34" height="18" rx="2" fill="#2A3B57"/><rect x="40.5" y="90.5" width="29" height="13" rx="1" fill="#9EC3F0"/>
    <path d="M44 94h12M44 97.5h18M44 101h9" stroke="#fff" stroke-width="1.3" stroke-linecap="round"/>
    <circle cx="84" cy="98" r="5" fill="#5E8C4A"/><circle cx="80" cy="101" r="3.6" fill="#6FA055"/><rect x="79" y="101" width="9" height="5" rx="1" fill="#C8553D"/>
    <rect x="102" y="18" width="40" height="14" rx="2" fill="#E8A93B"/>
    <text x="122" y="28" text-anchor="middle" font-family="Figtree, sans-serif" font-size="7.4" font-weight="800" letter-spacing="1" fill="#2A1F17">STUDIO 5</text>
    <rect x="100" y="64" width="44" height="4" rx="1" fill="#E8A93B"/>
    <rect x="106" y="70" width="32" height="52" rx="1.5" fill="#9EC3F0" stroke="#2A3B57" stroke-width="2.4"/>
    <path d="M122 70v52" stroke="#2A3B57" stroke-width="1.6"/>
    <rect x="117" y="88" width="2" height="12" rx="1" fill="#2A3B57"/><rect x="125" y="88" width="2" height="12" rx="1" fill="#2A3B57"/>
    ${CALCADA}`,
};

/** Loja genérica da rua, para um tema que ainda não tem fachada própria: placa sem texto, toldo mostarda, vitrine e porta. */
const GENERICA: AparenciaDoTema = {
  cor: '#8C6A4F',
  ceu: '#EFE3D2',
  desenho: id => `
    <rect x="14" y="16" width="132" height="108" fill="#E4D3BA"/>
    <rect x="10" y="10" width="140" height="10" rx="2" fill="#6B5747"/>
    <rect x="40" y="25" width="80" height="18" rx="3" fill="#2A1F17"/>
    <path d="M58 34h44" stroke="#F8E7C9" stroke-width="2.4" stroke-linecap="round" stroke-dasharray="1 6"/>
    ${toldo(id, '#FBF3E6', '#E8A93B')}
    <rect x="22" y="74" width="72" height="44" rx="2" fill="#FFF4DD" stroke="#6B5747" stroke-width="3"/>
    <path d="M24 96h68" stroke="#6B5747" stroke-width="2"/>
    <rect x="32" y="84" width="10" height="12" rx="2" fill="#C8553D"/><rect x="48" y="86" width="14" height="10" rx="2" fill="#3E5578"/><rect x="68" y="82" width="10" height="14" rx="2" fill="#1E7767"/>
    <rect x="34" y="104" width="16" height="10" rx="2" fill="#E8A93B"/><rect x="58" y="102" width="12" height="12" rx="6" fill="#F2B8C6"/>
    <rect x="104" y="72" width="34" height="50" rx="2" fill="#6B5747"/>
    <rect x="109" y="77" width="24" height="20" rx="1.5" fill="#FFF4DD" opacity=".92"/>
    <circle cx="133" cy="110" r="1.6" fill="#E8A93B"/>
    ${CALCADA}`,
};

/** Prédio em obra com a faixa EM BREVE: o próximo nível, que ainda não tem conteúdo. */
const DESENHO_DA_OBRA = `
    <rect x="20" y="20" width="120" height="104" fill="#E4D8C6"/>
    <g stroke="#A88E6E" stroke-width="3"><path d="M26 20v102M74 20v102M122 20v102M20 52h120M20 88h120"/></g>
    <g stroke="#C7AE8C" stroke-width="2"><path d="M26 52l48 36M74 52l48 36M26 88l48 34"/></g>
    <rect x="34" y="60" width="92" height="20" rx="3" fill="#E8A93B" transform="rotate(-6 80 70)"/>
    <text x="80" y="74" text-anchor="middle" font-family="Figtree, sans-serif" font-size="11" font-weight="800" letter-spacing="1.4" fill="#2A1F17" transform="rotate(-6 80 70)">EM BREVE</text>
    ${CALCADA}`;

export const FACHADAS: Readonly<Record<string, AparenciaDoTema>> = {
  cafe: CAFE,
  restaurante: RESTAURANTE,
  saude: SAUDE,
  trabalho: TRABALHO,
};

/** A aparência do tema, ou a da loja genérica quando o tema não tem fachada registrada. */
export function aparenciaDoTema(codigo: string): AparenciaDoTema {
  return Object.hasOwn(FACHADAS, codigo) ? FACHADAS[codigo] : GENERICA;
}

export function temFachadaPropria(codigo: string): boolean {
  return Object.hasOwn(FACHADAS, codigo);
}

let contador = 0;

/** O `<svg>` decorativo da fachada do tema (`aria-hidden`: o nome do tema sempre aparece em texto ao lado). */
export function montarFachada(codigo: string, classe = 'fachada'): string {
  const id = `listras-${++contador}`;
  return `<svg class="${classe}" viewBox="0 0 160 130" aria-hidden="true" focusable="false">${aparenciaDoTema(codigo).desenho(id)}</svg>`;
}

/** O `<svg>` do prédio em obra (próximo nível ainda sem conteúdo). */
export function montarObra(classe = 'fachada'): string {
  return `<svg class="${classe}" viewBox="0 0 160 130" aria-hidden="true" focusable="false">${DESENHO_DA_OBRA}</svg>`;
}
