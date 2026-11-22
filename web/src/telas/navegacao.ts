import { ICONES } from '../util/icones';

export type Aba = 'inicio' | 'historico';

/**
 * Navegação principal. No celular é a barra fixa do rodapé (ícone + rótulo); a partir de 900 px vira a barra do
 * topo, com a marca "Idioma" à esquerda (ver `estilos.css`). A aba ativa leva `aria-current="page"`.
 */
export function montarNavegacao(ativa: Aba): string {
  const aba = (codigo: Aba, rotulo: string, href: string, icone: string) =>
    `<a class="aba${codigo === ativa ? ' ativa' : ''}" href="${href}"${codigo === ativa ? ' aria-current="page"' : ''}>${icone}<span>${rotulo}</span></a>`;
  return `<nav class="navegacao" aria-label="Navegação principal">
      <span class="marca">${ICONES.balao}Idioma</span>
      <div class="abas">${aba('inicio', 'Início', '/', ICONES.casa)}${aba('historico', 'Histórico', '/historico.html', ICONES.relogio)}</div>
    </nav>`;
}
