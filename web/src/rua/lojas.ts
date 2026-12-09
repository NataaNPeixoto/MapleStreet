import type { PersonagemResumo } from '../api/tipos';
import { aplicarProtagonista } from '../util/protagonista';
import type { Hora } from '../visual/hora';

/**
 * Registro das lojas da Maple Street (A2), da Maple Avenue (B1) e da Maple Heights (B2) por código de tema (ADR 016, 018 e 019): a cor da loja (sombra do cartão e trilho de
 * progresso), a cor do texto da faixa (AA sobre o cartão claro), o nome do lugar no botão ("Entrar no café") e a
 * "voz" da loja — uma frase por hora do dia, na terceira pessoa quando fala dos moradores. Uma voz que cita o
 * protagonista usa as marcas de `aplicarProtagonista` (`{o protagonista}`, `{do protagonista}`): use `vozDaLoja`.
 * Um tema sem registro (ex.: um tema de um nível futuro) usa a loja genérica e a descrição do próprio tema.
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
      manha: 'Cheirinho de café passado agora. O Marcus já separou a xícara {do protagonista}.',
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
  // ---------- Maple Avenue (B1) ----------
  hotel: {
    cor: '#7A2333', corDoTexto: '#7A2333', entrar: 'Entrar no hotel',
    voz: {
      manha: 'Café da manhã no saguão. A Sofia já separou as chaves dos quartos de hoje.',
      tarde: 'Malas chegando pela marquise: o Walter conta histórias de viagem para quem espera o check-in.',
      entardecer: 'As lâmpadas da marquise acenderam. O porteiro já trocou de luvas.',
      noite: 'Recepção 24 horas: a Sofia continua no balcão, com um sorriso de plantão.',
    },
  },
  entrevista: {
    cor: '#2C6E8F', corDoTexto: '#245C78', entrar: 'Entrar na agência',
    voz: {
      manha: 'A Chloe já separou as fichas dos candidatos. O Mr. Hayes está na sala de reunião.',
      tarde: 'Post-its por toda parte: a Avenue Creative está no meio de uma campanha.',
      entardecer: 'Última entrevista do dia. Respira fundo: o Mr. Hayes gosta de boas histórias.',
      noite: 'A vitrine colorida ficou acesa. Alguém ainda está desenhando no terceiro andar.',
    },
  },
  consulta: {
    cor: '#2F7FB5', corDoTexto: '#22618C', entrar: 'Entrar na clínica',
    voz: {
      manha: 'Sala de espera tranquila. A Dana chama o próximo paciente pelo nome.',
      tarde: 'O Dr. Bennett atende sem pressa: cada paciente sai sabendo direitinho o que fazer.',
      entardecer: 'Últimas consultas da tarde. A cruz azul já acendeu na fachada.',
      noite: 'Plantão noturno: a Dana confere as fichas com uma xícara de chá.',
    },
  },
  apartamento: {
    cor: '#A8483A', corDoTexto: '#8E3A2E', entrar: 'Visitar o apartamento',
    voz: {
      manha: 'Placa de “FOR RENT” balançando. O Mr. Russo já está na escadinha, pronto para conversar.',
      tarde: 'O Leo já escolheu o canto do violão. O Mr. Russo jura que cabe um sofá maior.',
      entardecer: 'A luz do fim de tarde entra pela varanda do terceiro andar.',
      noite: 'O Mr. Russo acendeu a luz da entrada: “Pode vir, eu mostro tudo!”',
    },
  },
  // ---------- Maple Heights (B2) ----------
  jornal: {
    cor: '#2F4A3F', corDoTexto: '#2F4A3F', entrar: 'Entrar na redação',
    voz: {
      manha: 'Reunião de pauta às oito: a Nora já riscou metade das manchetes do dia.',
      tarde: 'O Sam, o estagiário, entregou a primeira matéria e quer saber se vai sair na capa.',
      entardecer: 'Fechamento da edição: ninguém sai antes de a Nora aprovar a primeira página.',
      noite: 'A rotativa está rodando a edição de amanhã. O letreiro da Gazette brilha no telhado.',
    },
  },
  assembleia: {
    cor: '#2F4A62', corDoTexto: '#2F4A62', entrar: 'Entrar no salão',
    voz: {
      manha: 'O Mr. Okafor pregou a pauta da assembleia no quadro de avisos.',
      tarde: 'A Mrs. Kim chegou cedo, com três argumentos e uma garrafa térmica de chá.',
      entardecer: 'Cadeiras em fila: a votação dos bancos da praça começa daqui a pouco.',
      noite: 'Assembleia longa: as janelas do salão continuam acesas.',
    },
  },
  escritorio: {
    cor: '#2F6FBF', corDoTexto: '#245A9C', entrar: 'Entrar no escritório',
    voz: {
      manha: 'O Kenji já atualizou o quadro do projeto. Café na mão, gráficos na tela.',
      tarde: 'A Ava e {o protagonista} negociam o prazo do app de receitas na sala de vidro.',
      entardecer: 'Última reunião do dia: o Kenji quer feedback sincero, mas com jeitinho.',
      noite: 'Andares quase vazios: só a sala de reunião continua acesa.',
    },
  },
  cineclube: {
    cor: '#B23A48', corDoTexto: '#952F3C', entrar: 'Entrar no cineclube',
    voz: {
      manha: 'A Ruby troca as letras da marquise: o filme de hoje é surpresa até o meio-dia.',
      tarde: 'A Zoe passou na bilheteria só para ver o cartaz — e já tem uma teoria sobre o final.',
      entardecer: 'As lâmpadas da marquise acenderam. Pipoca pronta, cadeiras de veludo esperando.',
      noite: 'Sessão das dez: depois do filme, todo mundo fica para discutir o final.',
    },
  },
};

/** A voz da loja na hora, com o protagonista da conta ("a xícara do Noah"); sem voz própria, `semVoz` (a descrição do tema). */
export function vozDaLoja(codigo: string, hora: Hora, protagonista: PersonagemResumo | null | undefined, semVoz: string): string {
  const { voz } = lojaDoTema(codigo);
  return voz ? aplicarProtagonista(voz[hora], protagonista) : semVoz;
}

const GENERICA: Loja = { cor: '#8C6A4F', corDoTexto: '#6E5340', entrar: 'Entrar', voz: null };

export function lojaDoTema(codigo: string): Loja {
  return Object.hasOwn(LOJAS, codigo) ? LOJAS[codigo] : GENERICA;
}

/** Lugares cujo nome pede "da" ("da Saúde e farmácia", "da Redação do jornal"); os demais usam "do" ("do Café", "do Cineclube"). */
const LUGARES_FEMININOS = new Set(['saude', 'estacao', 'entrevista', 'consulta', 'jornal', 'assembleia']);

/** Lugares cujo nome de tema não cabe depois de "do/da" ("do Alugar apartamento"): o texto inteiro, pronto. */
const LUGARES_COM_NOME_PROPRIO: Readonly<Record<string, string>> = { apartamento: 'do Apartamento' };

/** "do Café", "da Saúde e farmácia", "da Estação", "da Consulta médica", "do Apartamento". */
export function doLugar(tema: { codigo: string; nome: string }): string {
  if (Object.hasOwn(LUGARES_COM_NOME_PROPRIO, tema.codigo)) return LUGARES_COM_NOME_PROPRIO[tema.codigo];
  return `${LUGARES_FEMININOS.has(tema.codigo) ? 'da' : 'do'} ${tema.nome}`;
}
