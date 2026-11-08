import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';

/** Recorte do rosto no viewBox 360×570 do kit. Ajustar olhando a tela, se preciso. */
const RECORTE_DO_ROSTO = '95 40 170 170';

/** Monta o personagem do kit em cada `svg[data-avatar]` já presente na página (precisam estar visíveis). */
export function montarAvatares(raiz: ParentNode): Personagem[] {
  const montados: Personagem[] = [];
  raiz.querySelectorAll<SVGSVGElement>('svg[data-avatar]').forEach((svg, indice) => {
    const ficha = obterFicha(svg.dataset.avatar ?? '');
    if (!ficha) return;
    svg.setAttribute('viewBox', RECORTE_DO_ROSTO);
    montados.push(new Personagem(svg, ficha, `avatar-${indice}-${ficha.codigo}`));
  });
  return montados;
}
