import type { Fonema } from '../api/tipos';
import type { Visema } from '../personagens/tipos';

/**
 * Os símbolos vêm do fonemizador Misaki (usado pelo Kokoro no servidor), um caractere por fonema, em IPA.
 * Diferenças do IPA comum: os ditongos chegam como uma letra maiúscula só — `A` (eɪ), `I` (aɪ), `O` (oʊ),
 * `W` (aʊ), `Y` (ɔɪ) — e as africadas como `ʤ` e `ʧ`. Marcas de tonicidade (`ˈ` `ˌ`), alongamento (`ː`),
 * espaços e pontuação também chegam como "fonemas", com duração própria, mas não mudam a boca.
 */
const VISEMA_POR_SIMBOLO: Record<string, Visema> = {};

function definir(simbolos: string, visema: Visema): void {
  for (const simbolo of simbolos) VISEMA_POR_SIMBOLO[simbolo] = visema;
}

// Vogais abertas e os ditongos que começam abertos (aɪ, aʊ).
definir('aɑæʌɐIW', 'A');
// Vogais médias/fechadas não arredondadas, schwas e o ditongo eɪ.
definir('eɛəɪiɚɜᵻᵊA', 'E');
// Vogais arredondadas médias e os ditongos oʊ e ɔɪ.
definir('oɔɒOY', 'O');
// Vogais arredondadas fechadas e o w.
definir('uʊw', 'U');
// Lábios fechados.
definir('mbp', 'X');
// Lábio inferior nos dentes.
definir('fv', 'F');
// Consoantes de língua/garganta: boca entreaberta.
definir('ltdnszʃʒθðkɡghɹrjʤʧɾʔŋɫ', 'L');

/** Símbolos que não mudam a boca: tonicidade, alongamento e espaços. A pontuação é tratada à parte. */
const MARCAS = new Set(['ˈ', 'ˌ', 'ː']);

/** Pausa a partir da qual a boca fecha entre palavras ou frases. */
const SEGUNDOS_DE_PAUSA_QUE_FECHA_A_BOCA = 0.15;

const ehEspacoOuPontuacao = (simbolo: string) => /^[\s\p{P}\p{S}]*$/u.test(simbolo);

/** Visema do kit para um fonema do Misaki, ou null quando o símbolo não muda a boca. */
export function visemaDoFonema(simbolo: string): Visema | null {
  const visema = VISEMA_POR_SIMBOLO[simbolo];
  if (visema) return visema;
  if (MARCAS.has(simbolo) || ehEspacoOuPontuacao(simbolo)) return null;
  // Algum símbolo raro que não está nas tabelas: se é letra, trata como consoante comum.
  return /^\p{L}$/u.test(simbolo) ? 'L' : null;
}

export interface MudancaDeVisema {
  /** Segundos desde o começo do áudio. */
  tempo: number;
  visema: Visema;
}

/** Quando a boca troca de formato ao longo do áudio: só as mudanças, terminando fechada no fim do último fonema. */
export function linhaDosVisemas(fonemas: Fonema[]): MudancaDeVisema[] {
  const linha: MudancaDeVisema[] = [];
  const mudar = (tempo: number, visema: Visema) => {
    if (linha.at(-1)?.visema !== visema) linha.push({ tempo, visema });
  };
  for (const fonema of fonemas) {
    const visema = visemaDoFonema(fonema.simbolo);
    if (visema) {
      mudar(fonema.inicio, visema);
    } else if (!MARCAS.has(fonema.simbolo) && fonema.fim - fonema.inicio >= SEGUNDOS_DE_PAUSA_QUE_FECHA_A_BOCA) {
      mudar(fonema.inicio, 'X');
    }
  }
  const ultimo = fonemas.at(-1);
  if (ultimo) mudar(ultimo.fim, 'X');
  return linha;
}

/** Tempo de início de cada palavra: o primeiro som depois de um espaço (ou do começo). */
export function inicioDasPalavras(fonemas: Fonema[]): number[] {
  const inicios: number[] = [];
  let esperandoPalavra = true;
  for (const fonema of fonemas) {
    if (/^\s+$/u.test(fonema.simbolo)) {
      esperandoPalavra = true;
    } else if (esperandoPalavra && visemaDoFonema(fonema.simbolo)) {
      inicios.push(fonema.inicio);
      esperandoPalavra = false;
    }
  }
  return inicios;
}
