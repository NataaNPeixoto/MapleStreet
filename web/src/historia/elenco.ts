import type { Historia, PersonagemDaHistoria } from '../api/tipos';
import { obterFicha } from '../personagens/fichas';

/** Os códigos de quem fala na história: `fala`, a fala seguinte de "Sua vez" e "Completar", e quem fala na escuta. */
function falantesDa(historia: Historia): Set<string> {
  const falantes = new Set<string>();
  for (const passo of historia.conteudo.passos) {
    if (passo.tipo === 'fala' || passo.tipo === 'escuta') falantes.add(passo.falante);
    if (passo.tipo === 'suaVez' || passo.tipo === 'completar') falantes.add(passo.falaSeguinte.falante);
  }
  return falantes;
}

/**
 * O protagonista da história (`historia.protagonista`, ADR 021: a Lia ou o Noah) marcado e em primeiro no elenco. A
 * API já manda assim; isto só cobre um elenco que não o marque (ou não o traga — ele entra pela ficha do kit). Sem
 * `historia.protagonista` (resposta antiga) ou com ele já em primeiro e marcado, devolve a mesma história.
 */
function comProtagonistaMarcado(historia: Historia): Historia {
  const protagonista = historia.protagonista;
  if (!protagonista) return historia;
  const primeiro = historia.personagens[0];
  if (primeiro?.codigo === protagonista.codigo && primeiro.protagonista) return historia;
  const noElenco = historia.personagens.find(personagem => personagem.codigo === protagonista.codigo);
  if (!noElenco && !obterFicha(protagonista.codigo)) return historia;
  const demais = historia.personagens.filter(personagem => personagem.codigo !== protagonista.codigo);
  return {
    ...historia,
    personagens: [{ codigo: protagonista.codigo, nome: noElenco?.nome ?? protagonista.nome, protagonista: true }, ...demais],
  };
}

/**
 * O elenco do palco é o **da história** (ADR 020). A API manda os participantes atuais do tema; uma história guardada
 * antes de o elenco do lugar mudar (ex. uma gerada no hotel com a Grace, que hoje é do mercado) pode ter um `falante`
 * que não está mais lá. Nesse caso, o falante entra como convidado — nome da ficha do kit, não protagonista, logo
 * depois do protagonista, onde ficava quem ele substituiu — e o participante que não fala nessa história sai do palco,
 * para não aparecer um quarto ator. Com todos os falantes no elenco (o caso normal), devolve a mesma história.
 */
export function elencoDaHistoria(original: Historia): Historia {
  const historia = comProtagonistaMarcado(original);
  const falantes = falantesDa(historia);
  const doTema = new Set(historia.personagens.map(personagem => personagem.codigo));
  const convidados: PersonagemDaHistoria[] = [...falantes]
    .filter(codigo => !doTema.has(codigo))
    .flatMap(codigo => {
      const ficha = obterFicha(codigo);
      return ficha ? [{ codigo, nome: ficha.nome, protagonista: false }] : [];
    });
  if (convidados.length === 0) return historia === original ? original : historia;

  const protagonistas = historia.personagens.filter(personagem => personagem.protagonista);
  const queFalam = historia.personagens.filter(personagem => !personagem.protagonista && falantes.has(personagem.codigo));
  return { ...historia, personagens: [...protagonistas, ...convidados, ...queFalam] };
}
