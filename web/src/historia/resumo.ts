import { ajudaCompleta } from '../api/ajuda';
import type { Fala, Historia, Passo, ResultadoDaTentativa, TermoDoVocabulario } from '../api/tipos';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { montarMarca } from '../visual/marca';
import { doTema } from './aviso';
import { ehInteracao } from './motor';

/**
 * O resumo da história no "Mundo vivo" (ADR 016): o céu da hora, "Conta fechada!", a dupla da história, o cupom
 * da loja (falas ouvidas, cada interação certa ou a revisar, acertos, total de XP e o cartão fidelidade) e
 * "Pra levar no bolso" (o vocabulário da história, com os termos errados marcados para revisão).
 *
 * Tudo vem de dados reais: acertos, total, XP e termos errados devolvidos pelo servidor (ou o placar do motor,
 * sem XP, quando o registro falhou); o vocabulário e as interações vêm do conteúdo da história; o XP total do
 * cartão fidelidade, da tela inicial (`GET /api/inicio`) quando ela responde.
 */

export interface CupomDaLoja {
  loja: string;
  /** Título em duas partes: a segunda vai em destaque ("Conta *fechada!*"). */
  titulo: [string, string];
  carimbo: string;
}

const CUPONS: Readonly<Record<string, CupomDaLoja>> = {
  cafe: { loja: 'Maple Café', titulo: ['Conta', 'fechada!'], carimbo: 'PAGO' },
  restaurante: { loja: 'Bistro', titulo: ['Mesa', 'servida!'], carimbo: 'PAGO' },
  saude: { loja: 'Pharmacy', titulo: ['Receita', 'na mão!'], carimbo: 'PRONTO' },
  trabalho: { loja: 'Studio 5', titulo: ['Reunião', 'encerrada!'], carimbo: 'FEITO' },
  mercado: { loja: 'Fresh Market', titulo: ['Compra', 'feita!'], carimbo: 'PAGO' },
  estacao: { loja: 'Maple Station', titulo: ['Bilhete', 'na mão!'], carimbo: 'VÁLIDO' },
  hotel: { loja: 'Avenue Hotel', titulo: ['Check-in', 'feito!'], carimbo: 'VIP' },
  entrevista: { loja: 'Avenue Creative', titulo: ['Entrevista', 'encerrada!'], carimbo: 'FEITO' },
  consulta: { loja: 'Avenue Clinic', titulo: ['Consulta', 'encerrada!'], carimbo: 'ALTA' },
  apartamento: { loja: 'Apartamento 12', titulo: ['Contrato', 'assinado!'], carimbo: 'FECHADO' },
  jornal: { loja: 'Heights Gazette', titulo: ['Matéria', 'publicada!'], carimbo: 'NA CAPA' },
  assembleia: { loja: "Residents' Hall", titulo: ['Assembleia', 'encerrada!'], carimbo: 'VOTADO' },
  escritorio: { loja: 'Heights Hub', titulo: ['Reunião', 'encerrada!'], carimbo: 'FEITO' },
  cineclube: { loja: 'Heights Cine', titulo: ['Sessão', 'encerrada!'], carimbo: 'FIM' },
};

/** O cupom da loja do tema; um tema sem loja própria usa o nome do tema. */
export function cupomDaLoja(codigo: string, nomeDoTema: string): CupomDaLoja {
  return Object.hasOwn(CUPONS, codigo) ? CUPONS[codigo] : { loja: nomeDoTema, titulo: ['História', 'concluída!'], carimbo: 'FEITO' };
}

/** XP por grão do cartão fidelidade e grãos por cartão (um cartão cheio = 100 XP). */
export const XP_POR_GRAO = 10;
export const GRAOS_POR_CARTAO = 10;

export interface CartaoFidelidade {
  cheios: number;
  /** Os últimos `novos` grãos cheios foram ganhos nesta história (animação de "furar"). */
  novos: number;
  legenda: string;
}

