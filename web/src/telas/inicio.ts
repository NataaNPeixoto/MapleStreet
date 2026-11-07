import type { Inicio, TemaResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';

function montarCardDeTema(tema: TemaResumo): string {
  const codigo = escaparHtml(tema.codigo);
  return `
    <li class="tema" data-tema="${codigo}">
      <a class="tema-link" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}">
        <h2>${escaparHtml(tema.nome)}</h2>
        <p>${escaparHtml(tema.descricao)}</p>
        <small>${escaparHtml(tema.personagens.map(p => p.nome).join(', '))} · mínimo de ${tema.minimoDeHistorias} histórias</small>
      </a>
    </li>`;
}

export function montarTelaInicial(dados: Inicio): string {
  return `
    <header class="cabecalho">
      <span class="selo-nivel">${escaparHtml(dados.nivel.codigo)}</span>
      <span>Olá, ${escaparHtml(dados.usuario.nome)}</span>
    </header>
    <main class="conteudo">
      <h1>Nível ${escaparHtml(dados.nivel.codigo)} · ${escaparHtml(dados.nivel.nome)}</h1>
      <ul class="temas">${dados.temas.map(montarCardDeTema).join('')}</ul>
    </main>`;
}
