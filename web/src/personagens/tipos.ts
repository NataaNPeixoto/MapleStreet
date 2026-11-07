export type NomeDaExpressao = 'neutra' | 'feliz' | 'triste' | 'confusa' | 'surpresa';
export type FormaDaBoca = 'repouso' | 'sorrisoTorto' | 'sorriso' | 'tristeza' | 'duvida' | 'espanto';
export type Visema = 'X' | 'A' | 'E' | 'O' | 'U' | 'F' | 'L';
export type Gesto = 'queixo' | 'rosto';
export type EfeitoVisual = 'duvida' | 'espanto';
export type Lado = 'esquerdo' | 'direito';

export interface PosicaoDaSobrancelha {
  y: number;
  rotacao: number;
}

export interface Expressao {
  sobrancelhaEsquerda: PosicaoDaSobrancelha;
  sobrancelhaDireita: PosicaoDaSobrancelha;
  escalaDosOlhos: number;
  /** 0 = olho aberto, 1 = fechado. */
  palpebra: number;
  boca: FormaDaBoca;
  /** Graus de inclinação da cabeça. */
  inclinacao: number;
  /** Deslocamento das pupilas; null = olhar padrão do personagem. */
  olhar: [number, number] | null;
  gesto: Gesto | null;
  efeito: EfeitoVisual | null;
}

export interface Pele {
  base: string;
  palpebra: string;
  orelha: string;
  pescoco: string;
  nariz: string;
  bochecha: string;
  opacidadeDaBochecha: number;
}

export interface Bracos {
  /** Coordenada x dos ombros esquerdo e direito. */
  ombros: [number, number];
  largura: number;
  manga: string;
  mangaLonga?: boolean;
  punho?: string;
}

/** Trechos de SVG próprios do personagem, na ordem em que são desenhados. */
export interface CamadasDaFicha {
  pernas: string;
  costas?: string;
  tronco: string;
  frenteDoTronco?: string;
  nuca?: string;
  rosto?: string;
  brincos?: string;
  sobRosto?: string;
  cabeloFrontal?: string;
  sobreRosto?: string;
}

export interface FichaDePersonagem {
  codigo: string;
  nome: string;
  escala?: number;
  pele: Pele;
  sobrancelha: { cor: string; espessura: number };
  bracos: Bracos;
  expressoesProprias?: Partial<Record<NomeDaExpressao, Partial<Expressao>>>;
  camadas: CamadasDaFicha;
}