/**
 * Os grãos do cartão fidelidade: um grão a cada 10 XP, dez grãos por cartão. Com o XP total da conta, o cartão
 * mostra o cartão atual (o resto de 100) e quantos grãos vieram desta história; sem ele, só o XP desta história.
 */
export function graosDoCartao(xpGanho: number, xpTotal: number | null): CartaoFidelidade {
  const porCartao = XP_POR_GRAO * GRAOS_POR_CARTAO;
  if (xpTotal === null || xpTotal < xpGanho) {
    const cheios = Math.min(GRAOS_POR_CARTAO, Math.floor(xpGanho / XP_POR_GRAO));
    return { cheios, novos: cheios, legenda: `1 grão a cada ${XP_POR_GRAO} XP desta visita` };
  }
  const noCartao = xpTotal > 0 && xpTotal % porCartao === 0 ? porCartao : xpTotal % porCartao;
  const cheios = Math.floor(noCartao / XP_POR_GRAO);
  const antes = Math.max(0, noCartao - xpGanho);
  return { cheios, novos: cheios - Math.floor(antes / XP_POR_GRAO), legenda: `1 grão a cada ${XP_POR_GRAO} XP · ${xpTotal} XP na rua` };
}

const normalizar = (texto: string) => texto.trim().toLowerCase();

export interface ItemDoCupom {
  termo: string;
  certo: boolean;
}

/** Uma linha por interação, na ordem da história: o termo praticado e se ficou certo ou volta para revisão. */
export function itensDoCupom(passos: readonly Passo[], termosErrados: readonly string[]): ItemDoCupom[] {
  const errados = new Set(termosErrados.map(normalizar));
  return passos.filter(ehInteracao).map(passo => ({ termo: passo.termo, certo: !errados.has(normalizar(passo.termo)) }));
}

/** Falas que a história encena (as falas e as falas seguintes de "Sua vez" e "Completar"). */
export function contarFalas(passos: readonly Passo[]): number {
  return passos.filter(passo => passo.tipo === 'fala' || passo.tipo === 'suaVez' || passo.tipo === 'completar').length;
}

export interface PalavraParaLevar {
  en: string;
  pt: string | null;
  revisar: boolean;
}

/** O vocabulário da história, com os termos errados marcados; um termo errado fora do vocabulário entra no fim. */
export function palavrasParaLevar(vocabulario: readonly TermoDoVocabulario[], termosErrados: readonly string[]): PalavraParaLevar[] {
  const errados = new Set(termosErrados.map(normalizar));
  const palavras: PalavraParaLevar[] = vocabulario.map(termo => ({ en: termo.en, pt: termo.pt, revisar: errados.has(normalizar(termo.en)) }));
  const conhecidas = new Set(vocabulario.map(termo => normalizar(termo.en)));
  for (const termo of termosErrados) {
    if (!conhecidas.has(normalizar(termo))) {
      conhecidas.add(normalizar(termo));
      palavras.push({ en: termo, pt: null, revisar: true });
    }
  }
  return palavras;
}

export interface FalaTraduzida {
  nome: string;
  protagonista: boolean;
  en: string;
  pt: string;
}

/**
 * As falas da história com a tradução, na ordem em que foram ditas (as falas e as falas seguintes de "Sua vez" e
 * "Completar"): o que o B2 guarda para o resumo (`traducaoSoNoResumo`, ADR 019). O `pt` vem dos trechos do conteúdo.
 */
export function falasTraduzidas(historia: Pick<Historia, 'conteudo' | 'personagens'>): FalaTraduzida[] {
  const falas: Fala[] = historia.conteudo.passos.flatMap(passo => {
    if (passo.tipo === 'fala') return [passo];
    if (passo.tipo === 'suaVez' || passo.tipo === 'completar') return [passo.falaSeguinte];
    return [];
  });
  return falas.map(fala => {
    const participante = historia.personagens.find(personagem => personagem.codigo === fala.falante);
    return {
      nome: participante?.nome ?? fala.falante,
      protagonista: participante?.protagonista ?? false,
      en: fala.trechos.map(trecho => trecho.en).join(' '),
      pt: fala.trechos.map(trecho => trecho.pt).join(' '),
    };
  });
}

