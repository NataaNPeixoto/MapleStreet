import type { Bracos, FichaDePersonagem, Lado } from './tipos';

export const LARGURA_DA_CENA = 360;
export const ALTURA_DA_CENA = 570;
export const ALTURA_DO_OMBRO = 262;
const CHAO = 552;

const BOCA = `
  <g data-parte="boca" fill="#7A2E2E" stroke="#7A3B2E" stroke-width="4" stroke-linecap="round" stroke-linejoin="round">
    <path data-boca="repouso" d="M170 210 Q180 217 190 210" fill="none"/>
    <path data-boca="sorrisoTorto" d="M169 212 Q182 215 192 206" fill="none" opacity="0"/>
    <g data-boca="sorriso" opacity="0" stroke="none"><path d="M162 204 Q180 236 198 204 Q180 209 162 204 Z"/><path d="M166 205 Q180 210 194 205 L193 209 Q180 214 167 209 Z" fill="#fff"/><ellipse cx="180" cy="223" rx="8" ry="4" fill="#E8737A"/></g>
    <path data-boca="tristeza" d="M170 217 Q180 208 190 217" fill="none" opacity="0"/>
    <path data-boca="duvida" d="M171 214 Q177 210 182 214 Q187 217 191 212" fill="none" opacity="0"/>
    <ellipse data-boca="espanto" cx="180" cy="215" rx="7" ry="9" stroke="none" opacity="0"/>
    <path data-boca="visema-X" d="M171 212 L189 212" fill="none" opacity="0"/>
    <g data-boca="visema-A" opacity="0" stroke="none"><ellipse cx="180" cy="213" rx="10" ry="9"/><ellipse cx="180" cy="218" rx="6" ry="2.5" fill="#E8737A"/></g>
    <ellipse data-boca="visema-E" cx="180" cy="212" rx="12" ry="5" stroke="none" opacity="0"/>
    <ellipse data-boca="visema-O" cx="180" cy="213" rx="7" ry="8.5" stroke="none" opacity="0"/>
    <ellipse data-boca="visema-U" cx="180" cy="213" rx="4.5" ry="5.5" stroke="none" opacity="0"/>
    <g data-boca="visema-F" opacity="0" stroke="none"><ellipse cx="180" cy="213" rx="10" ry="4"/><rect x="173" y="209" width="14" height="3.5" rx="1" fill="#fff"/></g>
    <ellipse data-boca="visema-L" cx="180" cy="213" rx="8" ry="5.5" stroke="none" opacity="0"/>
  </g>`;

function montarOlho(prefixo: string, lado: Lado, centroX: number, corDaPalpebra: string): string {
  return `
    <g data-parte="olho-${lado}"><g clip-path="url(#${prefixo}-recorte-olho-${lado})">
      <ellipse cx="${centroX}" cy="172" rx="15" ry="17" fill="#fff"/>
      <g data-parte="pupila"><circle cx="${centroX}" cy="174" r="11" fill="#2A1A14"/><circle cx="${centroX + 4}" cy="169" r="3.5" fill="#fff"/><circle cx="${centroX - 4}" cy="179" r="1.5" fill="#fff" opacity=".8"/></g>
      <rect data-parte="palpebra" x="${centroX - 18}" y="154" width="36" height="36" fill="${corDaPalpebra}"/>
    </g></g>`;
}

function montarBraco(lado: Lado, ombroX: number, bracos: Bracos, corDaPele: string, corDaMao: string): string {
  const largura = bracos.largura;
  const larguraDoAntebraco = largura - 2;
  const corDoBraco = bracos.mangaLonga ? bracos.manga : corDaPele;
  const punho = bracos.mangaLonga
    ? `<rect x="${ombroX - largura / 2}" y="364" width="${largura}" height="12" rx="5" fill="${bracos.punho ?? bracos.manga}"/>`
    : '';
  const dedo = lado === 'esquerdo'
    ? `<rect data-parte="dedo" x="${ombroX - 3}" y="388" width="6" height="13" rx="3" fill="${corDaMao}" opacity="0"/>`
    : '';
  return `
    <g data-parte="braco-${lado}">
      <rect x="${ombroX - largura / 2}" y="${ALTURA_DO_OMBRO}" width="${largura}" height="64" rx="${largura / 2}" fill="${corDoBraco}"/>
      <g data-parte="antebraco-${lado}">
        <rect x="${ombroX - larguraDoAntebraco / 2}" y="318" width="${larguraDoAntebraco}" height="${bracos.mangaLonga ? 56 : 66}" rx="${larguraDoAntebraco / 2}" fill="${corDoBraco}"/>
        ${punho}${dedo}
        <circle cx="${ombroX}" cy="384" r="12" fill="${corDaMao}"/>
      </g>
      <rect x="${ombroX - (largura + 6) / 2}" y="250" width="${largura + 6}" height="${bracos.mangaLonga ? 30 : 36}" rx="12" fill="${bracos.manga}"/>
    </g>`;
}

