import { predioPortal, sobrado, type EstiloDeSobrado } from './avenida';
import { residencia, type EstiloDeResidencia } from './heights';
import { casa, predioDoTema, predioObra, type DesenhoDePredio, type EstiloDeCasa } from './predios';

/**
 * Onde cada coisa fica na rua (função pura, testada em `composicao.test.ts`): duas casas no começo, as lojas dos
 * temas de duas em duas com uma casa entre os pares, o lote do fim (o próximo bairro em obra ou já aberto) e mais
 * duas casas no fim. Posições em unidades do desenho; a cena multiplica pela escala.
 *
 * O estilo muda o bairro (ADR 018): na `rua` (Maple Street, A2) as casas são de madeira e o primeiro plano tem
 * árvores de outono e bancos; na `avenida` (Maple Avenue, B1) as casas são sobrados de tijolo, os prédios do fundo
 * são mais altos e a calçada ganha árvores verdes e bancas de jornal; na `heights` (Maple Heights, B2, ADR 019) as
 * casas são modernas (concreto, madeira e varanda de vidro), o fundo tem torres de vidro e a vista desce até a baía
 * com a ponte, e a calçada ganha árvores novas em canteiros e bicicletários.
 */
export const MARGEM = 70;
export const VAO = 26;

export type TipoDeLugar = 'casa' | 'tema' | 'obra';
export type EstiloDaRua = 'rua' | 'avenida' | 'heights';

/** O bairro de cada nível: a Maple Avenue (B1) é a avenida, a Maple Heights (B2) a `heights`; os demais, a rua de casinhas. */
export function estiloDoNivel(codigo: string): EstiloDaRua {
  if (codigo === 'B1') return 'avenida';
  if (codigo === 'B2') return 'heights';
  return 'rua';
}

/**
 * O lote do fim da rua: o próximo bairro `em obra` (lona "EM BREVE"), `aberto` (portal com o caminhão de mudança,
 * quando dá para mudar) ou a `esquina` de volta ao bairro atual (quando o aluno revisita um bairro anterior).
 */
export interface LoteDoFim {
  estado: 'obra' | 'aberto' | 'esquina';
  codigo: string;
  bairro: string;
}

export interface LugarNaRua {
  tipo: TipoDeLugar;
  /** Código do tema, "obra" (o lote do fim, em qualquer estado) ou "casa-N". */
  id: string;
  x: number;
  w: number;
  desenho: DesenhoDePredio;
}

export interface Rua {
  lugares: LugarNaRua[];
  largura: number;
  estilo: EstiloDaRua;
  /** O lote do fim, quando há. */
  lote: LoteDoFim | null;
}

const CASAS: EstiloDeCasa[] = [
  { w: 180, cor: '#D98E6A', telhado: '#5E2F1A', moldura: '#FFF3DA', porta: '#2E5B4E', alturaDoTopo: 236, alta: false },
  { w: 200, cor: '#E9B949', telhado: '#8E3524', moldura: '#FFF3DA', porta: '#3E5578', alturaDoTopo: 200, alta: true },
  { w: 210, cor: '#8FA6D6', telhado: '#3E5578', moldura: '#FFFFFF', porta: '#C8432E', alturaDoTopo: 230, alta: false },
  { w: 190, cor: '#9DBF9A', telhado: '#4C6B4A', moldura: '#FFF7E8', porta: '#8E3524', alturaDoTopo: 214, alta: true },
  { w: 210, cor: '#C9B8E0', telhado: '#4A3F6B', moldura: '#FFFFFF', porta: '#B4461E', alturaDoTopo: 190, alta: true },
];

/** Os sobrados de tijolo da Maple Avenue: mais altos e estreitos que as casas da Maple Street. */
const SOBRADOS: EstiloDeSobrado[] = [
  { w: 190, cor: '#B5583F', cornija: '#4E2A1E', moldura: '#F4E7D0', porta: '#2E4A3E', alturaDoTopo: 70 },
  { w: 210, cor: '#8C5A48', cornija: '#3A2A26', moldura: '#F7EEDC', porta: '#7A2333', alturaDoTopo: 40 },
  { w: 200, cor: '#C9A27C', cornija: '#5E4630', moldura: '#FFFFFF', porta: '#2B4A7A', alturaDoTopo: 96 },
  { w: 190, cor: '#9E4636', cornija: '#3E1E16', moldura: '#F4E7D0', porta: '#3E5578', alturaDoTopo: 56 },
  { w: 210, cor: '#7E6A5A', cornija: '#2E2620', moldura: '#F2E6CC', porta: '#C8432E', alturaDoTopo: 84 },
];

