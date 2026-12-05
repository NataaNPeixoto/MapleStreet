/**
 * Contas puras da rolagem da rua (sem DOM, testadas em `rolagem.test.ts`).
 *
 * A rua é um "mundo" desenhado em unidades (`larguraDoMundo` × 560 de altura dos prédios) e escalado por `e`
 * pixels por unidade. A escala sempre deixa o mundo um pouco mais largo que a janela, então nunca sobra céu vazio
 * nas pontas; a rolagem fica presa entre 0 e o máximo, e as setas somem quando não há mais para onde ir.
 */

/** Folga, em px, para considerar que a rolagem chegou a uma ponta (arredondamentos do navegador). */
export const FOLGA_DAS_PONTAS = 8;

/** Altura de referência dos prédios no desenho (o chão fica em y = 560). */
export const ALTURA_DO_DESENHO = 560;

/**
 * Pixels por unidade do desenho: os prédios ocupam `fracao` da altura da cena, mas o mundo nunca fica mais estreito
 * que a janela vezes `sobra` (6% a mais, para sempre haver um pouco de rua para rolar).
 */
export function escalaDaCena(largura: number, altura: number, fracao: number, larguraDoMundo: number, sobra = 1.06): number {
  if (largura <= 0 || altura <= 0 || larguraDoMundo <= 0) return 0;
  return Math.max((fracao * altura) / ALTURA_DO_DESENHO, (largura * sobra) / larguraDoMundo);
}

/** Até onde a rua rola (0 quando cabe inteira). */
export function maximoDaRolagem(larguraDoConteudo: number, larguraVisivel: number): number {
  return Math.max(0, larguraDoConteudo - larguraVisivel);
}

export function limitarRolagem(posicao: number, maximo: number): number {
  return Math.min(Math.max(0, posicao), Math.max(0, maximo));
}

/** Quais setas aparecem: só há seta para um lado se ainda dá para andar para ele. */
export function setasVisiveis(posicao: number, maximo: number, folga = FOLGA_DAS_PONTAS): { esquerda: boolean; direita: boolean } {
  return { esquerda: posicao > folga, direita: posicao < maximo - folga };
}

/** Quanto cada clique de seta anda: 60% da largura visível. */
export function passoDaSeta(larguraVisivel: number): number {
  return Math.round(larguraVisivel * 0.6);
}

/**
 * A roda do mouse vira rolagem lateral só enquanto a rua ainda pode andar naquele sentido; numa ponta, a roda
 * volta a rolar a página (para chegar ao balcão no desktop).
 */
export function deveConsumirRoda(posicao: number, maximo: number, delta: number, folga = 1): boolean {
  if (delta === 0 || maximo <= 0) return false;
  return delta > 0 ? posicao < maximo - folga : posicao > folga;
}

/** A posição que põe o centro `xCentro` (em unidades do desenho) no meio da janela, presa às pontas. */
export function alvoParaCentralizar(xCentro: number, escala: number, larguraVisivel: number, maximo: number): number {
  return limitarRolagem(xCentro * escala - larguraVisivel / 2, maximo);
}