/** Conteúdo do `<svg>` de um personagem (viewBox 0 0 360 570). O prefixo isola os ids de cada personagem na página. */
export function montarMarcacaoDoPersonagem(ficha: FichaDePersonagem, prefixo: string): string {
  const { pele, camadas, sobrancelha, bracos } = ficha;
  const escala = ficha.escala ?? 1;
  const [ombroEsquerdo, ombroDireito] = bracos.ombros;
  return `
    <defs>
      <clipPath id="${prefixo}-recorte-olho-esquerdo"><ellipse cx="152" cy="172" rx="15" ry="17"/></clipPath>
      <clipPath id="${prefixo}-recorte-olho-direito"><ellipse cx="208" cy="172" rx="15" ry="17"/></clipPath>
    </defs>
    <ellipse data-parte="sombra" cx="180" cy="${CHAO}" rx="${90 * escala}" ry="9" fill="rgba(90,60,40,.14)"/>
    <g transform="translate(180 ${CHAO}) scale(${escala}) translate(-180 -${CHAO})">
      <g data-parte="corpo">
        <g data-parte="pernas">${camadas.pernas}</g>
        <g data-parte="tronco-superior">
          ${camadas.costas ?? ''}${camadas.tronco}
          <rect x="168" y="230" width="24" height="18" rx="6" fill="${pele.pescoco}"/>
          ${camadas.frenteDoTronco ?? ''}
          <g data-parte="cabeca">
            ${camadas.nuca ?? ''}
            ${camadas.rosto ?? `<ellipse cx="180" cy="172" rx="70" ry="72" fill="${pele.base}"/>`}
            <circle cx="111" cy="182" r="11" fill="${pele.orelha}"/><circle cx="249" cy="182" r="11" fill="${pele.orelha}"/>
            ${camadas.brincos ?? ''}
            <ellipse cx="140" cy="200" rx="12" ry="7" fill="${pele.bochecha}" opacity="${pele.opacidadeDaBochecha}"/>
            <ellipse cx="220" cy="200" rx="12" ry="7" fill="${pele.bochecha}" opacity="${pele.opacidadeDaBochecha}"/>
            ${camadas.sobRosto ?? ''}
            ${montarOlho(prefixo, 'esquerdo', 152, pele.palpebra)}${montarOlho(prefixo, 'direito', 208, pele.palpebra)}
            <path d="M176 192 Q180 196 184 192" fill="none" stroke="${pele.nariz}" stroke-width="3" stroke-linecap="round"/>
            ${BOCA}
            ${camadas.cabeloFrontal ?? ''}
            <path data-parte="sobrancelha-esquerda" d="M137 146 Q151 138 166 145" fill="none" stroke="${sobrancelha.cor}" stroke-width="${sobrancelha.espessura}" stroke-linecap="round"/>
            <path data-parte="sobrancelha-direita" d="M194 145 Q209 138 223 146" fill="none" stroke="${sobrancelha.cor}" stroke-width="${sobrancelha.espessura}" stroke-linecap="round"/>
            ${camadas.sobreRosto ?? ''}
          </g>
          ${montarBraco('esquerdo', ombroEsquerdo, bracos, pele.base, pele.orelha)}
          ${montarBraco('direito', ombroDireito, bracos, pele.base, pele.orelha)}
          <text data-parte="efeito-duvida" x="262" y="122" font-size="46" font-weight="900" fill="#8E5BB5" opacity="0" font-family="Nunito, Segoe UI, sans-serif">?</text>
          <g data-parte="efeito-espanto" opacity="0" stroke="#8E5BB5" stroke-width="5" stroke-linecap="round"><path d="M262 92 L272 76"/><path d="M270 104 L288 96"/><path d="M272 118 L290 120"/></g>
        </g>
      </g>
      <g data-parte="confete"></g>
    </g>`;
}
