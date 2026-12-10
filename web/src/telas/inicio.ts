import type { ResultadoDoAvanco } from '../api/cliente';
import type { DegrauDoTema, Inicio, NivelAvancado, NivelDoSeletor, ProximoNivel, TemaResumo } from '../api/tipos';
import { CenaDaRua, montarCena, type RotuloDoLugar } from '../rua/cena';
import { comporRua, estiloDoNivel, type EstiloDaRua, type LoteDoFim, type LugarNaRua, type Rua } from '../rua/composicao';
import { doLugar, lojaDoTema, vozDaLoja } from '../rua/lojas';
import { moradoresDaRua, VidaDosMoradores } from '../rua/moradores';
import { montarDefinicoesDaRua } from '../rua/predios';
import { escaparHtml } from '../util/html';
import { rotuloDoDegrau } from '../util/degraus';
import { ICONES } from '../util/icones';
import { protagonistaDoInicio } from '../util/protagonista';
import { ligarControles, montarControles } from '../visual/controles';
import { formatarRelogio, HORAS, type Hora, type ModoDaHora, type RelogioDaRua } from '../visual/hora';
import { montarMarca } from '../visual/marca';
import { prefereMovimentoReduzido } from './elenco-animado';
import { montarAvatares } from './avatares';
import { tocarMudanca } from './mudanca';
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

/** "Noah", "Lia e Marcus", "Lia, Maya e Mrs. Carter". */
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

const SAUDACOES: Record<EstiloDaRua, Record<Hora, (nome: string) => string>> = {
  rua: {
    manha: nome => `Bom dia, ${nome}! <em>O Marcus já passou o café.</em>`,
    tarde: nome => `Boa tarde, ${nome}. <em>A rua tá cheia de conversa.</em>`,
    entardecer: nome => `O sol tá indo embora, ${nome}. <em>Cabe mais uma história?</em>`,
    noite: nome => `Boa noite, ${nome}. <em>O Bistro acendeu as velas.</em>`,
  },
  avenida: {
    manha: nome => `Bom dia, ${nome}! <em>A Sofia já abriu a recepção do hotel.</em>`,
    tarde: nome => `Boa tarde, ${nome}. <em>A avenida não para um minuto.</em>`,
    entardecer: nome => `O sol tá indo embora, ${nome}. <em>A marquise do hotel acendeu.</em>`,
    noite: nome => `Boa noite, ${nome}. <em>As janelas da avenida seguem acesas.</em>`,
  },
  heights: {
    manha: nome => `Bom dia, ${nome}! <em>A Gazette de hoje já chegou às bancas.</em>`,
    tarde: nome => `Boa tarde, ${nome}. <em>Lá de cima dá pra ver a ponte inteira.</em>`,
    entardecer: nome => `O sol tá indo embora, ${nome}. <em>A marquise do cineclube acendeu.</em>`,
    noite: nome => `Boa noite, ${nome}. <em>A baía brilha lá embaixo.</em>`,
  },
};

/** O bairro de cada nível (em `rua/composicao.ts`): A2 a rua, B1 a avenida, B2 a Heights. */
export { estiloDoNivel };

/** O que muda do outro lado da esquina, no convite de cada bairro novo (pelo código do nível). */
const NOVIDADES_DO_BAIRRO: Readonly<Record<string, string>> = {
  B1: 'perguntas em inglês e conversas mais longas',
  B2: 'narração em inglês, a tradução só no resumo e conversas de opinião, trabalho e notícias',
};

/** O nome de usuário costuma vir em minúsculas ("natan"); na saudação ele aparece com a inicial maiúscula. */
export function nomeParaSaudacao(nome: string): string {
  return nome.charAt(0).toLocaleUpperCase('pt-BR') + nome.slice(1);
}

/** A saudação do topo da rua, pela hora e pelo bairro (o nome vem da API e é escapado). */
export function montarSaudacao(nome: string, hora: Hora, estilo: EstiloDaRua = 'rua'): string {
  return SAUDACOES[estilo][hora](escaparHtml(nomeParaSaudacao(nome)));
}

/**
 * "Maple Street · 7h40" no automático; "Maple Street · noite" quando a hora foi escolhida no seletor. Com o nível,
 * o bairro e o código vêm antes: "Maple Avenue · B1 · 7h40".
 */
