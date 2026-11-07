export const COMPRIMENTO_DO_BRACO = 62;
export const COMPRIMENTO_DO_ANTEBRACO = 60;

export interface Ponto {
  x: number;
  y: number;
}

/** `lado` 1 = braço do lado esquerdo da tela; -1 = lado direito. */
export interface Ombro extends Ponto {
  lado: 1 | -1;
}

/** Ângulos em graus: `ombro` absoluto, `cotovelo` relativo ao braço. */
export interface PoseDoBraco {
  ombro: number;
  cotovelo: number;
}

const emGraus = (radianos: number) => (radianos * 180) / Math.PI;
const emRadianos = (graus: number) => (graus * Math.PI) / 180;

export function calcularPoseDoBraco(ombro: Ombro, alvo: Ponto, cotoveloParaDentro: boolean): PoseDoBraco {
  const dx = alvo.x - ombro.x;
  const dy = alvo.y - ombro.y;
  const braco = COMPRIMENTO_DO_BRACO;
  const antebraco = COMPRIMENTO_DO_ANTEBRACO;
  const distancia = Math.max(Math.abs(braco - antebraco) + 1, Math.min(braco + antebraco - 1, Math.hypot(dx, dy)));

  const direcaoDoAlvo = emGraus(Math.atan2(-dx, dy));
  const aberturaNoOmbro = emGraus(Math.acos((braco ** 2 + distancia ** 2 - antebraco ** 2) / (2 * braco * distancia)));
  const aberturaNoCotovelo = emGraus(Math.acos((braco ** 2 + antebraco ** 2 - distancia ** 2) / (2 * braco * antebraco)));
  const sinal = ombro.lado * (cotoveloParaDentro ? 1 : -1);

  // A faixa evita que a animação gire o braço por trás do corpo ou por cima da cabeça.
  const limiteInferior = ombro.lado === 1 ? -120 : -240;
  let anguloDoOmbro = direcaoDoAlvo + sinal * aberturaNoOmbro;
  while (anguloDoOmbro <= limiteInferior) anguloDoOmbro += 360;
  while (anguloDoOmbro > limiteInferior + 360) anguloDoOmbro -= 360;

  return { ombro: anguloDoOmbro, cotovelo: -sinal * (180 - aberturaNoCotovelo) };
}

export function posicaoDaMao(ombro: Ponto, pose: PoseDoBraco): Ponto {
  const anguloDoBraco = emRadianos(pose.ombro);
  const anguloDoAntebraco = emRadianos(pose.ombro + pose.cotovelo);
  const cotovelo = {
    x: ombro.x - Math.sin(anguloDoBraco) * COMPRIMENTO_DO_BRACO,
    y: ombro.y + Math.cos(anguloDoBraco) * COMPRIMENTO_DO_BRACO,
  };
  return {
    x: cotovelo.x - Math.sin(anguloDoAntebraco) * COMPRIMENTO_DO_ANTEBRACO,
    y: cotovelo.y + Math.cos(anguloDoAntebraco) * COMPRIMENTO_DO_ANTEBRACO,
  };
}