/** A seção "A conversa traduzida" do resumo do B2: cada fala em inglês (`lang="en"`) e logo abaixo em português. */
function montarConversaTraduzida(historia: Historia): string {
  const falas = falasTraduzidas(historia);
  if (falas.length === 0) return '';
  return `
      <section class="conversa-traduzida" aria-labelledby="resumo-conversa">
        <h2 id="resumo-conversa">A conversa traduzida</h2>
        <p class="conversa-traduzida-dica">Na história, só inglês. Aqui, cada fala com a tradução — leia em voz alta as que ficaram difíceis.</p>
        <ol class="conversa-falas">
          ${falas.map(fala => `<li class="conversa-fala${fala.protagonista ? ' protagonista' : ''}">
            <span class="conversa-nome">${escaparHtml(fala.nome)}</span>
            <p class="conversa-en" lang="en">${escaparHtml(fala.en)}</p>
            <p class="conversa-pt" lang="pt-BR">${escaparHtml(fala.pt)}</p>
          </li>`).join('')}
        </ol>
      </section>`;
}

/** A frase do resumo, na voz de morador e sempre na terceira pessoa ao falar dos personagens. */
export function textoDoResumo(acertos: number, total: number, nomeDeQuemAtende: string | null): string {
  const quem = nomeDeQuemAtende ?? 'A Maple Street';
  if (total === 0) return 'Visita tranquila: desta vez foi só conversa.';
  if (acertos >= total) return `Zero tropeço. ${quem} entendeu tudo de primeira.`;
  const erros = total - acertos;
  const comeco = acertos === 0 ? 'Visita difícil.' : `${erros === 1 ? 'Um tropeço' : `${erros} tropeços`} no caminho.`;
  return `${comeco} O que escapou volta nas próximas histórias — ${quem} não se importa de repetir.`;
}

/** O que a tentativa fez avançar no lugar (do resultado do servidor). */
export type AvancoNoLugar = Pick<ResultadoDaTentativa, 'degrauConcluido' | 'proximoDegrau' | 'lugarConcluido'>;

/**
 * O destaque do resumo quando a tentativa conclui um degrau: "Degrau concluído! Próximo: Escolher"; quando conclui
 * o lugar inteiro, "Lugar concluído!". Nulo quando nada mudou (ou sem o resultado do servidor).
 */
export function textoDoAvanco(avanco: AvancoNoLugar | undefined, nomeDoLugar: string): { titulo: string; texto: string } | null {
  if (!avanco) return null;
  if (avanco.lugarConcluido) {
    return { titulo: 'Lugar concluído!', texto: `Todos os degraus ${nomeDoLugar} estão feitos. Dá pra voltar e rever quando quiser.` };
  }
  if (!avanco.degrauConcluido) return null;
  return {
    titulo: 'Degrau concluído!',
    texto: avanco.proximoDegrau ? `Próximo: ${avanco.proximoDegrau.nome}` : `${avanco.degrauConcluido.nome} ficou pra trás.`,
  };
}

function montarAvanco(avanco: AvancoNoLugar | undefined, historia: Historia): string {
  const destaque = textoDoAvanco(avanco, doTema(historia.tema));
  if (!destaque) return '';
  const feito = avanco?.degrauConcluido ? `<span class="resumo-avanco-feito">${ICONES.check}${escaparHtml(avanco.degrauConcluido.nome)}</span>` : '';
  return `
        <div class="resumo-avanco${avanco?.lugarConcluido ? ' resumo-avanco-lugar' : ''}" role="status">
          <span class="resumo-avanco-brilho" aria-hidden="true">${ICONES.brilho}</span>
          <div><strong>${escaparHtml(destaque.titulo)}</strong>${feito}<span class="resumo-avanco-texto">${escaparHtml(destaque.texto)}</span></div>
        </div>`;
}

