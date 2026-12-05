import type { Inicio, PersonagemResumo, ProximoNivel, TemaResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { aparenciaDoTema, montarFachada, montarObra } from './fachadas';
import { montarNavegacao } from './navegacao';

const porcentagem = (valor: number) => `${Math.round(valor * 100)}%`;

export function descreverProgresso(tema: TemaResumo): string {
  if (!tema.temHistoria) return 'Em breve';
  if (tema.concluido) return `Concluído · ${porcentagem(tema.acertoMedio ?? 1)}`;
  if (tema.historiasConcluidas === 0) return 'Nenhuma ainda';
  return `${tema.historiasConcluidas}/${tema.minimoDeHistorias} · ${porcentagem(tema.acertoMedio ?? 0)} de acerto`;
}

/** "Lia", "Lia e Marcus", "Lia, Maya e Mrs. Carter". */
export function juntarNomes(nomes: string[]): string {
  if (nomes.length <= 1) return nomes.join('');
  return `${nomes.slice(0, -1).join(', ')} e ${nomes.at(-1)}`;
}

/** Quanto do tema já foi feito (0 a 1): histórias concluídas sobre o mínimo, ou 1 quando concluído. */
function fracaoDoTema(tema: TemaResumo): number {
  return tema.concluido ? 1 : Math.min(1, tema.historiasConcluidas / Math.max(1, tema.minimoDeHistorias));
}

/** Variáveis CSS com a cor e o "céu" do tema (valores do registro de fachadas, nunca da API). */
function coresDoTema(codigo: string): string {
  const { cor, ceu } = aparenciaDoTema(codigo);
  return `--cor-do-tema:${cor};--ceu-do-tema:${ceu}`;
}

function montarAvatar(personagem: PersonagemResumo): string {
  return `<svg class="avatar" data-avatar="${escaparHtml(personagem.codigo)}" role="img" aria-label="${escaparHtml(personagem.nome)}"></svg>`;
}

function montarBarra(fracao: number, rotulo: string): string {
  const valor = Math.round(Math.min(1, Math.max(0, fracao)) * 100);
  return `<div class="barra" role="progressbar" aria-label="${escaparHtml(rotulo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}"><i style="width:${valor}%"></i></div>`;
}

function montarChips(dados: Inicio): string {
  return `
      <div class="chips">
        <span class="chip chip-nivel">${escaparHtml(dados.nivel.codigo)} · ${escaparHtml(dados.nivel.nome)}</span>
        <span class="chip">${ICONES.brilho}${dados.xpTotal} XP</span>
        <span class="chip chip-reforco">${ICONES.reforco}${dados.palavrasParaReforcar} para reforçar</span>
      </div>`;
}

/** Aviso discreto de que a reserva está preparando a próxima história do tema (pontos animados). */
export function montarPreparando(preparando: boolean): string {
  if (!preparando) return '';
  return '<span class="preparando"><span class="preparando-pontos" aria-hidden="true"><i></i><i></i><i></i></span>Preparando uma história nova…</span>';
}

function montarContinuar(continuar: NonNullable<Inicio['continuar']>, temas: TemaResumo[]): string {
  const href = `/historia.html?tema=${encodeURIComponent(continuar.codigoDoTema)}`;
  const descricao = temas.find(tema => tema.codigo === continuar.codigoDoTema)?.descricao;
  return `
    <a class="continuar" href="${href}" style="${coresDoTema(continuar.codigoDoTema)}">
      <span class="continuar-ilus">${montarFachada(continuar.codigoDoTema)}</span>
      <span class="continuar-texto">
        <small>Continuar · ${escaparHtml(continuar.nomeDoTema)}</small>
        <b>${escaparHtml(continuar.tituloDaHistoria)}</b>
        ${montarPreparando(continuar.preparandoHistoria)}
        ${descricao ? `<span class="continuar-descricao">${escaparHtml(descricao)}</span>` : ''}
        <span class="continuar-acoes">
          <span class="quem"><span class="avatares">${continuar.personagens.map(montarAvatar).join('')}</span>${escaparHtml(juntarNomes(continuar.personagens.map(p => p.nome)))}</span>
          <span class="botao botao-jogar">${ICONES.play}Jogar</span>
        </span>
      </span>
    </a>`;
}

function montarSelo(tema: TemaResumo): string {
  if (tema.concluido) return `<span class="selo selo-concluido">${ICONES.check}Concluído</span>`;
  if (tema.temHistoria && tema.historiasConcluidas === 0) return '<span class="selo selo-nova">Nova</span>';
  return '';
}

function montarLoja(tema: TemaResumo): string {
  const classes = ['loja', tema.concluido ? 'concluido' : '', tema.temHistoria ? '' : 'em-breve'].filter(Boolean).join(' ');
  const conteudo = `
        <span class="loja-ilus">${montarFachada(tema.codigo)}</span>
        ${montarSelo(tema)}
        <span class="loja-corpo">
          <b>${escaparHtml(tema.nome)}</b>
          ${montarBarra(fracaoDoTema(tema), `Progresso em ${tema.nome}`)}
          <small>${escaparHtml(descreverProgresso(tema))}</small>
          ${montarPreparando(tema.temHistoria && tema.preparandoHistoria)}
        </span>`;
  return tema.temHistoria
    ? `<li class="${classes}" style="${coresDoTema(tema.codigo)}"><a class="loja-link" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}" title="${escaparHtml(tema.descricao)}">${conteudo}</a></li>`
    : `<li class="${classes}" style="${coresDoTema(tema.codigo)}" aria-disabled="true"><span class="loja-link">${conteudo}</span></li>`;
}

/** Barra do nível em segmentos, um por tema, cada um na cor do tema e preenchido conforme o progresso nele. */
function montarNivel(dados: Inicio): string {
  const { nivel } = dados;
  const valor = Math.round((nivel.totalDeTemas === 0 ? 0 : nivel.temasConcluidos / nivel.totalDeTemas) * 100);
  const segmentos = dados.temas
    .map(tema => `<i style="--fracao:${Math.round(fracaoDoTema(tema) * 100)}%;--cor-do-tema:${aparenciaDoTema(tema.codigo).cor}"></i>`)
    .join('');
  return `
      <section class="cartao-nivel">
        <div class="linha"><h2>Nível ${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}</h2><small>${nivel.temasConcluidos} de ${nivel.totalDeTemas} lugares concluídos</small></div>
        <div class="segmentos" role="progressbar" aria-label="Progresso no nível ${escaparHtml(nivel.codigo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}">${segmentos}</div>
      </section>`;
}

/** O próximo nível ainda não tem conteúdo: um prédio em obra, bloqueado ou liberado, sempre sem link. */
function montarProximoNivel(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  const texto = proximo.liberado
    ? 'Liberado — em breve'
    : `Em breve · conclua os ${nivel.totalDeTemas} lugares do ${escaparHtml(nivel.codigo)}`;
  return `
      <section class="proximo-nivel ${proximo.liberado ? 'liberado' : 'bloqueado'}" aria-disabled="true">
        ${montarObra()}
        <div><small class="rotulo">Próximo nível</small><b>${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</b><span>${texto}</span></div>
      </section>`;
}

export function montarTelaInicial(dados: Inicio): string {
  const { nivel } = dados;
  return `
    <main class="inicio">
      <header class="saudacao">
        <span class="placa" aria-hidden="true">MAPLE ST.</span>
        <h1>Olá, ${escaparHtml(dados.usuario.nome)}! <em>Bora passear?</em></h1>
        ${montarChips(dados)}
      </header>
      ${dados.continuar ? montarContinuar(dados.continuar, dados.temas) : ''}
      <div class="lado">
        ${montarNivel(dados)}
        ${dados.proximoNivel ? montarProximoNivel(dados.proximoNivel, nivel) : ''}
      </div>
      <section class="rua">
        <div class="secao"><h2>A rua do ${escaparHtml(nivel.codigo)}</h2><span>${dados.temas.length} ${dados.temas.length === 1 ? 'lugar' : 'lugares'}</span></div>
        <ul class="lojas">${dados.temas.map(montarLoja).join('')}</ul>
      </section>
    </main>
    ${montarNavegacao('inicio', dados.usuario.nome)}`;
}
