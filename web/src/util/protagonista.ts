import type { Historia, Inicio, PersonagemResumo } from '../api/tipos';

/**
 * O protagonista da conta (Lia ou Noah, entrega 20, ADR 021) nos textos fixos em português: nome, artigo e pronomes
 * pelo gênero, para escrever "Ela acabou de chegar" / "Ele acabou de chegar" uma vez só. A API manda o código e o
 * nome; o gênero de cada protagonista fica aqui (um protagonista novo entra em `GENERO_DOS_PROTAGONISTAS`).
 */
export type GeneroDoProtagonista = 'feminino' | 'masculino';

export const LIA: PersonagemResumo = { codigo: 'lia', nome: 'Lia' };
export const NOAH: PersonagemResumo = { codigo: 'noah', nome: 'Noah' };

const GENERO_DOS_PROTAGONISTAS: Readonly<Record<string, GeneroDoProtagonista>> = { lia: 'feminino', noah: 'masculino' };

/** Os códigos dos protagonistas que o front conhece (têm ficha e gênero), na ordem da escolha. */
export const CODIGOS_DOS_PROTAGONISTAS: readonly string[] = Object.keys(GENERO_DOS_PROTAGONISTAS);

export function ehProtagonista(codigo: string): boolean {
  return Object.hasOwn(GENERO_DOS_PROTAGONISTAS, codigo);
}

export interface TextosDoProtagonista {
  codigo: string;
  nome: string;
  genero: GeneroDoProtagonista;
  /** "a" / "o". */
  o: string;
  /** "a Lia" / "o Noah". */
  oNome: string;
  /** "A Lia" / "O Noah" (começo de frase). */
  ONome: string;
  /** "da Lia" / "do Noah". */
  doNome: string;
  /** "com a Lia" / "com o Noah". */
  comNome: string;
  ele: string;
  Ele: string;
  dele: string;
  novo: string;
  recemChegado: string;
  bemVindo: string;
}

const maiuscula = (texto: string) => texto.charAt(0).toLocaleUpperCase('pt-BR') + texto.slice(1);

/** Nome, artigo e pronomes do protagonista; sem protagonista (resposta antiga), os da Lia. */
export function textosDoProtagonista(protagonista: PersonagemResumo | null | undefined): TextosDoProtagonista {
  const { codigo, nome } = protagonista ?? LIA;
  const genero = GENERO_DOS_PROTAGONISTAS[codigo] ?? 'feminino';
  const feminino = genero === 'feminino';
  const o = feminino ? 'a' : 'o';
  const ele = feminino ? 'ela' : 'ele';
  return {
    codigo, nome, genero, o, ele,
    oNome: `${o} ${nome}`,
    ONome: `${maiuscula(o)} ${nome}`,
    doNome: `d${o} ${nome}`,
    comNome: `com ${o} ${nome}`,
    Ele: maiuscula(ele),
    dele: feminino ? 'dela' : 'dele',
    novo: feminino ? 'nova' : 'novo',
    recemChegado: feminino ? 'recém-chegada' : 'recém-chegado',
    bemVindo: feminino ? 'bem-vinda' : 'bem-vindo',
  };
}

/**
 * Troca as marcas de um texto fixo pelo protagonista: `{o protagonista}` → "o Noah", `{O protagonista}` → "A Lia",
 * `{do protagonista}` → "da Lia", `{com o protagonista}` → "com o Noah",
 * `{nome}`, `{ele}`, `{Ele}`, `{dele}`, `{novo}`, `{recém-chegado}`, `{bem-vindo}`. Texto sem marcas volta igual.
 */
export function aplicarProtagonista(texto: string, protagonista: PersonagemResumo | null | undefined): string {
  if (!texto.includes('{')) return texto;
  const t = textosDoProtagonista(protagonista);
  const marcas: Record<string, string> = {
    'o protagonista': t.oNome, 'O protagonista': t.ONome, 'do protagonista': t.doNome, 'com o protagonista': t.comNome, nome: t.nome, ele: t.ele, Ele: t.Ele, dele: t.dele,
    novo: t.novo, 'recém-chegado': t.recemChegado, 'bem-vindo': t.bemVindo,
  };
  return texto.replace(/\{([^{}]+)\}/g, (marca, chave: string) => marcas[chave] ?? marca);
}

/** Uma frase de quem é cada protagonista (na escolha e na apresentação). */
const APRESENTACOES: Readonly<Record<string, string>> = {
  lia: 'Chegou com uma ecobag cheia e muita curiosidade. Já pede sempre o mesmo café.',
  noah: 'Designer, chegou de mochila, com uma planta e as chaves da casa nova. Puxa conversa com todo mundo.',
};

/** A frase de apresentação do protagonista; um protagonista sem frase própria "acabou de chegar". */
export function apresentacaoDoProtagonista(protagonista: PersonagemResumo): string {
  return APRESENTACOES[protagonista.codigo] ?? `${textosDoProtagonista(protagonista).ONome} acabou de chegar à Maple Street.`;
}

/** O protagonista da conta no início; numa resposta antiga (sem o campo), a Lia. */
export function protagonistaDoInicio(dados: Inicio): PersonagemResumo {
  return dados.usuario.protagonista ?? LIA;
}

/** Os protagonistas para a escolha (da API, por id); numa resposta antiga, a Lia e o Noah. */
export function protagonistasDoInicio(dados: Inicio): PersonagemResumo[] {
  return dados.protagonistas?.length ? dados.protagonistas : [LIA, NOAH];
}

/** O protagonista desta história: `historia.protagonista`; numa resposta antiga, o marcado no elenco ou a Lia. */
export function protagonistaDaHistoria(historia: Historia): PersonagemResumo {
  if (historia.protagonista) return historia.protagonista;
  const marcado = historia.personagens.find(personagem => personagem.protagonista);
  return marcado ? { codigo: marcado.codigo, nome: marcado.nome } : LIA;
}
