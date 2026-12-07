import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';

/** Recorte do rosto no viewBox 360×570 do kit, para um personagem de escala 1. Ajustar olhando a tela, se preciso. */
const RECORTE_DO_ROSTO = { x: 95, y: 40, lado: 170 };
/** O kit desenha cada personagem escalado a partir do ponto do chão (180, 552); o Theo, por exemplo, é menor. */
const CHAO = { x: 180, y: 552 };

/** O recorte do rosto já ajustado à escala da ficha (sem isso, o rosto de um personagem menor sai cortado). */
export function recorteDoRosto(escala = 1): string {
  const { x, y, lado } = RECORTE_DO_ROSTO;
  const emEscala = (valor: number, origem: number) => +(origem + (valor - origem) * escala).toFixed(1);
  return `${emEscala(x, CHAO.x)} ${emEscala(y, CHAO.y)} ${+(lado * escala).toFixed(1)} ${+(lado * escala).toFixed(1)}`;
}

/** Monta o personagem do kit em cada `svg[data-avatar]` já presente na página (precisam estar visíveis). */
export function montarAvatares(raiz: ParentNode): Personagem[] {
  const montados: Personagem[] = [];
  raiz.querySelectorAll<SVGSVGElement>('svg[data-avatar]').forEach((svg, indice) => {
    const ficha = obterFicha(svg.dataset.avatar ?? '');
    if (!ficha) return;
    svg.setAttribute('viewBox', recorteDoRosto(ficha.escala));
    montados.push(new Personagem(svg, ficha, `avatar-${indice}-${ficha.codigo}`));
  });
  return montados;
}
