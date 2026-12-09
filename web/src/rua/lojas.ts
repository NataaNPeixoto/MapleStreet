import type { Hora } from '../visual/hora';

/**
 * Registro das lojas da Maple Street por código de tema (ADR 016): a cor da loja (sombra do cartão e trilho de
 * progresso), a cor do texto da faixa (AA sobre o cartão claro), o nome do lugar no botão ("Entrar no café") e a
 * "voz" da loja — uma frase por hora do dia, na terceira pessoa quando fala dos moradores.
 * Um tema sem registro (ex.: um tema futuro do B1) usa a loja genérica e a descrição do próprio tema.
 */
export interface Loja {
  cor: string;
  corDoTexto: string;
  /** "Entrar no café", "Entrar na farmácia". */
  entrar: string;
  voz: Record<Hora, string> | null;
}

const LOJAS: Readonly<Record<string, Loja>> = {
  cafe: {
    cor: '#C8432E', corDoTexto: '#A2351F', entrar: 'Entrar no café',
    voz: {
      manha: 'Cheirinho de café passado agora. O Marcus já separou as xícaras.',
      tarde: 'Hora do café da tarde. O Marcus jura que o bolo de canela é de hoje.',
      entardecer: 'Últimas xícaras do dia — e uma história fresquinha esperando no balcão.',
      noite: 'O café já baixou metade da porta, mas o Marcus ainda serve mais uma.',
    },
  },
  restaurante: {
    cor: '#2E5B4E', corDoTexto: '#2E5B4E', entrar: 'Entrar no bistrô',
    voz: {
      manha: 'Ainda fechado, mas o Ben já está cortando cebola para o almoço.',
      tarde: 'O Ben está montando as mesas para o jantar.',
      entardecer: 'As velas acabaram de acender. Mesa para dois, sem pressa.',
      noite: 'Casa cheia e cheiro de manjericão. O Ben guardou um canto.',
    },
  },
  saude: {
    cor: '#1E7767', corDoTexto: '#16604F', entrar: 'Entrar na farmácia',
    voz: {
      manha: 'O Mr. Lee abriu cedo e já arrumou as prateleiras.',
      tarde: 'Fila curta agora: bom momento para perguntar “how often should I take it?”.',
      entardecer: 'A cruz verde já acendeu na fachada.',
      noite: 'Plantão da noite: a cruz verde fica acesa até tarde.',
    },
  },
  trabalho: {
    cor: '#34496E', corDoTexto: '#34496E', entrar: 'Entrar no estúdio',
    voz: {
      manha: 'Reunião das nove: a Mrs. Carter já está na sala.',
      tarde: 'A Priya está revisando a apresentação da tarde.',
      entardecer: 'Fim de expediente, mas ainda cabe uma reunião rápida.',
      noite: 'Só as luzes de plantão continuam acesas no terceiro andar.',
    },
  },
  mercado: {
    cor: '#5C7F1E', corDoTexto: '#4A6618', entrar: 'Entrar no mercado',
    voz: {
      manha: 'Os caixotes de fruta acabaram de chegar. A Rosa já abriu o caixa.',
      tarde: 'A Grace está no corredor três, procurando o fermento de sempre.',
      entardecer: 'Pão do fim do dia pela metade do preço — a Rosa avisa quem passa.',
      noite: 'Últimas compras: a Rosa fecha o caixa daqui a pouco.',
    },
  },
  estacao: {
    cor: '#5A3F7E', corDoTexto: '#5A3F7E', entrar: 'Entrar na estação',
    voz: {
      manha: 'O trem das dez sai da plataforma dois. O Frank já abriu o guichê.',
      tarde: 'O Theo conta os trens da janela. O Frank sabe todos os horários de cor.',
      entardecer: 'O relógio da torre acendeu. Último trem para o centro às sete.',
      noite: 'Plataforma quase vazia: o Frank espera o último trem da noite.',
    },
  },
};

const GENERICA: Loja = { cor: '#8C6A4F', corDoTexto: '#6E5340', entrar: 'Entrar', voz: null };

export function lojaDoTema(codigo: string): Loja {
  return Object.hasOwn(LOJAS, codigo) ? LOJAS[codigo] : GENERICA;
}

/** Lugares cujo nome pede "da" ("da Saúde e farmácia", "da Estação"); os demais usam "do" ("do Café", "do Mercado"). */
const LUGARES_FEMININOS = new Set(['saude', 'estacao']);

/** "do Café", "da Saúde e farmácia", "da Estação". */
export function doLugar(tema: { codigo: string; nome: string }): string {
  return `${LUGARES_FEMININOS.has(tema.codigo) ? 'da' : 'do'} ${tema.nome}`;
}
