import type { DegrauDoTema, Inicio, ProximoNivel, TemaResumo } from '../api/tipos';
import { CenaDaRua, montarCena, type RotuloDoLugar } from '../rua/cena';
import { comporRua, type LugarNaRua, type Rua } from '../rua/composicao';
import { lojaDoTema } from '../rua/lojas';
import { moradoresDaRua, VidaDosMoradores } from '../rua/moradores';
import { montarDefinicoesDaRua } from '../rua/predios';
import { escaparHtml } from '../util/html';
import { rotuloDoDegrau } from '../util/degraus';
import { ICONES } from '../util/icones';
import { ligarControles, montarControles } from '../visual/controles';
import { formatarRelogio, HORAS, type Hora, type ModoDaHora, type RelogioDaRua } from '../visual/hora';
import { montarMarca } from '../visual/marca';
import { prefereMovimentoReduzido } from './elenco-animado';
import { montarAvatares } from './avatares';
import type { Personagem } from '../personagens/personagem';

const porcentagem = (valor: number) => `${Math.round(valor * 100)}%`;

/** O degrau atual do lugar (o primeiro não concluído); nulo com o lugar concluído. */
export function degrauAtual(tema: TemaResumo): DegrauDoTema | null {
  if (tema.concluido) return null;
  return tema.degraus.find(degrau => degrau.atual) ?? tema.degraus.find(degrau => degrau.ordem === tema.degrauAtual) ?? null;
}

/** A média de acerto do lugar: a média das médias dos degraus jogados (nula sem nenhuma). */
function acertoDoLugar(tema: TemaResumo): number | null {
  const medias = tema.degraus.map(degrau => degrau.acertoMedio).filter((media): media is number => media !== null);
  return medias.length ? medias.reduce((soma, media) => soma + media, 0) / medias.length : null;
}

/** O progresso do degrau atual ("1/2 · 85% de acerto"), ou o estado do lugar (em breve, concluído). */
export function descreverProgresso(tema: TemaResumo): string {
  if (!tema.temHistoria) return 'Em breve';
  const atual = degrauAtual(tema);
  if (!atual) {
    const acerto = acertoDoLugar(tema);
    return acerto === null ? 'Concluído' : `Concluído · ${porcentagem(acerto)}`;
  }
  if (atual.historiasConcluidas === 0) return 'Nenhuma ainda';
  return `${atual.historiasConcluidas}/${atual.minimoDeHistorias} · ${porcentagem(atual.acertoMedio ?? 0)} de acerto`;
}

/** "Degrau 2 de 3 · Escolher" (o degrau atual) ou, com o lugar concluído, "Os 3 degraus concluídos". */
export function descreverDegrau(tema: TemaResumo): string {
  const atual = degrauAtual(tema);
  if (atual) return rotuloDoDegrau(atual, tema.degraus.length);
  return tema.degraus.length === 1 ? 'O degrau concluído' : `Os ${tema.degraus.length} degraus concluídos`;
}

/** "Lia", "Lia e Marcus", "Lia, Maya e Mrs. Carter". */
export function juntarNomes(nomes: string[]): string {
  if (nomes.length <= 1) return nomes.join('');
  return `${nomes.slice(0, -1).join(', ')} e ${nomes.at(-1)}`;
}

/** Quanto do degrau já foi feito (0 a 1): histórias concluídas sobre o mínimo, ou 1 quando concluído. */
function fracaoDoDegrau(degrau: DegrauDoTema): number {
  return degrau.concluido ? 1 : Math.min(1, degrau.historiasConcluidas / Math.max(1, degrau.minimoDeHistorias));
}

/**
 * Quanto do lugar já foi feito (0 a 1): cada degrau vale o mesmo. Só chega a 1 com o lugar concluído (um degrau
 * com o mínimo de histórias mas sem o acerto mínimo ainda não conta como inteiro).
 */
export function fracaoDoTema(tema: TemaResumo): number {
  if (tema.concluido) return 1;
  if (tema.degraus.length === 0) return 0;
  const soma = tema.degraus.reduce((total, degrau) => total + fracaoDoDegrau(degrau), 0);
  return Math.min(0.99, soma / tema.degraus.length);
}

/** Aviso discreto de que a reserva está preparando a próxima história do tema (pontos animados). */
export function montarPreparando(preparando: boolean): string {
  if (!preparando) return '';
  return '<span class="preparando"><span class="preparando-pontos" aria-hidden="true"><i></i><i></i><i></i></span>Preparando uma história nova…</span>';
}

const SETA = `<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span>`;

