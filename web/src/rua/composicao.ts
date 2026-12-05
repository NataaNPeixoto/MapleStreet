import { casa, predioDoTema, predioObra, type DesenhoDePredio, type EstiloDeCasa } from './predios';

/**
 * Onde cada coisa fica na rua (função pura, testada em `composicao.test.ts`): duas casas no começo, as lojas dos
 * temas de duas em duas com uma casa entre os pares, o lote do próximo nível em obra e mais duas casas no fim.
 * Posições em unidades do desenho; a cena multiplica pela escala.
 */
export const MARGEM = 70;
export const VAO = 26;

export type TipoDeLugar = 'casa' | 'tema' | 'obra';

export interface LugarNaRua {
  tipo: TipoDeLugar;
  /** Código do tema, "obra" ou "casa-N". */
  id: string;
  x: number;
  w: number;
  desenho: DesenhoDePredio;
}

export interface Rua {
  lugares: LugarNaRua[];
  largura: number;
}

const CASAS: EstiloDeCasa[] = [
  { w: 180, cor: '#D98E6A', telhado: '#5E2F1A', moldura: '#FFF3DA', porta: '#2E5B4E', alturaDoTopo: 236, alta: false },
  { w: 200, cor: '#E9B949', telhado: '#8E3524', moldura: '#FFF3DA', porta: '#3E5578', alturaDoTopo: 200, alta: true },
  { w: 210, cor: '#8FA6D6', telhado: '#3E5578', moldura: '#FFFFFF', porta: '#C8432E', alturaDoTopo: 230, alta: false },
  { w: 190, cor: '#9DBF9A', telhado: '#4C6B4A', moldura: '#FFF7E8', porta: '#8E3524', alturaDoTopo: 214, alta: true },
  { w: 210, cor: '#C9B8E0', telhado: '#4A3F6B', moldura: '#FFFFFF', porta: '#B4461E', alturaDoTopo: 190, alta: true },
];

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

export function comporRua(codigosDosTemas: string[], proximoNivel: string | null): Rua {
  const lugares: LugarNaRua[] = [];
  let x = MARGEM;
  for (const { tipo, id } of ordemDaRua(codigosDosTemas, proximoNivel !== null)) {
    const desenho = tipo === 'casa' ? casa(CASAS[Number(id.slice(5)) % CASAS.length])
      : tipo === 'obra' ? predioObra(proximoNivel ?? undefined)
        : predioDoTema(id);
    lugares.push({ tipo, id, x, w: desenho.w, desenho });
    x += desenho.w + VAO;
  }
  return { lugares, largura: x - VAO + MARGEM };
}

/** O centro (em unidades) de um lugar, para centralizar a rolagem nele. */
export function centroDoLugar(rua: Rua, id: string): number | null {
  const lugar = rua.lugares.find(l => l.id === id);
  return lugar ? lugar.x + lugar.w / 2 : null;
}

export type TipoDeObjeto = 'poste' | 'placa' | 'arvore' | 'banco' | 'hidrante' | 'cavalete';

export interface ObjetoDaFrente {
  tipo: TipoDeObjeto;
  x: number;
  /** Altura do objeto em unidades do desenho. */
  h: number;
}

export const ALTURA_DOS_OBJETOS: Readonly<Record<TipoDeObjeto, number>> = {
  poste: 400, placa: 420, arvore: 460, banco: 110, hidrante: 100, cavalete: 140,
};

/**
 * O primeiro plano: a placa da rua no começo, um poste entre cada par de lojas (e depois da obra), uma árvore e um
 * banco diante de cada casa do meio, o cavalete do primeiro tema e um hidrante diante do último.
 */
export function objetosDaFrente(rua: Rua): ObjetoDaFrente[] {
  const objetos: ObjetoDaFrente[] = [{ tipo: 'placa', x: MARGEM - 60, h: ALTURA_DOS_OBJETOS.placa }];
  const { lugares } = rua;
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
    objetos.push({ tipo: 'arvore', x: c.x - 20, h: ALTURA_DOS_OBJETOS.arvore });
    objetos.push({ tipo: 'banco', x: c.x + c.w - 70, h: ALTURA_DOS_OBJETOS.banco });
  }
  if (temas[0]) objetos.push({ tipo: 'cavalete', x: temas[0].x + temas[0].w - 60, h: ALTURA_DOS_OBJETOS.cavalete });
  if (temas.length > 1) objetos.push({ tipo: 'hidrante', x: temas[temas.length - 1].x + 20, h: ALTURA_DOS_OBJETOS.hidrante });
  return objetos;
}