export function textoDoRelogio(modo: ModoDaHora, hora: Hora, agora: Date, nivel?: { bairro: string; codigo: string }): string {
  const relogio = modo === 'auto' ? formatarRelogio(agora) : HORAS[hora].rotulo.toLowerCase();
  return nivel ? `${nivel.bairro} · ${nivel.codigo} · ${relogio}` : `Maple Street · ${relogio}`;
}

/** Dá para mudar para o próximo bairro agora: todos os lugares do atual concluídos e o seguinte já com lugares. */
export function podeMudar(proximo: ProximoNivel | null): boolean {
  return proximo !== null && proximo.liberado && !proximo.emBreve;
}

/** O nível atual do usuário no seletor (para a esquina de volta quando ele revisita um bairro anterior). */
function nivelAtualDoSeletor(dados: Inicio): NivelDoSeletor | undefined {
  return dados.niveis.find(nivel => nivel.atual) ?? dados.niveis.find(nivel => nivel.codigo === dados.nivelAtual);
}

/**
 * O lote do fim da rua exibida: revisitando um bairro anterior, a esquina de volta ao bairro atual; no bairro atual,
 * o próximo bairro — aberto (com o caminhão de mudança) quando dá para mudar, em obra quando não. Nulo sem próximo.
 */
export function loteDoInicio(dados: Inicio): LoteDoFim | null {
  if (!dados.nivel.atual) {
    const atual = nivelAtualDoSeletor(dados);
    return atual ? { estado: 'esquina', codigo: atual.codigo, bairro: atual.bairro } : null;
  }
  const proximo = dados.proximoNivel;
  if (!proximo) return null;
  return { estado: podeMudar(proximo) ? 'aberto' : 'obra', codigo: proximo.codigo, bairro: proximo.bairro };
}

/** O endereço do início de um bairro: o atual na raiz, os anteriores com `?nivel=`. */
export function enderecoDoBairro(nivel: NivelDoSeletor): string {
  return nivel.atual ? '/' : `/?nivel=${encodeURIComponent(nivel.codigo)}`;
}

/**
 * A pílula do nível no topo. Com mais de um bairro, ela abre o seletor (os bairros como links, o exibido com
 * `aria-current`, o atual marcado como "seu bairro" e os concluídos com ✓); com um só, é só a etiqueta do nível.
 */