// ---------------------------------------------------------------- saudação

const SAUDACOES: Record<Hora, (nome: string) => string> = {
  manha: nome => `Bom dia, ${nome}! <em>O Marcus já passou o café.</em>`,
  tarde: nome => `Boa tarde, ${nome}. <em>A rua tá cheia de conversa.</em>`,
  entardecer: nome => `O sol tá indo embora, ${nome}. <em>Cabe mais uma história?</em>`,
  noite: nome => `Boa noite, ${nome}. <em>O Bistro acendeu as velas.</em>`,
};

/** A saudação do topo da rua, pela hora (o nome vem da API e é escapado). */
/** O nome de usuário costuma vir em minúsculas ("natan"); na saudação ele aparece com a inicial maiúscula. */
export function nomeParaSaudacao(nome: string): string {
  return nome.charAt(0).toLocaleUpperCase('pt-BR') + nome.slice(1);
}

export function montarSaudacao(nome: string, hora: Hora): string {
  return SAUDACOES[hora](escaparHtml(nomeParaSaudacao(nome)));
}

/** "Maple Street · 7h40" no automático; "Maple Street · noite" quando a hora foi escolhida no seletor. */
export function textoDoRelogio(modo: ModoDaHora, hora: Hora, agora: Date): string {
  return `Maple Street · ${modo === 'auto' ? formatarRelogio(agora) : HORAS[hora].rotulo.toLowerCase()}`;
}

// ---------------------------------------------------------------- cartões do balcão

/** "Concluído" só com o lugar inteiro; "Nova" num lugar ainda não jogado; "Degrau novo" quando um degrau acaba de abrir. */
function montarSelo(tema: TemaResumo): string {
  if (tema.concluido) return `<span class="selo selo-concluido">${ICONES.check}Concluído</span>`;
  if (!tema.temHistoria) return '';
  if (tema.degraus.every(degrau => degrau.historiasConcluidas === 0)) return '<span class="selo selo-nova">Nova</span>';
  const atual = degrauAtual(tema);
  if (atual && atual.ordem > 1 && atual.historiasConcluidas === 0) return '<span class="selo selo-nova">Degrau novo</span>';
  return '';
}

/** O estado de cada degrau, em texto (os marcadores não dependem só da cor). */
const ESTADO_DO_DEGRAU = { concluido: 'feito', atual: 'agora', bloqueado: 'fechado' } as const;

function estadoDoDegrau(degrau: DegrauDoTema): keyof typeof ESTADO_DO_DEGRAU {
  if (degrau.concluido) return 'concluido';
  return degrau.atual ? 'atual' : 'bloqueado';
}

/** "do Café", "da Saúde e farmácia". */
function doLugar(tema: TemaResumo): string {
  return `${tema.codigo === 'saude' ? 'da' : 'do'} ${tema.nome}`;
}

/**
 * A escadinha do lugar: um degrau por etapa, subindo da esquerda para a direita. Cada um traz o estado em texto
 * ("feito", "agora", "fechado") além do ícone (✓, o número, o cadeado) e da cor; o atual tem `aria-current="step"`.
 */
export function montarDegraus(tema: TemaResumo): string {
  if (tema.degraus.length === 0) return '';
  const degraus = tema.degraus.map(degrau => {
    const estado = estadoDoDegrau(degrau);
    const marca = estado === 'concluido' ? ICONES.check : estado === 'bloqueado' ? ICONES.cadeado : `<b>${degrau.ordem}</b>`;
    return `<li class="degrau degrau-${estado}"${estado === 'atual' ? ' aria-current="step"' : ''}>`
      + `<span class="degrau-marca" aria-hidden="true">${marca}</span>`
      + `<span class="degrau-nome"><span class="sr-only">Degrau ${degrau.ordem}: </span>${escaparHtml(degrau.nome)}</span>`
      + `<span class="degrau-estado"><span class="sr-only">, </span>${ESTADO_DO_DEGRAU[estado]}</span></li>`;
  }).join('');
  return `<ol class="degraus" aria-label="Degraus ${escaparHtml(doLugar(tema))}">${degraus}</ol>`;
}

/** O trilho do degrau atual: um gomo por história do mínimo; todo cheio com o lugar concluído. */
function montarTrilho(tema: TemaResumo): string {
  const atual = degrauAtual(tema);
  const total = Math.max(1, atual?.minimoDeHistorias ?? tema.degraus.at(-1)?.minimoDeHistorias ?? 1);
  const feitas = atual ? Math.min(total, atual.historiasConcluidas) : total;
  const valor = atual ? Math.round(fracaoDoDegrau(atual) * 100) : 100;
  const rotulo = atual ? `Progresso no degrau ${atual.nome}` : `Progresso ${doLugar(tema)}`;
  return `<div class="trilho-progresso" role="progressbar" aria-label="${escaparHtml(rotulo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}">${Array.from({ length: total }, (_, i) => `<i${i < feitas ? ' class="cheio"' : ''}></i>`).join('')}</div>`;
}

