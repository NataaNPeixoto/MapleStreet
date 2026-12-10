export const SEGUNDOS_POR_LETRA = 0.068;
export const SEGUNDOS_POR_LETRA_LENTO = 0.105;

export interface VozDisponivel {
  name: string;
  lang: string;
}

export interface PerfilDeVoz {
  preferencias: string[];
  feminina: boolean;
}

/** Provisório: vozes do navegador parecidas com o personagem, até a entrega 05 definir as vozes da Azure. */
export const PERFIS_DE_VOZ: Record<string, PerfilDeVoz> = {
  lia: { preferencias: ['ava', 'emma', 'aria'], feminina: true },
  noah: { preferencias: ['eric', 'davis', 'steffan'], feminina: false },
  oliver: { preferencias: ['andrew', 'brian', 'christopher'], feminina: false },
  grace: { preferencias: ['michelle', 'jenny', 'sonia', 'libby'], feminina: true },
  theo: { preferencias: ['ana'], feminina: false },
  priya: { preferencias: ['jenny', 'aria', 'michelle'], feminina: true },
  marcus: { preferencias: ['guy', 'christopher', 'eric', 'roger'], feminina: false },
};

const NOMES_FEMININOS = /aria|jenny|ava|emma|michelle|samantha|zira|sonia|libby|female/i;
const NOMES_MASCULINOS = /guy|andrew|brian|christopher|eric|roger|david|mark|ryan|thomas|william|daniel|\bmale\b/i;

export function escolherVoz<T extends VozDisponivel>(vozes: T[], perfil: PerfilDeVoz): T | null {
  const emIngles = vozes.filter(voz => /^en/i.test(voz.lang));
  const naturais = emIngles.filter(voz => /natural|neural/i.test(voz.name));
  const genero = perfil.feminina ? NOMES_FEMININOS : NOMES_MASCULINOS;
  const pelaPreferencia = (lista: T[]) => {
    for (const nome of perfil.preferencias) {
      const expressao = new RegExp(`\\b${nome}\\b`, 'i');
      // Casa só no nome da voz (antes do " - "), nunca no idioma/país (ex.: "ana" não deve casar com "Canada").
      const voz = lista.find(candidata => expressao.test(candidata.name.split(' - ')[0]));
      if (voz) return voz;
    }
    return undefined;
  };
  return pelaPreferencia(naturais)
    ?? naturais.find(voz => genero.test(voz.name))
    ?? pelaPreferencia(emIngles)
    ?? emIngles.find(voz => genero.test(voz.name))
    ?? emIngles.find(voz => voz.lang === 'en-US')
    ?? emIngles[0]
    ?? null;
}

export interface PalavraPlanejada {
  palavra: string;
  /** Posição da palavra no texto, no mesmo formato do `charIndex` da Web Speech API. */
  posicao: number;
  /** Segundos desde o começo da fala. */
  inicio: number;
}

/** Quando cada palavra começa, estimado pelo número de letras; usado quando o navegador não informa os limites das palavras. */
export function planejarPalavras(texto: string, lento: boolean): { palavras: PalavraPlanejada[]; duracao: number } {
  const porLetra = lento ? SEGUNDOS_POR_LETRA_LENTO : SEGUNDOS_POR_LETRA;
  const pausaCurta = lento ? 0.12 : 0.07;
  const pausaLonga = lento ? 0.35 : 0.25;
  const palavras: PalavraPlanejada[] = [];
  let tempo = 0;
  for (const encontrada of texto.matchAll(/\S+/g)) {
    const palavra = encontrada[0];
    palavras.push({ palavra, posicao: encontrada.index ?? 0, inicio: tempo });
    tempo += palavra.replace(/[^a-z]/gi, '').length * porLetra + (/[,.!?]$/.test(palavra) ? pausaLonga : pausaCurta);
  }
  return { palavras, duracao: tempo };
}
