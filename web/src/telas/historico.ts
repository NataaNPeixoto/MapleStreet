import type { Historico, HistoriaJogada } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { aparenciaDoTema } from './aparencia';
import { montarNavegacao } from './navegacao';

const FORMATO_DA_DATA = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: 'America/Sao_Paulo' });

function montarLinha(jogada: HistoriaJogada): string {
  const data = FORMATO_DA_DATA.format(new Date(jogada.concluidaEm));
  return `
    <li class="jogada">
      <div class="jogada-texto">
        <b>${escaparHtml(jogada.titulo)}</b>
        <small>${data} · ${jogada.acertos}/${jogada.totalDeInteracoes} acertos · +${jogada.xpGanho} XP</small>
      </div>
      <a class="botao-rejogar" href="/historia.html?id=${jogada.historiaId}">Jogar de novo</a>
    </li>`;
}

export function montarTelaDoHistorico(dados: Historico): string {
  const conteudo = dados.temas.length === 0
    ? `<p class="vazio">Você ainda não jogou nenhuma história. <a href="/">Escolha um tema no início</a>.</p>`
    : dados.temas.map(tema => `
        <section class="historico-do-tema">
          <h2><span class="icone-do-tema" style="background:${aparenciaDoTema(tema.codigo).cor}" aria-hidden="true">${escaparHtml(aparenciaDoTema(tema.codigo).sigla)}</span>${escaparHtml(tema.nome)}</h2>
          <ul class="jogadas">${tema.historias.map(montarLinha).join('')}</ul>
        </section>`).join('');
  return `
    <header class="cabecalho"><h1>Histórico</h1></header>
    <main class="conteudo">${conteudo}</main>
    ${montarNavegacao('historico')}`;
}
