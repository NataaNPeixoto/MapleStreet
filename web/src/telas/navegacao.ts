export type Aba = 'inicio' | 'historico';

export function montarNavegacao(ativa: Aba): string {
  const aba = (codigo: Aba, rotulo: string, href: string) =>
    `<a class="aba${codigo === ativa ? ' ativa' : ''}" href="${href}"${codigo === ativa ? ' aria-current="page"' : ''}>${rotulo}</a>`;
  return `<nav class="navegacao" aria-label="Navegação principal">${aba('inicio', 'Início', '/')}${aba('historico', 'Histórico', '/historico.html')}</nav>`;
}
