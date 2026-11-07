import type { Inicio } from './tipos';

export async function obterInicio(): Promise<Inicio> {
  const resposta = await fetch('/api/inicio');
  if (!resposta.ok) {
    throw new Error(`A API respondeu ${resposta.status} em /api/inicio`);
  }
  return (await resposta.json()) as Inicio;
}
