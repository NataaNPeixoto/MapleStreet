import type { Visema } from './tipos';

const VISEMA_POR_LETRA: Record<string, Visema> = {
  a: 'A', i: 'A', e: 'E', o: 'O', u: 'U', w: 'U', q: 'U', m: 'X', b: 'X', p: 'X', f: 'F', v: 'F',
};

export interface MudancaDeBoca {
  visema: Visema;
  tempo: number;
}

export function visemaDaLetra(letra: string): Visema {
  return VISEMA_POR_LETRA[letra.toLowerCase()] ?? 'L';
}

/** Formatos de boca de uma palavra estimados pelas letras, até a entrega 05 trazer os visemas da Azure. */
export function sequenciaDeVisemas(palavra: string, duracaoPorLetra: number): MudancaDeBoca[] {
  const letras = palavra.toLowerCase().replace(/[^a-z]/g, '');
  const sequencia: MudancaDeBoca[] = [];
  [...letras].forEach((letra, indice) => {
    const visema = visemaDaLetra(letra);
    if (sequencia.at(-1)?.visema !== visema) {
      sequencia.push({ visema, tempo: indice * duracaoPorLetra });
    }
  });
  sequencia.push({ visema: 'X', tempo: letras.length * duracaoPorLetra });
  return sequencia;
}