/** As casas modernas da Maple Heights: concreto claro, um lado de ripas de madeira e varandas de vidro. */
const RESIDENCIAS: EstiloDeResidencia[] = [
  { w: 200, cor: '#E4E1DA', madeira: '#B07A4E', moldura: '#3A3F47', porta: '#2F6FBF', alturaDoTopo: 90 },
  { w: 210, cor: '#D6D9DD', madeira: '#8C5E3C', moldura: '#2E3440', porta: '#C8432E', alturaDoTopo: 60 },
  { w: 190, cor: '#EFE9DE', madeira: '#C49A6C', moldura: '#4A4F5C', porta: '#2F7A4A', alturaDoTopo: 110 },
  { w: 210, cor: '#CFD6D3', madeira: '#9E6B45', moldura: '#2E3440', porta: '#E8A42A', alturaDoTopo: 76 },
];

/** A casa de morador `indice` no estilo do bairro. */
function casaDoBairro(estilo: EstiloDaRua, indice: number): DesenhoDePredio {
  if (estilo === 'avenida') return sobrado(SOBRADOS[indice % SOBRADOS.length]);
  if (estilo === 'heights') return residencia(RESIDENCIAS[indice % RESIDENCIAS.length]);
  return casa(CASAS[indice % CASAS.length]);
}

/** A ordem dos lugares, sem posição: casa, casa, tema, tema, casa, tema, tema, …, obra, casa, casa. */
export function ordemDaRua(codigosDosTemas: string[], comObra: boolean): { tipo: TipoDeLugar; id: string }[] {
  let casas = 0;
  const umaCasa = () => ({ tipo: 'casa' as const, id: `casa-${casas++}` });
  const ordem: { tipo: TipoDeLugar; id: string }[] = [umaCasa(), umaCasa()];
  codigosDosTemas.forEach((codigo, indice) => {
    if (indice > 0 && indice % 2 === 0) ordem.push(umaCasa());
    ordem.push({ tipo: 'tema', id: codigo });
  });
  if (comObra) ordem.push({ tipo: 'obra', id: 'obra' });
  ordem.push(umaCasa(), umaCasa());
  return ordem;
}

/** O desenho do lote do fim pelo estado: lona "EM BREVE", portal com o caminhão de mudança ou portal sem ele. */
export function desenhoDoLote(lote: LoteDoFim): DesenhoDePredio {
  if (lote.estado === 'obra') return predioObra(lote.codigo);
  return predioPortal(lote.bairro, lote.codigo, lote.estado === 'aberto');
}

/**
 * A rua inteira. `lote`: o lote do fim (um código sozinho é a obra desse nível, como na apresentação); `estilo`:
 * casas de madeira (`rua`), sobrados de tijolo (`avenida`) ou casas modernas (`heights`).
 */
export function comporRua(codigosDosTemas: string[], lote: string | LoteDoFim | null, estilo: EstiloDaRua = 'rua'): Rua {
  const loteDoFim: LoteDoFim | null = typeof lote === 'string' ? { estado: 'obra', codigo: lote, bairro: '' } : lote;
  const lugares: LugarNaRua[] = [];
  let x = MARGEM;
  for (const { tipo, id } of ordemDaRua(codigosDosTemas, loteDoFim !== null)) {
    const indice = Number(id.slice(5));
    const desenho = tipo === 'casa'
      ? casaDoBairro(estilo, indice)
      : tipo === 'obra' ? desenhoDoLote(loteDoFim!)
        : predioDoTema(id);
    lugares.push({ tipo, id, x, w: desenho.w, desenho });
    x += desenho.w + VAO;
  }
  return { lugares, largura: x - VAO + MARGEM, estilo, lote: loteDoFim };
}

