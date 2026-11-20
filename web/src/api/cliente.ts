import type { AudioPreparado, Historia, Historico, Inicio, NovaTentativa, ResultadoDaTentativa } from './tipos';

async function lerJson<T>(resposta: Response, oQue: string): Promise<T> {
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao ${oQue}`);
  }
  return (await resposta.json()) as T;
}

export async function obterInicio(): Promise<Inicio> {
  const resposta = await fetch('/api/inicio');
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em /api/inicio`);
  }
  return (await resposta.json()) as Inicio;
}

export async function obterProximaHistoria(codigoDoTema: string): Promise<Historia> {
  const resposta = await fetch(`/api/temas/${encodeURIComponent(codigoDoTema)}/proxima-historia`);
  if (resposta.status === 404) {
    throw new Error('Ainda não há história pronta para este tema');
  }
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} ao buscar a história`);
  }
  return (await resposta.json()) as Historia;
}

export async function obterHistoria(id: number): Promise<Historia> {
  const resposta = await fetch(`/api/historias/${id}`);
  if (resposta.status === 404) {
    throw new Error('Esta história não existe mais');
  }
  return lerJson<Historia>(resposta, 'buscar a história');
}

export async function registrarTentativa(historiaId: number, tentativa: NovaTentativa): Promise<ResultadoDaTentativa> {
  const resposta = await fetch(`/api/historias/${historiaId}/tentativas`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(tentativa),
  });
  return lerJson<ResultadoDaTentativa>(resposta, 'salvar o resultado');
}

export async function obterHistorico(): Promise<Historico> {
  return lerJson<Historico>(await fetch('/api/historico'), 'buscar o histórico');
}

/** A voz do servidor ainda não está pronta (modelo baixando ou desligado): use a voz do navegador. */
export class VozIndisponivelErro extends Error {}

/** Pede ao servidor o áudio de uma fala (gera na primeira vez, depois vem do cache). */
export async function prepararAudio(texto: string, personagem: string, lento: boolean, sinal?: AbortSignal): Promise<AudioPreparado> {
  const resposta = await fetch('/api/audios', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ texto, personagem, lento }),
    signal: sinal,
  });
  if (resposta.status === 503) throw new VozIndisponivelErro('A voz ainda está sendo preparada');
  return lerJson<AudioPreparado>(resposta, 'preparar o áudio');
}

export const enderecoDoAudio = (hash: string) => `/api/audios/${hash}`;
