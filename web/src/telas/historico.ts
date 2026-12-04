import type { Historico, HistoriaJogada } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { aparenciaDoTema, montarFachada } from './fachadas';
import { montarNavegacao } from './navegacao';

const FUSO = 'America/Sao_Paulo';
/** "2026-11-07": chave do dia no fuso de Brasília, para agrupar as jogadas. */
const CHAVE_DO_DIA = new Intl.DateTimeFormat('en-CA', { year: 'numeric', month: '2-digit', day: '2-digit', timeZone: FUSO });
const DIA_DA_SEMANA = new Intl.DateTimeFormat('pt-BR', { weekday: 'short', timeZone: FUSO });
const DIA_E_MES = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'short', timeZone: FUSO });
const DATA_COMPLETA = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: FUSO });

interface JogadaDoTema extends HistoriaJogada {
  codigoDoTema: string;
  nomeDoTema: string;
}

const semPonto = (texto: string) => texto.replace(/\./g, '');

/** "Hoje", "Ontem", "sáb, 7 nov" ou, em outro ano, "07/11/2025" — sempre no horário de Brasília. */
export function rotuloDoDia(data: Date, agora: Date): string {
  const chave = CHAVE_DO_DIA.format(data);
  if (chave === CHAVE_DO_DIA.format(agora)) return 'Hoje';
  if (chave === CHAVE_DO_DIA.format(new Date(agora.getTime() - 24 * 60 * 60 * 1000))) return 'Ontem';
  if (chave.slice(0, 4) !== CHAVE_DO_DIA.format(agora).slice(0, 4)) return DATA_COMPLETA.format(data);
  return `${semPonto(DIA_DA_SEMANA.format(data))}, ${semPonto(DIA_E_MES.format(data).replace(' de ', ' '))}`;
}

function montarJogada(jogada: JogadaDoTema): string {
  const acerto = jogada.totalDeInteracoes === 0 ? 0 : Math.round((jogada.acertos / jogada.totalDeInteracoes) * 100);
  const { cor, ceu } = aparenciaDoTema(jogada.codigoDoTema);
  return `
      <li>
        <a class="jogada" href="/historia.html?id=${jogada.historiaId}" style="--cor-do-tema:${cor};--ceu-do-tema:${ceu}">
          <span class="jogada-ilus">${montarFachada(jogada.codigoDoTema)}</span>
          <span class="jogada-texto">
            <b>${escaparHtml(jogada.titulo)}</b>
            <small>${escaparHtml(jogada.nomeDoTema)} · ${jogada.acertos}/${jogada.totalDeInteracoes} acertos</small>
            <span class="rejogar">${ICONES.reforco}Jogar de novo</span>
          </span>
          <span class="jogada-nota"><b>${acerto}%</b><small>+${jogada.xpGanho} XP</small></span>
        </a>
      </li>`;
}

function montarResumo(jogadas: JogadaDoTema[]): string {
  const acertos = jogadas.reduce((soma, jogada) => soma + jogada.acertos, 0);
  const total = jogadas.reduce((soma, jogada) => soma + jogada.totalDeInteracoes, 0);
  const xp = jogadas.reduce((soma, jogada) => soma + jogada.xpGanho, 0);
  return `
      <dl class="resumo-do-historico">
        <div><dt>${jogadas.length === 1 ? 'história' : 'histórias'}</dt><dd>${jogadas.length}</dd></div>
        <div><dt>acerto médio</dt><dd>${total === 0 ? 0 : Math.round((acertos / total) * 100)}%</dd></div>
        <div><dt>XP</dt><dd>${xp}</dd></div>
      </dl>`;
}

/** As jogadas vêm agrupadas por tema; a tela mostra todas juntas, da mais recente para a mais antiga, agrupadas por dia. */
export function montarTelaDoHistorico(dados: Historico, agora = new Date(), nome?: string): string {
  const jogadas: JogadaDoTema[] = dados.temas
    .flatMap(tema => tema.historias.map(jogada => ({ ...jogada, codigoDoTema: tema.codigo, nomeDoTema: tema.nome })))
    .sort((a, b) => Date.parse(b.concluidaEm) - Date.parse(a.concluidaEm));

  const dias = new Map<string, JogadaDoTema[]>();
  for (const jogada of jogadas) {
    const rotulo = rotuloDoDia(new Date(jogada.concluidaEm), agora);
    dias.set(rotulo, [...(dias.get(rotulo) ?? []), jogada]);
  }

  const conteudo = jogadas.length === 0
    ? `<p class="vazio">Você ainda não jogou nenhuma história. <a href="/">Escolha um lugar da rua no início</a>.</p>`
    : `${montarResumo(jogadas)}
      ${[...dias].map(([rotulo, doDia]) => `
      <section class="dia">
        <h2>${rotulo}</h2>
        <ul class="jogadas">${doDia.map(montarJogada).join('')}</ul>
      </section>`).join('')}`;

  return `
    <main class="historico-pagina">
      <header class="titulo-da-pagina"><h1>Histórico</h1><p>Seus passeios pela Maple Street</p></header>
      ${conteudo}
    </main>
    ${montarNavegacao('historico', nome)}`;
}