function textoDoBotao(tema: TemaResumo): string {
  return tema.concluido ? 'Rever uma história' : lojaDoTema(tema.codigo).entrar;
}

/** O cartão do balcão com o tema escolhido: progresso real, voz da loja na hora do dia e o botão de entrar. */
export function montarCartaoDaLoja(tema: TemaResumo, dados: Inicio, hora: Hora): string {
  const loja = lojaDoTema(tema.codigo);
  const sugerido = dados.continuar?.codigoDoTema === tema.codigo ? dados.continuar : null;
  const titulo = sugerido?.tituloDaHistoria ?? tema.descricao;
  const voz = loja.voz ? loja.voz[hora] : tema.descricao;
  const elenco = tema.personagens;
  const acao = tema.temHistoria
    ? `<a class="botao" href="/historia.html?tema=${encodeURIComponent(tema.codigo)}">${textoDoBotao(tema)}${SETA}</a>`
    : '<span class="botao" aria-disabled="true">Em breve</span>';
  return `
        <div class="faixa"><span>${escaparHtml(tema.nome)}</span>${montarSelo(tema)}</div>
        <h2>${escaparHtml(titulo)}</h2>
        <p class="voz">${escaparHtml(voz)}</p>
        ${montarPreparando(tema.temHistoria && (sugerido?.preparandoHistoria || tema.preparandoHistoria))}
        ${tema.temHistoria && tema.degraus.length ? `<div class="subida">
          <p class="subida-titulo">${escaparHtml(descreverDegrau(tema))}</p>
          ${montarDegraus(tema)}
        </div>` : ''}
        <div class="linha-progresso">${montarTrilho(tema)}<span class="progresso-texto">${escaparHtml(descreverProgresso(tema))}</span></div>
        <div class="linha-acao">
          ${acao}
          ${elenco.length ? `<span class="elenco-mini"><span class="rostos">${elenco.map(p => `<svg class="avatar" data-avatar="${escaparHtml(p.codigo)}" role="img" aria-label="${escaparHtml(p.nome)}"></svg>`).join('')}</span>${escaparHtml(juntarNomes(elenco.map(p => p.nome)))}</span>` : ''}
        </div>`;
}

/** Texto do próximo nível: bloqueado ("conclua os N lugares") ou liberado, sempre "em breve". */
export function textoDoProximoNivel(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  return proximo.liberado
    ? 'Liberado — em breve. A obra ainda não terminou.'
    : `Em breve · conclua os ${nivel.totalDeTemas} lugares do ${nivel.codigo} e a obra abre.`;
}

/** O cartão do balcão quando a obra do próximo nível é tocada na rua. */
export function montarCartaoDaObra(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  return `
        <div class="faixa"><span>${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</span></div>
        <h2>Em obra, com capricho</h2>
        <p class="voz">O lote ao lado vai ganhar lugares novos para passear. A placa diz “em breve”.</p>
        <p class="progresso-texto">${escaparHtml(textoDoProximoNivel(proximo, nivel))}</p>
        <div class="linha-acao"><span class="botao" aria-disabled="true">${proximo.liberado ? 'Em breve' : `Abre depois do ${escaparHtml(nivel.codigo)}`}</span></div>`;
}

function montarNivel(dados: Inicio): string {
  const { nivel } = dados;
  const valor = Math.round((nivel.totalDeTemas === 0 ? 0 : nivel.temasConcluidos / nivel.totalDeTemas) * 100);
  const segmentos = dados.temas
    .map(tema => `<span style="--fracao:${Math.round(fracaoDoTema(tema) * 100)}%;--cor-loja:${lojaDoTema(tema.codigo).cor}"></span>`)
    .join('');
  return `
        <article class="cartao cartao-nivel">
          <h2>${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}</h2>
          <p>${nivel.temasConcluidos} de ${nivel.totalDeTemas} lugares concluídos.</p>
          <div class="lugares-nivel" role="progressbar" aria-label="Progresso no nível ${escaparHtml(nivel.codigo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}">${segmentos}</div>
          <div class="ficha-xp">
            <span class="xp">${dados.xpTotal} XP</span>
            <span class="reforco">${ICONES.reforco}${dados.palavrasParaReforcar} ${dados.palavrasParaReforcar === 1 ? 'palavra' : 'palavras'} para reforçar</span>
          </div>
        </article>`;
}