export interface DadosDoResumo {
  historia: Historia;
  acertos: number;
  total: number;
  termosErrados: string[];
  /** XP conferido pelo servidor; ausente quando o registro da tentativa falhou. */
  xpGanho?: number;
  /** XP total da conta depois desta história (cartão fidelidade); nulo quando não se sabe. */
  xpTotal?: number | null;
  /** "9h05": hora em que a conta fechou. */
  hora: string;
  /** Degrau ou lugar concluído nesta tentativa; ausente quando o registro falhou. */
  avanco?: AvancoNoLugar;
}

const GRAO = '<svg viewBox="0 0 24 24" aria-hidden="true" focusable="false"><ellipse cx="12" cy="12" rx="7.5" ry="10.5" transform="rotate(28 12 12)" fill="#C9803F"/><path d="M9 4.5c4 4-1 10 4.5 15" fill="none" stroke="#2A1F17" stroke-width="2" stroke-linecap="round" transform="rotate(28 12 12)"/></svg>';

function montarCartao(cartao: CartaoFidelidade): string {
  const graos = Array.from({ length: GRAOS_POR_CARTAO }, (_, indice) => {
    const cheio = indice < cartao.cheios;
    const novo = cheio && indice >= cartao.cheios - cartao.novos;
    return `<i class="${cheio ? 'cheio' : ''}${novo ? ' novo' : ''}"${novo ? ` style="animation-delay:${1.3 + (indice - (cartao.cheios - cartao.novos)) * 0.12}s"` : ''}>${cheio ? GRAO : ''}</i>`;
  }).join('');
  return `
        <div class="cartao-fidelidade">
          <div class="cartao-fidelidade-topo"><span>Cartão fidelidade</span><b>${cartao.cheios} de ${GRAOS_POR_CARTAO}</b></div>
          <div class="graos" role="img" aria-label="Cartão fidelidade: ${cartao.cheios} de ${GRAOS_POR_CARTAO} grãos${cartao.novos > 0 ? `, ${cartao.novos} nesta visita` : ''}">${graos}</div>
          <p>${escaparHtml(cartao.legenda)}</p>
        </div>`;
}

/**
 * Monta o resumo. Ele cobre a tela da história (`position: absolute` dentro dela, com rolagem própria), então a
 * página continua sem rolar. `aoTentarDeNovo` liga o botão "Tentar de novo" de quando o registro falhou.
 */
