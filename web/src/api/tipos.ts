export interface PersonagemResumo {
  codigo: string;
  nome: string;
}

/**
 * Quanto a tela ajuda numa história do nível (ADR 018 e 019). No A2 tudo é falso (a ajuda de sempre); no B1: perguntas
 * em inglês (o texto já vem na língua certa), tradução atrás de um botão e escuta da frase inteira; no B2, além disso,
 * tradução só no resumo, "Devagar" só depois de ouvir, escuta da fala inteira e narração em inglês.
 *
 * Os campos do B2 são opcionais (uma resposta antiga não os traz) e valem `false` quando ausentes: use `ajudaCompleta`.
 * Precedência: `traducaoSoNoResumo` sobre `traducaoEscondida`; `escutaFalaInteira` sobre `escutaFraseInteira`.
 */
export interface Ajuda {
  perguntasEmIngles: boolean;
  traducaoEscondida: boolean;
  /** O "Devagar" só destrava depois de a fala tocar uma vez. */
  devagarSoDepoisDeOuvir: boolean;
  escutaFraseInteira: boolean;
  /** Nenhuma tradução durante a história (nem o "ver tradução"); as falas traduzidas aparecem no resumo. */
  traducaoSoNoResumo?: boolean;
  /** O áudio da escuta é uma fala inteira (pode ter duas frases): opções longas, uma por linha. */
  escutaFalaInteira?: boolean;
  /** A narração vem em inglês (`lang="en"`). */
  narracaoEmIngles?: boolean;
}

/** O nível exibido no início: `bairro` (Maple Street, Maple Avenue), `atual` (é o nível atual do usuário) e a ajuda. */
export interface NivelDoInicio {
  codigo: string;
  nome: string;
  temasConcluidos: number;
  totalDeTemas: number;
  bairro: string;
  atual: boolean;
  ajuda: Ajuda;
}

/** Um bairro do seletor: o nível atual ou um anterior. `concluido`: todos os lugares do nível concluídos. */
export interface NivelDoSeletor {
  codigo: string;
  nome: string;
  bairro: string;
  atual: boolean;
  concluido: boolean;
}

/**
 * O usuário da sessão no início. `protagonista`: com quem ele mora na Maple Street (Lia ou Noah, ADR 021).
 * `escolheuProtagonista`: falso só numa conta nova que ainda não escolheu — a rua mostra "Quem vai se mudar para a
 * Maple Street?". Os dois são opcionais no tipo para uma resposta antiga (vale a Lia, já escolhida).
 */
export interface UsuarioDoInicio {
  nome: string;
  protagonista?: PersonagemResumo;
  escolheuProtagonista?: boolean;
}

export interface Inicio {
  usuario: UsuarioDoInicio;
  /** Os personagens que podem ser protagonista (Lia e Noah), por id. Ausente numa resposta antiga. */
  protagonistas?: PersonagemResumo[];
  /** O nível exibido: o atual ou, com `?nivel=`, um anterior. `continuar` e `temas` são deste nível. */
  nivel: NivelDoInicio;
  /** Código do nível atual do usuário. */
  nivelAtual: string;
  /** O seletor de bairro: o nível atual e os anteriores com lugares, por ordem. */
  niveis: NivelDoSeletor[];
  xpTotal: number;
  palavrasParaReforcar: number;
  /** `preparandoHistoria`: o mesmo do tema sugerido (ver `TemaResumo`). */
  continuar: {
    codigoDoTema: string;
    nomeDoTema: string;
    tituloDaHistoria: string;
    personagens: PersonagemResumo[];
    preparandoHistoria: boolean;
    /** O degrau em jogo do tema sugerido. */
    degrau: DegrauResumo;
  } | null;
  temas: TemaResumo[];
  /** O nível seguinte ao **atual** (não ao exibido); nulo no último nível. */
  proximoNivel: ProximoNivel | null;
}

/**
 * `liberado`: todos os lugares do nível atual concluídos. `emBreve`: o seguinte ainda não tem lugares.
 * Dá para mudar de bairro (`POST /api/nivel/avancar`) com `liberado && !emBreve`.
 */
export interface ProximoNivel {
  codigo: string;
  nome: string;
  bairro: string;
  liberado: boolean;
  emBreve: boolean;
}

/** `POST /api/nivel/avancar` (200): o nível em que o usuário acabou de entrar. */
export interface NivelAvancado {
  codigo: string;
  nome: string;
  bairro: string;
}

/** Um degrau do lugar, resumido: "Degrau 2 · Escolher". */
export interface DegrauResumo {
  ordem: number;
  nome: string;
}

/**
 * Um degrau no balcão do lugar. `historiasConcluidas`/`acertoMedio` (0 a 1, nulo sem tentativas): histórias distintas
 * jogadas no degrau e a média da última tentativa de cada uma. `atual`: o primeiro não concluído (no máximo um por
 * lugar). `bloqueado`: depois do atual e ainda não concluído.
 */
export interface DegrauDoTema extends DegrauResumo {
  historiasConcluidas: number;
  minimoDeHistorias: number;
  acertoMedio: number | null;
  acertoMinimo: number;
  concluido: boolean;
  atual: boolean;
  bloqueado: boolean;
}

/** `concluido`: o lugar, com todos os degraus concluídos. `degrauAtual`: a ordem do degrau atual; nulo com o lugar concluído. */
export interface TemaResumo {
  codigo: string;
  nome: string;
  descricao: string;
  concluido: boolean;
  temHistoria: boolean;
  personagens: PersonagemResumo[];
  /** Sem história gerada pronta e com a reserva preparando uma (na fila, gerando ou esperando nova tentativa). */
  preparandoHistoria: boolean;
  degraus: DegrauDoTema[];
  degrauAtual: number | null;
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
  /** O protagonista **desta** história (a próxima vem na versão do protagonista da conta). Ausente numa resposta antiga: a Lia. */
  protagonista?: PersonagemResumo;
  tema: { codigo: string; nome: string; totalDeDegraus: number };
  /** O degrau da história (com `tema.totalDeDegraus`: "Degrau 2 de 3 · Escolher"). */
  degrau: DegrauResumo;
  personagens: PersonagemDaHistoria[];
  conteudo: ConteudoDaHistoria;
  /** O nível **da história** (uma do A2 rejogada no B1 continua do A2). */
  nivel: { codigo: string; nome: string; bairro: string };
  /** A ajuda do nível da história. */
  ajuda: Ajuda;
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
  /** O degrau da história, se esta tentativa o concluiu. */
  degrauConcluido: DegrauResumo | null;
  /** O degrau seguinte, quando um degrau foi concluído e não era o último. */
  proximoDegrau: DegrauResumo | null;
  /** Esta tentativa concluiu o último degrau que faltava no lugar. */
  lugarConcluido: boolean;
}

export interface HistoriaJogada {
  historiaId: number;
  titulo: string;
  concluidaEm: string;
  acertos: number;
  totalDeInteracoes: number;
  xpGanho: number;
  degrau: DegrauResumo;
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