export function montarSeletorDeBairro(dados: Inicio): string {
  const { nivel } = dados;
  const etiqueta = `<span class="pilula-nivel-codigo">${escaparHtml(nivel.codigo)}</span><span class="rotulo-longo">${escaparHtml(nivel.bairro)}</span>`;
  if (dados.niveis.length <= 1) {
    return `<span class="pilula pilula-nivel" role="note" aria-label="${escaparHtml(nivel.bairro)}, nível ${escaparHtml(nivel.codigo)} · ${escaparHtml(nivel.nome)}">${etiqueta}</span>`;
  }
  const itens = dados.niveis.map(opcao => {
    const exibido = opcao.codigo === nivel.codigo;
    const estado = [opcao.nome, opcao.atual ? 'seu bairro' : null, opcao.concluido ? 'concluído' : null].filter(Boolean).join(' · ');
    return `<a class="item-menu item-bairro${opcao.concluido ? ' concluido' : ''}" href="${enderecoDoBairro(opcao)}"${exibido ? ' aria-current="page"' : ''}>
            <span class="bairro-codigo" aria-hidden="true">${escaparHtml(opcao.codigo)}</span>
            <span class="bairro-texto"><b>${escaparHtml(opcao.bairro)} · ${escaparHtml(opcao.codigo)}</b><small>${escaparHtml(estado)}</small></span>
            ${opcao.concluido ? `<span class="bairro-check" aria-hidden="true">${ICONES.check}</span>` : ''}
          </a>`;
  }).join('');
  return `
      <div class="caixa-menu caixa-bairro">
        <button type="button" class="pilula pilula-nivel botao-bairro" aria-haspopup="true" aria-expanded="false" aria-controls="menu-do-bairro" aria-label="Bairro: ${escaparHtml(nivel.bairro)}, nível ${escaparHtml(nivel.codigo)}. Trocar de bairro">
          ${etiqueta}<span class="pilula-seta" aria-hidden="true"></span>
        </button>
        <nav class="menu menu-bairro" id="menu-do-bairro" aria-label="Seus bairros" hidden>
          <p>Seus bairros. Os lugares de antes continuam abertos.</p>
          ${itens}
        </nav>
      </div>`;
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
  const voz = vozDaLoja(tema.codigo, hora, protagonistaDoInicio(dados), tema.descricao);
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

/**
 * Texto do próximo nível: bloqueado ("conclua os N lugares do A2 e a Maple Avenue abre"), liberado mas ainda sem
 * lugares ("em breve"), ou aberto (dá para mudar).
 */
export function textoDoProximoNivel(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  if (podeMudar(proximo)) return `Liberado! Os lugares da ${proximo.bairro} já estão de portas abertas.`;
  return proximo.liberado
    ? 'Liberado em breve. A obra ainda não terminou.'
    : `Em breve · conclua os ${nivel.totalDeTemas} lugares do ${nivel.codigo} e a ${proximo.bairro} abre.`;
}

const ICONE_DO_CAMINHAO = `<svg class="convite-caminhao" viewBox="0 0 120 70" aria-hidden="true" focusable="false">
  <rect x="3" y="8" width="72" height="44" rx="5" fill="#F4EFE4" stroke="#26170E" stroke-width="3"/><rect x="3" y="8" width="72" height="10" rx="4" fill="#E8A42A"/>
  <path d="M75 22h22l18 18v12H75z" fill="#E8A42A" stroke="#26170E" stroke-width="3"/><path d="M80 27h14l11 11H80z" fill="#CFE4F7"/>
  <circle cx="22" cy="56" r="10" fill="#2A2A30"/><circle cx="22" cy="56" r="4" fill="#C9CED6"/><circle cx="94" cy="56" r="10" fill="#2A2A30"/><circle cx="94" cy="56" r="4" fill="#C9CED6"/>
  <rect x="16" y="-2" width="20" height="13" fill="#C58A4E" stroke="#8B5A2B" stroke-width="2"/><rect x="40" y="1" width="16" height="10" fill="#D9A066" stroke="#8B5A2B" stroke-width="2"/>
</svg>`;

/** O botão de mudar de bairro e o lugar da mensagem de erro (409, sem rede). Ligados em `ligarTelaInicial`. */
function montarBotaoDeMudar(proximo: ProximoNivel): string {
  return `<button type="button" class="botao botao-mudar" data-acao="mudar">Mudar para a ${escaparHtml(proximo.bairro)}${SETA}</button>
          <p class="convite-erro" role="alert" hidden></p>`;
}

/**
 * O convite para o próximo bairro (subida de nível): aparece no balcão quando dá para mudar. É o cartão mais
 * chamativo do balcão — bandeirolas, o caminhão de mudança e o botão.
 */
export function montarConvite(proximo: ProximoNivel, nivel: Inicio['nivel']): string {
  return `
        <article class="cartao cartao-convite" aria-labelledby="convite-titulo">
          <div class="convite-bandeirolas" aria-hidden="true"></div>
          ${ICONE_DO_CAMINHAO}
          <small class="olho">Bairro novo · ${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</small>
          <h2 id="convite-titulo">A ${escaparHtml(proximo.bairro)} abriu!</h2>
          <p>Os ${nivel.totalDeTemas} lugares do ${escaparHtml(nivel.codigo)} estão concluídos. Do outro lado da esquina, ${escaparHtml(NOVIDADES_DO_BAIRRO[proximo.codigo] ?? 'lugares novos e conversas mais difíceis')}. A ${escaparHtml(nivel.bairro)} continua aqui para rever.</p>
          <div class="linha-acao">${montarBotaoDeMudar(proximo)}</div>
        </article>`;
}

/** O cartão do balcão quando o lote do fim é tocado na rua: a obra, o convite (aberto) ou a esquina de volta. */
export function montarCartaoDaObra(proximo: ProximoNivel | null, nivel: Inicio['nivel'], lote: LoteDoFim | null = null): string {
  if (lote?.estado === 'esquina') {
    return `
        <div class="faixa"><span>${escaparHtml(lote.bairro)} · ${escaparHtml(lote.codigo)}</span></div>
        <h2>Seu bairro fica logo ali</h2>
        <p class="voz">Revisitando a ${escaparHtml(nivel.bairro)}: as histórias daqui continuam valendo, e a ${escaparHtml(lote.bairro)} segue do outro lado da esquina.</p>
        <div class="linha-acao"><a class="botao" href="/">Voltar para a ${escaparHtml(lote.bairro)}${SETA}</a></div>`;
  }
  if (!proximo) return '';
  if (podeMudar(proximo)) {
    return `
        <div class="faixa"><span>${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</span><span class="selo selo-nova">Aberta!</span></div>
        <h2>A ${escaparHtml(proximo.bairro)} abriu!</h2>
        <p class="voz">O caminhão de mudança já está na esquina. Os lugares da ${escaparHtml(nivel.bairro)} continuam abertos para rever.</p>
        <div class="linha-acao">${montarBotaoDeMudar(proximo)}</div>`;
  }
  return `
        <div class="faixa"><span>${escaparHtml(proximo.codigo)} · ${escaparHtml(proximo.nome)}</span></div>
        <h2>Em obra, com capricho</h2>
        <p class="voz">O lote ao lado vai virar a ${escaparHtml(proximo.bairro)}, com lugares novos para passear. A placa diz “em breve”.</p>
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
          <p>${escaparHtml(nivel.bairro)} · ${nivel.temasConcluidos} de ${nivel.totalDeTemas} lugares concluídos.</p>
          <div class="lugares-nivel" role="progressbar" aria-label="Progresso no nível ${escaparHtml(nivel.codigo)}" aria-valuemin="0" aria-valuemax="100" aria-valuenow="${valor}">${segmentos}</div>
          <div class="ficha-xp">
            <span class="xp">${dados.xpTotal} XP</span>
            <span class="reforco">${ICONES.reforco}${dados.palavrasParaReforcar} ${dados.palavrasParaReforcar === 1 ? 'palavra' : 'palavras'} para reforçar</span>
          </div>
        </article>`;
}

/** O terceiro cartão do balcão: o convite (dá para mudar), a esquina de volta (revisitando) ou a obra. */
function montarTerceiroCartao(dados: Inicio): string {
  const lote = loteDoInicio(dados);
  if (lote?.estado === 'esquina') {
    return `
        <article class="cartao cartao-esquina">
          <div><small class="olho">Seu bairro atual</small><h2>${escaparHtml(lote.bairro)} · ${escaparHtml(lote.codigo)}</h2>
          <p>Revisitando a ${escaparHtml(dados.nivel.bairro)}: as histórias daqui continuam valendo.</p>
          <a class="botao-pequeno" href="/">Voltar para a ${escaparHtml(lote.bairro)}</a></div>
        </article>`;
  }
  if (!dados.proximoNivel) return '';
  return podeMudar(dados.proximoNivel) ? montarConvite(dados.proximoNivel, dados.nivel) : montarObraNoBalcao(dados.proximoNivel, dados.nivel);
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
  const lote = loteDoInicio(dados);
  return lugar => {
    if (lugar.tipo === 'obra' && lote) {
      const codigo = escaparHtml(lote.codigo);
      const bairro = escaparHtml(lote.bairro);
      if (lote.estado === 'aberto') return { rotulo: `A ${bairro} (${codigo}) abriu! Mostrar o convite no balcão`, tabuleta: `${bairro} · <b>aberta!</b>` };
      if (lote.estado === 'esquina') return { rotulo: `${bairro} · ${codigo}, o seu bairro atual. Ir para lá`, tabuleta: `${bairro} · <b>seu bairro</b>` };
      return { rotulo: `Obra do ${codigo} · ${bairro}, em breve`, tabuleta: `${codigo} · <b>em obra</b>` };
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
  return comporRua(dados.temas.map(t => t.codigo), loteDoInicio(dados), estiloDoNivel(dados.nivel.codigo));
}

/** A tela da rua inteira (cena + balcão), na hora `hora`. Pura: o comportamento vem em `ligarTelaInicial`. */
export function montarTelaInicial(dados: Inicio, hora: Hora, modo: ModoDaHora = 'auto', agora = new Date()): string {
  const rua = comporRuaDoInicio(dados);
  const elenco = Object.fromEntries(dados.temas.map(t => [t.codigo, t.personagens.map(p => p.codigo)]));
  const inicial = temaInicial(dados);
  const bairro = escaparHtml(dados.nivel.bairro);
  const hud = `
      <header class="hud">
        <div class="hud-topo">${montarMarca('/', `${bairro}, início`)}${montarSeletorDeBairro(dados)}<span class="espaco"></span>${montarControles({ pagina: 'rua', nome: dados.usuario.nome, protagonista: protagonistaDoInicio(dados) })}</div>
        <h1 class="saudacao" id="saudacao"><span class="olho" data-relogio>${escaparHtml(textoDoRelogio(modo, hora, agora, dados.nivel))}</span><span data-saudacao>${montarSaudacao(dados.usuario.nome, hora, rua.estilo)}</span></h1>
      </header>`;
  return `
    ${montarDefinicoesDaRua()}
    <main class="tela-rua tela-${rua.estilo}" aria-labelledby="saudacao" data-nivel="${escaparHtml(dados.nivel.codigo)}">
      ${montarCena(rua, moradoresDaRua(rua, elenco, protagonistaDoInicio(dados).codigo), { interativa: true, rotular: rotularLugar(dados), sobreOCeu: hud, nomeDaRua: `A ${bairro}` })}
      <section class="balcao" aria-label="O lugar escolhido e o seu progresso">
        <div class="balcao-grade">
          <article class="cartao cartao-loja" aria-live="polite" data-cartao-loja${inicial ? ` data-tema="${escaparHtml(inicial.codigo)}" style="--cor-loja:${lojaDoTema(inicial.codigo).cor};--cor-loja-txt:${lojaDoTema(inicial.codigo).corDoTexto}"` : ''}>
            ${inicial ? montarCartaoDaLoja(inicial, dados, hora) : '<p class="voz">A rua ainda não tem lugares abertos.</p>'}
          </article>
          ${montarNivel(dados)}
          ${montarTerceiroCartao(dados)}
        </div>
      </section>
    </main>
    <div class="aviso-flutuante" role="status" data-aviso></div>`;
}

export interface DependenciasDaRua {
  relogio: RelogioDaRua;
  aoSair: () => Promise<void>;
  movimentoReduzido?: boolean;
  /** Muda para o próximo bairro (`POST /api/nivel/avancar`); na página, `avancarNivel` do cliente. */
  avancar?: () => Promise<ResultadoDoAvanco>;
  /** Depois da mudança (e da animação): na página, recarrega a rua no bairro novo. */
  aoMudar?: (nivel: NivelAvancado) => void;
  /** "Trocar de protagonista", no menu da conta: na página, abre a escolha (`telas/escolha.ts`). */
  aoTrocarProtagonista?: () => void;
  /** Revisitando um bairro anterior, tocar na esquina do fim da rua: na página, vai para a rua do bairro atual. */
  aoIrParaOBairroAtual?: () => void;
}

/**
 * Liga a rua já montada: cena (parallax, setas, arrastar), moradores, escolha da loja (abre a fachada e troca o
 * cartão do balcão), saudação e cartão que acompanham a hora, controles do topo (inclusive o seletor de bairro e
 * "Trocar de protagonista"), os
 * avatares do cartão e o botão de mudar de bairro (chamada à API, animação da mudança e recarga).
 */
export function ligarTelaInicial(
  raiz: HTMLElement,
  dados: Inicio,
  { relogio, aoSair, movimentoReduzido, avancar, aoMudar, aoTrocarProtagonista, aoIrParaOBairroAtual }: DependenciasDaRua,
): { escolher: (id: string) => void; mudando: () => Promise<void> | null } {
  const reduzido = movimentoReduzido ?? prefereMovimentoReduzido();
  const rua = comporRuaDoInicio(dados);
  const lote = rua.lote;
  const cartao = raiz.querySelector<HTMLElement>('[data-cartao-loja]')!;
  const aviso = raiz.querySelector<HTMLElement>('[data-aviso]');
  let avatares: Personagem[] = [];
  let escolhido = cartao.dataset.tema ?? null;
  let temporizadorDoAviso: ReturnType<typeof setTimeout> | undefined;
  let mudanca: Promise<void> | null = null;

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
    if (escolhido === 'obra' && lote) {
      cartao.style.setProperty('--cor-loja', lote.estado === 'obra' ? '#E8A42A' : '#1F5A47');
      cartao.style.setProperty('--cor-loja-txt', lote.estado === 'obra' ? '#7A4E08' : '#1F5A47');
      cartao.innerHTML = montarCartaoDaObra(dados.proximoNivel, dados.nivel, lote);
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
      // A esquina é a saída para o bairro atual: tocar nela vai direto para lá, como atravessar a rua.
      if (id === 'obra' && lote?.estado === 'esquina' && aoIrParaOBairroAtual) {
        aoIrParaOBairroAtual();
        return;
      }
      escolhido = id;
      cena.abrir(id === 'obra' ? null : id);
      cartao.dataset.tema = id;
      desenharCartao();
      if (id === 'obra' && lote?.estado === 'obra' && dados.proximoNivel) {
        avisar(dados.proximoNivel.liberado
          ? `O ${dados.proximoNivel.codigo} já foi liberado, mas a obra ainda não terminou. Em breve!`
          : `A obra do ${dados.proximoNivel.codigo} ainda está de capacete. Conclua os ${dados.nivel.totalDeTemas} lugares do ${dados.nivel.codigo} e ela abre.`);
      }
    },
  });
  if (escolhido) cena.abrir(escolhido);
  // Com o próximo bairro aberto, a câmera começa no portal (o caminhão de mudança), que conversa com o convite do balcão.
  const focoInicial = lote?.estado === 'aberto' ? 'obra' : escolhido;
  if (focoInicial) requestAnimationFrame(() => cena.centralizar(focoInicial));
  avatares = montarAvatares(cartao);

  const vida = new VidaDosMoradores(cena.elemento, relogio, reduzido);
  vida.iniciar();

  // Mudar de bairro: um clique só (os botões do convite e do cartão da obra ficam ocupados juntos); 409 e falta de
  // rede voltam como mensagem ao lado do botão e no aviso flutuante.
  const mudar = async (): Promise<void> => {
    if (!avancar || lote?.estado !== 'aberto') return;
    const botoes = [...raiz.querySelectorAll<HTMLButtonElement>('[data-acao="mudar"]')].map(botao => [botao, botao.innerHTML] as const);
    for (const [botao] of botoes) {
      botao.disabled = true;
      botao.setAttribute('aria-busy', 'true');
      botao.textContent = 'Chamando o caminhão…';
    }
    raiz.querySelectorAll<HTMLElement>('.convite-erro').forEach(erro => { erro.hidden = true; erro.textContent = ''; });
    const resultado = await avancar();
    if (resultado.ok) {
      vida.parar();
      await tocarMudanca(raiz, resultado.nivel, reduzido, rua.estilo);
      aoMudar?.(resultado.nivel);
      return;
    }
    for (const [botao, html] of botoes) {
      botao.disabled = false;
      botao.removeAttribute('aria-busy');
      botao.innerHTML = html;
    }
    raiz.querySelectorAll<HTMLElement>('.convite-erro').forEach(erro => { erro.hidden = false; erro.textContent = resultado.mensagem; });
    avisar(resultado.mensagem);
  };
  raiz.addEventListener('click', evento => {
    const botao = (evento.target as HTMLElement).closest<HTMLButtonElement>('[data-acao="mudar"]');
    if (!botao || botao.disabled || mudanca) return;
    mudanca = mudar().finally(() => { mudanca = null; });
  });

  ligarControles(raiz, { relogio, aoSair, aoTrocarProtagonista });
  const relogioDoTopo = raiz.querySelector<HTMLElement>('[data-relogio]');
  const saudacao = raiz.querySelector<HTMLElement>('[data-saudacao]');
  let ultimaHora = relogio.hora;
  relogio.aoMudar((hora, modo) => {
    if (relogioDoTopo) relogioDoTopo.textContent = textoDoRelogio(modo, hora, new Date(), dados.nivel);
    if (saudacao) saudacao.innerHTML = montarSaudacao(dados.usuario.nome, hora, rua.estilo);
    if (hora !== ultimaHora) {
      ultimaHora = hora;
      desenharCartao();
    }
  });

  return {
    escolher: id => cena.elemento.querySelector<HTMLButtonElement>(`button.predio[data-lugar="${CSS.escape(id)}"]`)?.click(),
    mudando: () => mudanca,
  };
}
