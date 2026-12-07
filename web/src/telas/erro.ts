import { escaparHtml } from '../util/html';
import { montarMarca } from '../visual/marca';

/** Página de erro das telas do app (API fora do ar): a marca, um título e a mensagem escapada. */
export function montarPaginaDeErro(titulo: string, mensagem: string): string {
  return `<main class="erro-pagina">
      ${montarMarca('/', 'Maple Street, início')}
      <h1>${escaparHtml(titulo)}</h1>
      <p>${escaparHtml(mensagem)}</p>
      <a class="botao" href="/">Tentar de novo</a>
    </main>`;
}
