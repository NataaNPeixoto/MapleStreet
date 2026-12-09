import type { Ajuda } from './tipos';

/** A ajuda do nível com todos os campos: os ausentes (resposta antiga, ou sem `ajuda`) valem `false` — a ajuda de sempre. */
export function ajudaCompleta(ajuda?: Partial<Ajuda> | null): Required<Ajuda> {
  return {
    perguntasEmIngles: ajuda?.perguntasEmIngles ?? false,
    traducaoEscondida: ajuda?.traducaoEscondida ?? false,
    devagarSoDepoisDeOuvir: ajuda?.devagarSoDepoisDeOuvir ?? false,
    escutaFraseInteira: ajuda?.escutaFraseInteira ?? false,
    traducaoSoNoResumo: ajuda?.traducaoSoNoResumo ?? false,
    escutaFalaInteira: ajuda?.escutaFalaInteira ?? false,
    narracaoEmIngles: ajuda?.narracaoEmIngles ?? false,
  };
}