function montarObraNoBalcao(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  return `
        <article class="cartao cartao-obra ${proximo.liberado ? 'liberado' : 'bloqueado'}" aria-disabled="true">
          <svg class="cone" viewBox="0 0 46 56" aria-hidden="true" focusable="false"><path d="M8 50L19 6h8l11 44z" fill="#F07A2C"/><path d="M13 32h20l2 8H11zM16.5 18h13l1.6 7H15z" fill="#FFF6E6"/><rect x="2" y="48" width="42" height="7" rx="2" fill="#C85A1E"/></svg>
          <div><small class="olho">Próximo nível</small><h2>${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</h2><p>${escaparHtml(textoDoProximoNivel(proximo, nivel))}</p></div>
        </article>`;
}

// ---------------------------------------------------------------- a rua

/** O tema que o balcão mostra ao abrir: o sugerido (Continuar), senão o primeiro com história, senão o primeiro. */
export function temaInicial(dados: Inicio): TemaResumo | undefined {
  return dados.temas.find(t => t.codigo === dados.continuar?.codigoDoTema)
    ?? dados.temas.find(t => t.temHistoria)
    ?? dados.temas[0];
}

function rotularLugar(dados: Inicio): (lugar: LugarNaRua) => RotuloDoLugar | null {
  return lugar => {
    if (lugar.tipo === 'obra' && dados.proximoNivel) {
      const { codigo, nome } = dados.proximoNivel;
      return { rotulo: `Obra do ${escaparHtml(codigo)} · ${escaparHtml(nome)}, em breve`, tabuleta: `${escaparHtml(codigo)} · <b>em obra</b>` };
    }
    const tema = dados.temas.find(t => t.codigo === lugar.id);
    if (!tema) return null;
    const preparo = tema.temHistoria && tema.preparandoHistoria ? ', preparando uma história nova' : '';
    const atual = degrauAtual(tema);
    const placar = !tema.temHistoria ? 'em breve' : atual ? `degrau ${atual.ordem}/${tema.degraus.length}` : 'concluído';
    const degrau = tema.temHistoria && tema.degraus.length ? `, ${descreverDegrau(tema)}` : '';
    return {
      rotulo: `${escaparHtml(tema.nome)}${escaparHtml(degrau)}: ${escaparHtml(descreverProgresso(tema))}${preparo}. Mostrar no balcão`,
      tabuleta: `${escaparHtml(tema.nome)} · <b>${placar}</b>`,
    };
  };
}

export function comporRuaDoInicio(dados: Inicio): Rua {
  return comporRua(dados.temas.map(t => t.codigo), dados.proximoNivel?.codigo ?? null);
}

/** A tela da rua inteira (cena + balcão), na hora `hora`. Pura: o comportamento vem em `ligarTelaInicial`. */
export function montarTelaInicial(dados: Inicio, hora: Hora, modo: ModoDaHora = 'auto', agora = new Date()): string {
  const rua = comporRuaDoInicio(dados);
  const elenco = Object.fromEntries(dados.temas.map(t => [t.codigo, t.personagens.map(p => p.codigo)]));
  const inicial = temaInicial(dados);
  const hud = `
      <header class="hud">
        <div class="hud-topo">${montarMarca('/', 'Maple Street, início')}<span class="espaco"></span>${montarControles({ pagina: 'rua', nome: dados.usuario.nome })}</div>
        <h1 class="saudacao" id="saudacao"><span class="olho" data-relogio>${textoDoRelogio(modo, hora, agora)}</span><span data-saudacao>${montarSaudacao(dados.usuario.nome, hora)}</span></h1>
      </header>`;
  return `
    ${montarDefinicoesDaRua()}
    <main class="tela-rua" aria-labelledby="saudacao">
      ${montarCena(rua, moradoresDaRua(rua, elenco), { interativa: true, rotular: rotularLugar(dados), sobreOCeu: hud })}
      <section class="balcao" aria-label="O lugar escolhido e o seu progresso">
        <div class="balcao-grade">
          <article class="cartao cartao-loja" aria-live="polite" data-cartao-loja${inicial ? ` data-tema="${escaparHtml(inicial.codigo)}" style="--cor-loja:${lojaDoTema(inicial.codigo).cor};--cor-loja-txt:${lojaDoTema(inicial.codigo).corDoTexto}"` : ''}>
            ${inicial ? montarCartaoDaLoja(inicial, dados, hora) : '<p class="voz">A rua ainda não tem lugares abertos.</p>'}
          </article>
          ${montarNivel(dados)}
          ${dados.proximoNivel ? montarObraNoBalcao(dados.proximoNivel, dados.nivel) : ''}
        </div>
      </section>
    </main>
    <div class="aviso-flutuante" role="status" data-aviso></div>`;
}