export function montarResumo(dados: DadosDoResumo, aoTentarDeNovo?: () => void): HTMLElement {
  const { historia, acertos, total, termosErrados, xpGanho } = dados;
  const salvo = xpGanho !== undefined;
  const cupom = cupomDaLoja(historia.tema.codigo, historia.tema.nome);
  const protagonista = historia.personagens.find(personagem => personagem.protagonista) ?? historia.personagens[0];
  const quemAtende = historia.personagens.length > 1 ? historia.personagens[historia.personagens.length - 1] : null;
  const itens = itensDoCupom(historia.conteudo.passos, termosErrados);
  const palavras = palavrasParaLevar(historia.conteudo.vocabulario, termosErrados);
  const estrelas = Array.from({ length: 24 }, (_, i) => `<i style="left:${(i * 37) % 100}%;top:${(i * 23) % 60}%;animation-delay:${(i % 6) * 0.5}s"></i>`).join('');

  const resumo = document.createElement('section');
  resumo.className = 'resumo';
  resumo.setAttribute('aria-labelledby', 'resumo-titulo');
  resumo.innerHTML = `
    <div class="ceu" aria-hidden="true">
      <div class="ceu-camada ceu-manha"></div><div class="ceu-camada ceu-tarde"></div>
      <div class="ceu-camada ceu-entardecer"></div><div class="ceu-camada ceu-noite"></div>
      <div class="estrelas">${estrelas}</div>
      <div class="astro"></div>
    </div>
    <div class="resumo-envelope">
      <div class="resumo-topo">${montarMarca('/', 'Maple Street, voltar pra rua')}</div>
      <div class="resumo-cabeca">
        <h1 id="resumo-titulo" tabindex="-1">${escaparHtml(cupom.titulo[0])} <em>${escaparHtml(cupom.titulo[1])}</em></h1>
        <p class="resumo-texto">${escaparHtml(textoDoResumo(acertos, total, quemAtende?.nome ?? null))}</p>
        ${montarAvanco(dados.avanco, historia)}
      </div>
      <div class="resumo-dupla" aria-hidden="true">
        ${protagonista ? `<svg data-personagem="${escaparHtml(protagonista.codigo)}" viewBox="0 40 360 470" preserveAspectRatio="xMidYMax meet"></svg>` : ''}
        ${quemAtende ? `<svg data-personagem="${escaparHtml(quemAtende.codigo)}" viewBox="0 40 360 470" preserveAspectRatio="xMidYMax meet"></svg>` : ''}
      </div>
      <article class="cupom" aria-label="Cupom da visita">
        <div class="cupom-loja">${escaparHtml(cupom.loja)}</div>
        <div class="cupom-sub">${escaparHtml(historia.conteudo.tituloPt)} · ${escaparHtml(dados.hora)}</div>
        <ul class="cupom-itens">
          <li class="item"><span>Falas ouvidas</span><span class="pontilhado"></span><b>${contarFalas(historia.conteudo.passos)}</b></li>
          ${itens.map(item => `<li class="item"><span lang="en">${escaparHtml(item.termo)}</span><span class="pontilhado"></span><b class="${item.certo ? 'ok' : 'erro'}">${item.certo ? '✓ certo' : '✕ revisar'}</b></li>`).join('')}
          <li class="item"><span>Acertos</span><span class="pontilhado"></span><b class="resumo-acertos">${acertos} de ${total}</b></li>
        </ul>
        <hr />
        <div class="total"><span>Total da visita</span><b class="resumo-xp">${salvo ? `+${xpGanho} XP` : '—'}</b></div>
        ${xpGanho !== undefined ? `<div class="pago" aria-hidden="true">${escaparHtml(cupom.carimbo)}</div>${montarCartao(graosDoCartao(xpGanho, dados.xpTotal ?? null))}` : ''}
      </article>
      ${ajudaCompleta(historia.ajuda).traducaoSoNoResumo ? montarConversaTraduzida(historia) : ''}
      <section class="levar" aria-labelledby="resumo-levar">
        <h2 id="resumo-levar">Pra levar no bolso</h2>
        ${palavras.length > 0
          ? `<ul class="palavras">${palavras.map(palavra => `<li class="palavra${palavra.revisar ? ' revisar' : ''}"><b lang="en">${escaparHtml(palavra.en)}</b><span>${palavra.revisar ? '<em>volta nas próximas</em>' : ''}${escaparHtml(palavra.pt ?? '')}</span></li>`).join('')}</ul>`
          : '<p class="resumo-nada">Nenhuma palavra nova desta vez.</p>'}
        ${salvo ? '' : `<div class="resumo-falha" role="alert">${ICONES.alerta}<span>Não foi possível salvar o resultado. Os pontos desta visita ainda não entraram na conta.</span></div>`}
        <div class="acoes-resumo">
          ${salvo
            ? `<a class="botao resumo-voltar" href="/">Voltar pra rua<span class="seta-circ" aria-hidden="true">${ICONES.seta}</span></a>
          <a class="botao botao-ghost resumo-repetir" href="/historia.html?id=${historia.id}">Pedir de novo</a>`
            : `<button type="button" class="botao resumo-tentar">${ICONES.reforco}Tentar de novo</button>
          <a class="botao botao-ghost resumo-voltar" href="/">Voltar pra rua</a>`}
        </div>
      </section>
    </div>`;
  if (aoTentarDeNovo) resumo.querySelector('.resumo-tentar')?.addEventListener('click', aoTentarDeNovo);
  return resumo;
}
