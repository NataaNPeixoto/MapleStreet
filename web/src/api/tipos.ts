export interface PersonagemResumo {
  codigo: string;
  nome: string;
}

export interface Inicio {
  usuario: { nome: string };
  nivel: { codigo: string; nome: string; temasConcluidos: number; totalDeTemas: number };
  xpTotal: number;
  palavrasParaReforcar: number;
  /** `preparandoHistoria`: o mesmo do tema sugerido (ver `TemaResumo`). */
  continuar: {
    codigoDoTema: string;
    nomeDoTema: string;
    tituloDaHistoria: string;
    personagens: PersonagemResumo[];
    preparandoHistoria: boolean;
  } | null;
  temas: TemaResumo[];
  /** O nível seguinte; `liberado` quando todos os temas do atual foram concluídos. Nulo no último nível. */
  proximoNivel: ProximoNivel | null;
}

export interface ProximoNivel {
  codigo: string;
  nome: string;
  liberado: boolean;
}

export interface TemaResumo {
  codigo: string;
  nome: string;
  descricao: string;
  minimoDeHistorias: number;
  acertoMinimo: number;
  historiasConcluidas: number;
  acertoMedio: number | null;
  concluido: boolean;
  temHistoria: boolean;
  personagens: PersonagemResumo[];
  /** Sem história gerada pronta e com a reserva preparando uma (na fila, gerando ou esperando nova tentativa). */
  preparandoHistoria: boolean;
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
  /** Só na próxima história do tema: o usuário já terminou esta (pelo id, sempre falso). */
  jaJogada: boolean;
  /** Só na próxima história do tema: a reserva está preparando uma nova. */
  novaEmPreparo: boolean;
}

export interface RespostaEnviada {
  indiceDoPasso: number;
  opcao: number | null;
  texto: string | null;
}

export interface NovaTentativa {
  iniciadaEm: string;
  respostas: RespostaEnviada[];
}

export interface ResultadoDaTentativa {
  acertos: number;
  totalDeInteracoes: number;
  xpGanho: number;
  termosErrados: string[];
}

export interface HistoriaJogada {
  historiaId: number;
  titulo: string;
  concluidaEm: string;
  acertos: number;
  totalDeInteracoes: number;
  xpGanho: number;
}

export interface Historico {
  temas: { codigo: string; nome: string; historias: HistoriaJogada[] }[];
}

/** Um fonema do áudio gerado no servidor, com início e fim em segundos. */
export interface Fonema {
  simbolo: string;
  inicio: number;
  fim: number;
}

export interface AudioPreparado {
  hash: string;
  /** Duração do áudio em segundos. */
  duracao: number;
  fonemas: Fonema[];
}

// ---------- contas e sessão ----------

/** `GET /api/sessao`, e a resposta de criar conta ou entrar. */
export interface Sessao {
  nome: string;
}

export interface DadosDeCadastro {
  nomeDeUsuario: string;
  senha: string;
}

export interface DadosDeEntrada extends DadosDeCadastro {
  /** Manter conectado depois de fechar o navegador. */
  lembrar: boolean;
}

/** Erros de criar conta ou entrar: por campo (400) ou uma mensagem geral (401, 409, 423, falha de rede). */
export interface ErrosDeAcesso {
  nomeDeUsuario?: string;
  senha?: string;
  geral?: string;
}

export type ResultadoDoAcesso = { ok: true; sessao: Sessao } | { ok: false; erros: ErrosDeAcesso };
