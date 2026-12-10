import { irPara, PAGINAS } from '../util/navegar';
import type {
  AudioPreparado, DadosDeCadastro, DadosDeEntrada, ErrosDeAcesso, Historia, Historico, Inicio, NivelAvancado, NovaTentativa,
  ResultadoDaTentativa, ResultadoDoAcesso, Sessao,
} from './tipos';

/** A API respondeu 401: não há sessão aberta (ou ela expirou). Quem a recebe já foi mandado para a apresentação. */
export class SemSessaoErro extends Error {
  constructor() {
    super('Sua sessão terminou. Entre de novo para continuar');
  }
}

/**
 * Toda chamada às rotas protegidas passa por aqui: um 401 manda para a página de apresentação
 * (`/bem-vindo.html`) e rejeita com `SemSessaoErro`, para a página não mostrar um erro antes de sair.
 */
async function chamar(endereco: string, opcoes?: RequestInit): Promise<Response> {
  const resposta = await fetch(endereco, opcoes);
  if (resposta.status === 401) {
    irPara(PAGINAS.boasVindas);
    throw new SemSessaoErro();
  }
  return resposta;
}

async function lerJson<T>(resposta: Response, oQue: string): Promise<T> {
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao ${oQue}`);
  }
  return (await resposta.json()) as T;
}

const comJson = (metodo: string, corpo: unknown): RequestInit => ({
  method: metodo,
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify(corpo),
});

// ---------- sessão ----------

/** Confere a sessão no início de cada página do app; sem sessão, vai para a apresentação (e rejeita com `SemSessaoErro`). */
export async function exigirSessao(): Promise<Sessao> {
  return lerJson<Sessao>(await chamar('/api/sessao'), 'conferir a sessão');
}

/** Para as páginas públicas: a sessão aberta ou `null` (sem redirecionar). Falha de rede também conta como `null`. */
export async function consultarSessao(): Promise<Sessao | null> {
  try {
    const resposta = await fetch('/api/sessao');
    return resposta.ok ? ((await resposta.json()) as Sessao) : null;
  } catch {
    return null;
  }
}

const MENSAGENS_PADRAO: Record<number, string> = {
  401: 'Usuário ou senha incorretos.',
  409: 'Esse nome de usuário já está em uso.',
  423: 'Muitas tentativas. Tente de novo em alguns minutos.',
};

/**
 * Traduz a resposta de `POST /api/contas` ou `POST /api/sessao` em sessão aberta ou erros para o formulário:
 * no 400 (ValidationProblem) os erros vão para os campos; nos demais, uma mensagem geral (o `detail` da API, se houver).
 */
export async function interpretarAcesso(resposta: Response): Promise<ResultadoDoAcesso> {
  if (resposta.ok) {
    return { ok: true, sessao: (await resposta.json()) as Sessao };
  }
  const corpo = await resposta.json().catch(() => null) as { detail?: unknown; errors?: Record<string, unknown> } | null;
  if (resposta.status === 400 && corpo?.errors) {
    const erros: ErrosDeAcesso = {};
    // O ASP.NET pode devolver as chaves em PascalCase ("NomeDeUsuario"); compara sem caixa.
    for (const [chave, mensagens] of Object.entries(corpo.errors)) {
      const primeira = Array.isArray(mensagens) ? String(mensagens[0] ?? '') : '';
      if (!primeira) continue;
      const campo = chave.toLowerCase();
      if (campo === 'nomedeusuario') erros.nomeDeUsuario = primeira;
      else if (campo === 'senha') erros.senha = primeira;
      else erros.geral ??= primeira;
    }
    if (erros.nomeDeUsuario || erros.senha || erros.geral) return { ok: false, erros };
  }
  const detalhe = typeof corpo?.detail === 'string' && corpo.detail ? corpo.detail : undefined;
  return {
    ok: false,
    erros: { geral: detalhe ?? MENSAGENS_PADRAO[resposta.status] ?? `O servidor respondeu ${resposta.status}. Tente de novo.` },
  };
}

async function acessar(endereco: string, dados: unknown): Promise<ResultadoDoAcesso> {
  try {
    return await interpretarAcesso(await fetch(endereco, comJson('POST', dados)));
  } catch {
    return { ok: false, erros: { geral: 'Não foi possível falar com o servidor. Confira a conexão e tente de novo.' } };
  }
}

/** Cria a conta e já abre a sessão (cookie). */
export function criarConta(dados: DadosDeCadastro): Promise<ResultadoDoAcesso> {
  return acessar('/api/contas', dados);
}

/** Abre a sessão; `lembrar` mantém o cookie depois de fechar o navegador. */
export function entrar(dados: DadosDeEntrada): Promise<ResultadoDoAcesso> {
  return acessar('/api/sessao', dados);
}

/** Encerra a sessão e volta para a apresentação (mesmo se a chamada falhar, a página sai do app). */
export async function sair(): Promise<void> {
  try {
    await fetch('/api/sessao', { method: 'DELETE' });
  } catch {
    // Sem rede o cookie pode continuar valendo, mas a apresentação confere a sessão e devolve para o início.
  }
  irPara(PAGINAS.boasVindas);
}

// ---------- app ----------

/** A API respondeu 403: o lugar (ou o bairro pedido) é de um nível que o usuário ainda não alcançou. */
export class NivelNaoAlcancadoErro extends Error {
  constructor(mensagem = 'Este lugar fica num bairro que você ainda não alcançou') {
    super(mensagem);
  }
}

/** O início do nível atual ou, com `nivel` (código), de um nível anterior (revisitar o bairro). */
export async function obterInicio(nivel?: string): Promise<Inicio> {
  const endereco = nivel ? `/api/inicio?nivel=${encodeURIComponent(nivel)}` : '/api/inicio';
  const resposta = await chamar(endereco);
  if (resposta.status === 403) throw new NivelNaoAlcancadoErro('Esse bairro ainda não abriu para você');
  if (resposta.status === 404 && nivel) throw new NivelNaoAlcancadoErro('Esse bairro não existe');
  return lerJson<Inicio>(resposta, 'buscar o início');
}

export type ResultadoDoAvanco = { ok: true; nivel: NivelAvancado } | { ok: false; mensagem: string };

const SEM_CONEXAO = 'Não foi possível falar com o servidor. Confira a conexão e tente de novo.';

/** O `detail` de um ProblemDetails ou, sem ele, "O servidor respondeu N". */
async function mensagemDoErro(resposta: Response): Promise<string> {
  const corpo = await resposta.json().catch(() => null) as { detail?: unknown } | null;
  const detalhe = typeof corpo?.detail === 'string' && corpo.detail ? corpo.detail : null;
  return detalhe ?? `O servidor respondeu ${resposta.status}. Tente de novo.`;
}

/**
 * Entra no próximo nível (`POST /api/nivel/avancar`). `409` (lugares por concluir ou nenhum nível seguinte) e outras
 * falhas voltam como mensagem para a tela, com o `detail` da API quando houver.
 */
export async function avancarNivel(): Promise<ResultadoDoAvanco> {
  let resposta: Response;
  try {
    resposta = await chamar('/api/nivel/avancar', { method: 'POST' });
  } catch (erro) {
    if (erro instanceof SemSessaoErro) throw erro;
    return { ok: false, mensagem: SEM_CONEXAO };
  }
  if (resposta.ok) return { ok: true, nivel: (await resposta.json()) as NivelAvancado };
  return { ok: false, mensagem: await mensagemDoErro(resposta) };
}

export type ResultadoDaEscolha = { ok: true } | { ok: false; mensagem: string };

/**
 * Escolhe ou troca o protagonista da conta (`PUT /api/conta/protagonista`, ADR 021): `204` → ok; o `400` (código que
 * não é de um protagonista) e outras falhas voltam como mensagem para a tela, com o `detail` da API quando houver.
 * O progresso não muda; a próxima história de cada lugar passa a ser a versão do protagonista novo.
 */
export async function escolherProtagonista(codigo: string): Promise<ResultadoDaEscolha> {
  let resposta: Response;
  try {
    resposta = await chamar('/api/conta/protagonista', comJson('PUT', { codigo }));
  } catch (erro) {
    if (erro instanceof SemSessaoErro) throw erro;
    return { ok: false, mensagem: SEM_CONEXAO };
  }
  return resposta.ok ? { ok: true } : { ok: false, mensagem: await mensagemDoErro(resposta) };
}

export async function obterProximaHistoria(codigoDoTema: string): Promise<Historia> {
  const resposta = await chamar(`/api/temas/${encodeURIComponent(codigoDoTema)}/proxima-historia`);
  if (resposta.status === 404) {
    throw new Error('Ainda não há história pronta para este tema');
  }
  if (resposta.status === 403) throw new NivelNaoAlcancadoErro();
  return lerJson<Historia>(resposta, 'buscar a história');
}

export async function obterHistoria(id: number): Promise<Historia> {
  const resposta = await chamar(`/api/historias/${id}`);
  if (resposta.status === 404) {
    throw new Error('Esta história não existe mais');
  }
  if (resposta.status === 403) throw new NivelNaoAlcancadoErro();
  return lerJson<Historia>(resposta, 'buscar a história');
}

export async function registrarTentativa(historiaId: number, tentativa: NovaTentativa): Promise<ResultadoDaTentativa> {
  const resposta = await chamar(`/api/historias/${historiaId}/tentativas`, comJson('POST', tentativa));
  return lerJson<ResultadoDaTentativa>(resposta, 'salvar o resultado');
}

export async function obterHistorico(): Promise<Historico> {
  return lerJson<Historico>(await chamar('/api/historico'), 'buscar o histórico');
}

/** A voz do servidor ainda não está pronta (modelo baixando ou desligado): use a voz do navegador. */
export class VozIndisponivelErro extends Error {}

/** Pede ao servidor o áudio de uma fala (gera na primeira vez, depois vem do cache). */
export async function prepararAudio(texto: string, personagem: string, lento: boolean, sinal?: AbortSignal): Promise<AudioPreparado> {
  const resposta = await chamar('/api/audios', { ...comJson('POST', { texto, personagem, lento }), signal: sinal });
  if (resposta.status === 503) throw new VozIndisponivelErro('A voz ainda está sendo preparada');
  return lerJson<AudioPreparado>(resposta, 'preparar o áudio');
}

export const enderecoDoAudio = (hash: string) => `/api/audios/${hash}`;
