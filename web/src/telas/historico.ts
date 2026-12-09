import type { Historico, HistoriaJogada } from '../api/tipos';
import { lojaDoTema } from '../rua/lojas';
import { miniaturaDoTema, montarDefinicoesDaRua } from '../rua/predios';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { montarControles } from '../visual/controles';
import { montarMarca } from '../visual/marca';

const FUSO = 'America/Sao_Paulo';
/** "2026-11-07": chave do dia no fuso de Brasília, para agrupar as jogadas. */
const CHAVE_DO_DIA = new Intl.DateTimeFormat('en-CA', { year: 'numeric', month: '2-digit', day: '2-digit', timeZone: FUSO });
const DIA_DA_SEMANA = new Intl.DateTimeFormat('pt-BR', { weekday: 'short', timeZone: FUSO });
const DIA_E_MES = new Intl.DateTimeFormat('pt-BR', { day: 'numeric', month: 'short', timeZone: FUSO });
const DATA_COMPLETA = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', timeZone: FUSO });
const HORA_E_MINUTO = new Intl.DateTimeFormat('pt-BR', { hour: 'numeric', minute: '2-digit', hourCycle: 'h23', timeZone: FUSO });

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

/** "9h05", no horário de Brasília. */
export function horaDaJogada(data: Date): string {
  return HORA_E_MINUTO.format(data).replace(':', 'h');
}

/** Até 10 bolinhas de acerto/erro; acima disso, a conta em texto basta (o rótulo diz "3 de 4 certas"). */
function montarAcertos(jogada: JogadaDoTema): string {
  const total = jogada.totalDeInteracoes;
  const bolinhas = total <= 10 ? Array.from({ length: total }, (_, i) => `<i${i < jogada.acertos ? '' : ' class="x"'}></i>`).join('') : '';
  return `<span class="acertos" role="img" aria-label="${jogada.acertos} de ${total} certas">${bolinhas}<b aria-hidden="true">${jogada.acertos}/${total}</b></span>`;
}

function montarJogada(jogada: JogadaDoTema): string {
  const acerto = jogada.totalDeInteracoes === 0 ? 0 : Math.round((jogada.acertos / jogada.totalDeInteracoes) * 100);
  return `
          <li class="passeio" style="--cor-loja:${lojaDoTema(jogada.codigoDoTema).cor}">
            <div class="mini" aria-hidden="true">${miniaturaDoTema(jogada.codigoDoTema)}</div>
            <div class="info"><b>${escaparHtml(jogada.titulo)}</b><span>${escaparHtml(jogada.nomeDoTema)} · ${horaDaJogada(new Date(jogada.concluidaEm))}</span><small class="degrau-da-jogada"><span class="degrau-numero">Degrau ${jogada.degrau.ordem}<span class="sr-only">: </span></span>${escaparHtml(jogada.degrau.nome)}</small></div>
            <div class="linha2">
              ${montarAcertos(jogada)}
              <span class="nota">${acerto}%</span>
              <span class="xp-mini">+${jogada.xpGanho} XP</span>
              <a class="botao-pequeno" href="/historia.html?id=${jogada.historiaId}" aria-label="Jogar de novo: ${escaparHtml(jogada.titulo)}">${ICONES.reforco}Jogar de novo</a>
            </div>
          </li>`;
}

function montarPlacar(jogadas: JogadaDoTema[]): string {
  const acertos = jogadas.reduce((soma, jogada) => soma + jogada.acertos, 0);
  const total = jogadas.reduce((soma, jogada) => soma + jogada.totalDeInteracoes, 0);
  const xp = jogadas.reduce((soma, jogada) => soma + jogada.xpGanho, 0);
  return `
        <dl class="placar">
          <div><dt>${jogadas.length === 1 ? 'história' : 'histórias'}</dt><dd>${jogadas.length}</dd></div>
          <div><dt>de acerto</dt><dd>${total === 0 ? 0 : Math.round((acertos / total) * 100)}%</dd></div>
          <div><dt>XP ganho</dt><dd>${xp}</dd></div>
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

  const lista = jogadas.length === 0
    ? `<div class="vazio cartao"><h2>Nenhum passeio ainda</h2><p>As histórias jogadas aparecem aqui, com os acertos e o XP de cada uma.</p><a class="botao" href="/">Escolher uma loja na rua<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span></a></div>`
    : [...dias].map(([rotulo, doDia]) => `
        <section class="dia" aria-label="${rotulo}">
          <h2>${rotulo}</h2>
          <ol>${doDia.map(montarJogada).join('')}</ol>
        </section>`).join('');

  return `
    ${montarDefinicoesDaRua()}
    <header class="topo-pagina sobre-papel">
      ${montarMarca('/', 'Maple Street, voltar para a rua')}
      <span class="espaco"></span>
      ${montarControles({ pagina: 'historico', nome })}
    </header>
    <main class="historico-envelope" aria-labelledby="titulo-historico">
      <aside class="historico-cabeca">
        <span class="olho olho-pagina">Caderninho da rua</span>
        <h1 id="titulo-historico">Seus passeios</h1>
        <p>Tudo o que já aconteceu na Maple Street — e cada história pode ser jogada de novo.</p>
        ${jogadas.length ? montarPlacar(jogadas) : ''}
      </aside>
      <div class="dias">${lista}</div>
    </main>`;
}
