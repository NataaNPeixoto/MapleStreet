import type { Historia } from '../api/tipos';
import { lojaDoTema } from '../rua/lojas';
import { fachadaDoTema } from '../rua/predios';
import { escaparHtml } from '../util/html';

/** Temas cujo nome pede "da" ("da Saúde e farmácia"); os demais usam "do" ("do Café"). */
const TEMAS_FEMININOS = new Set(['saude']);

/** "do Café", "da Saúde e farmácia". */
export function doTema(tema: Historia['tema']): string {
  return `${TEMAS_FEMININOS.has(tema.codigo) ? 'da' : 'do'} ${tema.nome}`;
}

/** Título e texto do aviso de quem abre um tema cuja próxima história já jogou. */
export function textoDoAvisoDeRejogar(historia: Historia): { titulo: string; texto: string } {
  return historia.novaEmPreparo
    ? {
        titulo: 'Quase pronta!',
        texto: `A próxima história ${doTema(historia.tema)} está quase pronta. Quer jogar de novo esta enquanto isso?`,
      }
    : {
        titulo: 'Esta você já conhece',
        texto: 'Você já jogou esta história. Estamos preparando uma nova — quer jogar de novo esta enquanto isso?',
      };
}

/**
 * O aviso (diálogo modal) com a fachada da loja (a mesma da rua), o texto e os botões "Jogar de novo" e "Voltar à rua".
 * Fica por cima da tela da história, que não se mexe por baixo (o resto da tela fica `inert`).
 */
export function montarAvisoDeRejogar(historia: Historia): HTMLElement {
  const { titulo, texto } = textoDoAvisoDeRejogar(historia);
  const { cor } = lojaDoTema(historia.tema.codigo);
  const aviso = document.createElement('div');
  aviso.className = 'aviso-rejogar';
  aviso.setAttribute('role', 'dialog');
  aviso.setAttribute('aria-modal', 'true');
  aviso.setAttribute('aria-labelledby', 'aviso-rejogar-titulo');
  aviso.setAttribute('aria-describedby', 'aviso-rejogar-texto');
  aviso.innerHTML = `
    <div class="aviso-rejogar-cartao" style="--cor-da-loja:${cor}">
      <span class="aviso-rejogar-ilus">${fachadaDoTema(historia.tema.codigo)}</span>
      <div class="aviso-rejogar-corpo">
        <h2 id="aviso-rejogar-titulo">${escaparHtml(titulo)}</h2>
        <p id="aviso-rejogar-texto">${escaparHtml(texto)}</p>
        <div class="aviso-rejogar-acoes">
          <button type="button" class="botao aviso-rejogar-jogar">Jogar de novo</button>
          <a class="botao botao-ghost aviso-rejogar-voltar" href="/">Voltar à rua</a>
        </div>
      </div>
    </div>`;
  return aviso;
}
