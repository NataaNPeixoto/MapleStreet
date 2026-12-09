import type { DegrauResumo } from '../api/tipos';

/** "Degrau 2 de 3 · Escolher": como o balcão, a barra da história e o resumo nomeiam um degrau do lugar. */
export function rotuloDoDegrau(degrau: DegrauResumo, totalDeDegraus: number): string {
  return `Degrau ${degrau.ordem} de ${totalDeDegraus} · ${degrau.nome}`;
}