export interface DependenciasDaRua {
  relogio: RelogioDaRua;
  aoSair: () => Promise<void>;
  movimentoReduzido?: boolean;
}

/**
 * Liga a rua já montada: cena (parallax, setas, arrastar), moradores, escolha da loja (abre a fachada e troca o
 * cartão do balcão), saudação e cartão que acompanham a hora, controles do topo e os avatares do cartão.
 */
export function ligarTelaInicial(raiz: HTMLElement, dados: Inicio, { relogio, aoSair, movimentoReduzido }: DependenciasDaRua): { escolher: (id: string) => void } {
  const reduzido = movimentoReduzido ?? prefereMovimentoReduzido();
  const rua = comporRuaDoInicio(dados);
  const cartao = raiz.querySelector<HTMLElement>('[data-cartao-loja]')!;
  const aviso = raiz.querySelector<HTMLElement>('[data-aviso]');
  let avatares: Personagem[] = [];
  let escolhido = cartao.dataset.tema ?? null;
  let temporizadorDoAviso: ReturnType<typeof setTimeout> | undefined;

  const avisar = (texto: string) => {
    if (!aviso) return;
    aviso.textContent = texto;
    aviso.classList.add('visivel');
    clearTimeout(temporizadorDoAviso);
    temporizadorDoAviso = setTimeout(() => aviso.classList.remove('visivel'), 4200);
  };

  const desenharCartao = () => {
    avatares.forEach(a => a.destruir());
    avatares = [];
    const hora = relogio.hora;
    if (escolhido === 'obra' && dados.proximoNivel) {
      cartao.style.setProperty('--cor-loja', '#E8A42A');
      cartao.style.setProperty('--cor-loja-txt', '#7A4E08');
      cartao.innerHTML = montarCartaoDaObra(dados.proximoNivel, dados.nivel);
      return;
    }
    const tema = dados.temas.find(t => t.codigo === escolhido);
    if (!tema) return;
    const loja = lojaDoTema(tema.codigo);
    cartao.style.setProperty('--cor-loja', loja.cor);
    cartao.style.setProperty('--cor-loja-txt', loja.corDoTexto);
    cartao.innerHTML = montarCartaoDaLoja(tema, dados, hora);
    avatares = montarAvatares(cartao);
  };

  const cena = new CenaDaRua(raiz.querySelector<HTMLElement>('.cena')!, rua, {
    movimentoReduzido: reduzido,
    aoEscolher: id => {
      escolhido = id;
      cena.abrir(id === 'obra' ? null : id);
      cartao.dataset.tema = id;
      desenharCartao();
      if (id === 'obra' && dados.proximoNivel) {
        avisar(dados.proximoNivel.liberado
          ? `O ${dados.proximoNivel.codigo} já foi liberado, mas a obra ainda não terminou. Em breve!`
          : `A obra do ${dados.proximoNivel.codigo} ainda está de capacete. Conclua os ${dados.nivel.totalDeTemas} lugares do ${dados.nivel.codigo} e ela abre.`);
      }
    },
  });
  if (escolhido) {
    cena.abrir(escolhido);
    requestAnimationFrame(() => cena.centralizar(escolhido!));
  }
  avatares = montarAvatares(cartao);

  const vida = new VidaDosMoradores(cena.elemento, relogio, reduzido);
  vida.iniciar();

  ligarControles(raiz, { relogio, aoSair });
  const relogioDoTopo = raiz.querySelector<HTMLElement>('[data-relogio]');
  const saudacao = raiz.querySelector<HTMLElement>('[data-saudacao]');
  let ultimaHora = relogio.hora;
  relogio.aoMudar((hora, modo) => {
    if (relogioDoTopo) relogioDoTopo.textContent = textoDoRelogio(modo, hora, new Date());
    if (saudacao) saudacao.innerHTML = montarSaudacao(dados.usuario.nome, hora);
    if (hora !== ultimaHora) {
      ultimaHora = hora;
      desenharCartao();
    }
  });

  return { escolher: id => cena.elemento.querySelector<HTMLButtonElement>(`button.predio[data-lugar="${CSS.escape(id)}"]`)?.click() };
}