/** O centro (em unidades) de um lugar, para centralizar a rolagem nele. */
export function centroDoLugar(rua: Rua, id: string): number | null {
  const lugar = rua.lugares.find(l => l.id === id);
  return lugar ? lugar.x + lugar.w / 2 : null;
}

export type TipoDeObjeto = 'poste' | 'placa' | 'arvore' | 'banco' | 'cavalete' | 'arvoreVerde' | 'banca' | 'arvoreNova' | 'bicicletario';

export interface ObjetoDaFrente {
  tipo: TipoDeObjeto;
  x: number;
  /** Altura do objeto em unidades do desenho. */
  h: number;
}

export const ALTURA_DOS_OBJETOS: Readonly<Record<TipoDeObjeto, number>> = {
  poste: 400, placa: 420, arvore: 460, banco: 110, cavalete: 140, arvoreVerde: 480, banca: 190, arvoreNova: 420, bicicletario: 120,
};

/**
 * O primeiro plano: a placa da rua no começo, um poste entre cada par de lojas (e depois da obra), e o cavalete do
 * primeiro tema. Na Maple Street, uma árvore de outono e um banco diante de cada casa do meio; na Maple Avenue, uma
 * árvore verde e uma banca de jornal diante delas, e mais árvores diante da segunda e da penúltima casa; na Maple
 * Heights, uma árvore nova num canteiro e um bicicletário diante delas, e mais árvores novas nas pontas. (O
 * primeiro plano anda mais rápido que as lojas no parallax; peças baixas, como um hidrante, acabavam na frente
 * das pernas dos moradores.)
 */
export function objetosDaFrente(rua: Rua): ObjetoDaFrente[] {
  const objetos: ObjetoDaFrente[] = [{ tipo: 'placa', x: MARGEM - 60, h: ALTURA_DOS_OBJETOS.placa }];
  const { lugares } = rua;
  const avenida = rua.estilo === 'avenida';
  const heights = rua.estilo === 'heights';
  const comercio = (l: LugarNaRua) => l.tipo !== 'casa';
  for (let i = 0; i < lugares.length - 1; i++) {
    const [a, b] = [lugares[i], lugares[i + 1]];
    if (comercio(a) && (comercio(b) || a.tipo === 'obra')) {
      objetos.push({ tipo: 'poste', x: (a.x + a.w + b.x) / 2 - 30, h: ALTURA_DOS_OBJETOS.poste });
    }
  }
  const temas = lugares.filter(l => l.tipo === 'tema');
  const casasDoMeio = lugares.filter((l, i) => l.tipo === 'casa' && i > 1 && i < lugares.length - 2);
  for (const c of casasDoMeio) {
    if (heights) {
      objetos.push({ tipo: 'arvoreNova', x: c.x - 30, h: ALTURA_DOS_OBJETOS.arvoreNova });
      objetos.push({ tipo: 'bicicletario', x: c.x + c.w - 120, h: ALTURA_DOS_OBJETOS.bicicletario });
    } else if (avenida) {
      objetos.push({ tipo: 'arvoreVerde', x: c.x - 30, h: ALTURA_DOS_OBJETOS.arvoreVerde });
      objetos.push({ tipo: 'banca', x: c.x + c.w - 110, h: ALTURA_DOS_OBJETOS.banca });
    } else {
      objetos.push({ tipo: 'arvore', x: c.x - 20, h: ALTURA_DOS_OBJETOS.arvore });
      objetos.push({ tipo: 'banco', x: c.x + c.w - 70, h: ALTURA_DOS_OBJETOS.banco });
    }
  }
  if (avenida || heights) {
    const tipo = heights ? 'arvoreNova' : 'arvoreVerde';
    for (const c of [lugares[1], lugares[lugares.length - 2]]) {
      if (c?.tipo === 'casa') objetos.push({ tipo, x: c.x + c.w - 150, h: ALTURA_DOS_OBJETOS[tipo] });
    }
  }
  if (temas[0]) objetos.push({ tipo: 'cavalete', x: temas[0].x + temas[0].w - 60, h: ALTURA_DOS_OBJETOS.cavalete });
  return objetos;
}
