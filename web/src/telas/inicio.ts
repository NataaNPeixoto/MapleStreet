import type { Inicio, PersonagemResumo, ProximoNivel, TemaResumo } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { aparenciaDoTema } from './aparencia';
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

function montarAvatar(personagem: PersonagemResumo): string {
  return `<svg class="avatar" data-avatar="${escaparHtml(personagem.codigo)}" role="img" aria-label="${escaparHtml(personagem.nome)}"></svg>`;
}

function montarBarra(fracao: number, rotulo: string): string {
  const valor = Math.round(Math.min(1, Math.max(0, fracao)) * 100);
  return `<div class="barra" role="progressbar" aria-label="${escaparHtml(rotulo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}"><i style="width:${valor}%"></i></div>`;
}

function montarContinuar(continuar: NonNullable<Inicio['continuar']>): string {
  const href = `/historia.html?tema=${encodeURIComponent(continuar.codigoDoTema)}`;
  return `
    <a class="continuar" href="${href}">
      <span class="avatares">${continuar.personagens.map(montarAvatar).join('')}</span>
      <span class="continuar-texto">
        <b>Próxima: ${escaparHtml(continuar.nomeDoTema)}</b>
        <small>${escaparHtml(continuar.tituloDaHistoria)} · ${escaparHtml(juntarNomes(continuar.personagens.map(p => p.nome)))}</small>
      </span>
      <span class="botao-jogar">Jogar</span>
    </a>`;
}

function montarCardDeTema(tema: TemaResumo): string {
  const aparencia = aparenciaDoTema(tema.codigo);
  const fracao = tema.concluido ? 1 : tema.historiasConcluidas / Math.max(1, tema.minimoDeHistorias);
  const classes = ['tema', tema.concluido ? 'concluido' : '', tema.temHistoria ? '' : 'em-breve'].filter(Boolean).join(' ');
  const conteudo = `
      <span class="icone-do-tema" style="background:${aparencia.cor}" aria-hidden="true">${escaparHtml(aparencia.sigla)}</span>
      <b>${escaparHtml(tema.nome)}</b>
      ${montarBarra(fracao, `Progresso em ${tema.nome}`)}
      <small>${escaparHtml(descreverProgresso(tema))}</small>`;
  return tema.temHistoria
    ? `<li class="${classes}"><a class="tema-link" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}" title="${escaparHtml(tema.descricao)}">${conteudo}</a></li>`
    : `<li class="${classes}" aria-disabled="true">${conteudo}</li>`;
}

/** O próximo nível ainda não tem conteúdo: aparece "em breve", bloqueado ou liberado, sempre sem link. */
function montarProximoNivel(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  const nome = `${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}`;
  const texto = proximo.liberado
    ? `${nome} liberado — em breve`
    : `${nome} — em breve · conclua os ${nivel.totalDeTemas} temas do ${escaparHtml(nivel.codigo)}`;
  return `
      <h2 class="secao">Próximo nível</h2>
      <div class="tema ${proximo.liberado ? 'liberado' : 'bloqueado'}" aria-disabled="true"><span class="icone-do-tema" aria-hidden="true">${escaparHtml(proximo.codigo)}</span><b>${texto}</b></div>`;
}

export function montarTelaInicial(dados: Inicio): string {
  const { nivel } = dados;
  return `
    <header class="cabecalho">
      <span class="selo-nivel">${escaparHtml(nivel.codigo)}</span>
      <span class="ola">Olá, ${escaparHtml(dados.usuario.nome)}</span>
      <span class="pilula">${dados.xpTotal} XP</span>
      <span class="pilula">${dados.palavrasParaReforcar} para reforçar</span>
    </header>
    <main class="conteudo">
      ${dados.continuar ? montarContinuar(dados.continuar) : ''}
      <section class="cartao-nivel">
        <div class="linha"><b>Nível ${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}</b><small>${nivel.temasConcluidos} de ${nivel.totalDeTemas} temas concluídos</small></div>
        ${montarBarra(nivel.totalDeTemas === 0 ? 0 : nivel.temasConcluidos / nivel.totalDeTemas, `Progresso no nível ${nivel.codigo}`)}
      </section>
      <h2 class="secao">Temas do ${escaparHtml(nivel.codigo)}</h2>
      <ul class="temas">${dados.temas.map(montarCardDeTema).join('')}</ul>
      ${dados.proximoNivel ? montarProximoNivel(dados.proximoNivel, nivel) : ''}
    </main>
    ${montarNavegacao('inicio')}`;
}
