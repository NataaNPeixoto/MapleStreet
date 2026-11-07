export interface Inicio {
  usuario: { nome: string };
  nivel: { codigo: string; nome: string };
  temas: TemaResumo[];
}

export interface TemaResumo {
  codigo: string;
  nome: string;
  descricao: string;
  minimoDeHistorias: number;
  personagens: string[];
}
