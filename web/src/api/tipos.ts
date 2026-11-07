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

export type Emocao = 'neutra' | 'feliz' | 'triste' | 'confusa' | 'surpresa';

export interface Trecho {
  en: string;
  pt: string;
}

export interface Fala {
  falante: string;
  emocao: Emocao;
  trechos: Trecho[];
}

interface InteracaoComOpcoes {
  termo: string;
  pergunta: string;
  opcoes: string[];
  correta: number;
}

export type Passo =
  | { tipo: 'narracao'; texto: string }
  | ({ tipo: 'fala' } & Fala)
  | ({ tipo: 'compreensao' } & InteracaoComOpcoes)
  | ({ tipo: 'suaVez'; falaSeguinte: Fala } & InteracaoComOpcoes)
  | ({ tipo: 'escuta'; falante: string; audio: string } & InteracaoComOpcoes)
  | {
      tipo: 'completar';
      termo: string;
      pergunta: string;
      textoAntes: string;
      textoDepois: string;
      respostas: string[];
      dica: string;
      falaSeguinte: Fala;
    };

export interface TermoDoVocabulario {
  en: string;
  pt: string;
  reforco: boolean;
}

export interface ConteudoDaHistoria {
  titulo: string;
  tituloPt: string;
  situacao: string;
  passos: Passo[];
  vocabulario: TermoDoVocabulario[];
}

export interface PersonagemDaHistoria {
  codigo: string;
  nome: string;
  protagonista: boolean;
}

export interface Historia {
  id: number;
  titulo: string;
  tema: { codigo: string; nome: string };
  personagens: PersonagemDaHistoria[];
  conteudo: ConteudoDaHistoria;
}
