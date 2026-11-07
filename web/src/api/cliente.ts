import type { Historia, Inicio } from './tipos';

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
