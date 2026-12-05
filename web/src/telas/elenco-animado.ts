import { gsap } from 'gsap';
import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';
import type { Lado } from '../personagens/tipos';

export interface PersonagemDecorativo {
  personagem: Personagem;
  /** Acena depois de `ms` milissegundos (não faz nada com movimento reduzido). */
  acenarDepoisDe: (ms: number, lado?: Lado) => void;
}

interface OpcoesDoElenco {
  /** Para onde cada personagem olha, por código (ex.: `{ lia: [3, 0] }` olha para a direita). */
  olhar?: Record<string, [number, number]>;
  /** Força o movimento reduzido (os testes usam; na página vem de `prefers-reduced-motion`). */
  movimentoReduzido?: boolean;
}

export const prefereMovimentoReduzido = (): boolean =>
  typeof window.matchMedia === 'function' && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

/**
 * Monta os personagens do kit nos `svg[data-personagem]` de páginas decorativas (apresentação, entrar): respiram,
 * piscam e acenam. Com `prefers-reduced-motion`, ficam parados na pose inicial (a linha do tempo do GSAP é pausada,
 * o que vale para a página toda — nessas páginas só os personagens usam GSAP).
 */
export function montarElencoAnimado(raiz: ParentNode, opcoes: OpcoesDoElenco = {}): PersonagemDecorativo[] {
  const reduzido = opcoes.movimentoReduzido ?? prefereMovimentoReduzido();
  const montados: PersonagemDecorativo[] = [];
  raiz.querySelectorAll<SVGSVGElement>('svg[data-personagem]').forEach((svg, indice) => {
    const ficha = obterFicha(svg.dataset.personagem ?? '');
    if (!ficha) return;
    const personagem = new Personagem(svg, ficha, `elenco-${indice}-${ficha.codigo}`);
    const olhar = opcoes.olhar?.[ficha.codigo];
    if (olhar) personagem.definirOlharPadrao(olhar);
    let espera: ReturnType<typeof setTimeout> | undefined;
    montados.push({
      personagem,
      acenarDepoisDe: (ms, lado) => {
        if (reduzido) return;
        clearTimeout(espera);
        espera = setTimeout(() => personagem.acenar(lado), ms);
      },
    });
  });
  if (reduzido && montados.length > 0) {
    // Leva as animações iniciais (olhar, expressão) ao fim e congela tudo: nada de respirar, piscar ou acenar.
    gsap.globalTimeline.getChildren().forEach(animacao => animacao.progress(1));
    gsap.globalTimeline.pause();
  }
  return montados;
}
