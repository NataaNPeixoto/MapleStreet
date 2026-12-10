import './visual/base.css';
import './rua/rua.css';
import './telas/inicio.css';
import './telas/escolha.css';
import { avancarNivel, escolherProtagonista, exigirSessao, NivelNaoAlcancadoErro, obterInicio, SemSessaoErro, sair } from './api/cliente';
import type { Inicio } from './api/tipos';
import { abrirEscolha, type ModoDaEscolha } from './telas/escolha';
import { ligarTelaInicial, montarTelaInicial } from './telas/inicio';
import { montarPaginaDeErro } from './telas/erro';
import { irPara, PAGINAS } from './util/navegar';
import { protagonistaDoInicio, protagonistasDoInicio } from './util/protagonista';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();
const parametros = new URLSearchParams(window.location.search);
// ?nivel=A2 revisita um bairro anterior; sem ele, a rua do nível atual.
const nivel = parametros.get('nivel') ?? undefined;

/**
 * "Quem vai se mudar para a Maple Street?" (ADR 021): na conta nova, sozinha; pelo menu da conta, para trocar.
 * Trocar recarrega a rua (o elenco das lojas, a próxima história e a figura na calçada mudam); o progresso fica.
 */
function abrirEscolhaDeProtagonista(dados: Inicio, modo: ModoDaEscolha): void {
  abrirEscolha({
    protagonistas: protagonistasDoInicio(dados),
    atual: protagonistaDoInicio(dados),
    modo,
    escolher: escolherProtagonista,
    aoConcluir: (_codigo, trocou) => { if (trocou) irPara(window.location.pathname + window.location.search); },
  });
}

// Sem sessão, exigirSessao (ou a própria /api/inicio) manda para /bem-vindo.html.
Promise.all([exigirSessao(), obterInicio(nivel)])
  .then(([, dados]) => {
    document.title = `${dados.nivel.bairro} · ${dados.nivel.codigo}`;
    raiz.innerHTML = montarTelaInicial(dados, relogio.hora, relogio.modo);
    // Depois da mudança, a rua recarrega no bairro novo (o nível atual, sem ?nivel=).
    ligarTelaInicial(raiz, dados, {
      relogio, aoSair: sair, avancar: avancarNivel, aoMudar: () => irPara(PAGINAS.inicio),
      aoTrocarProtagonista: () => abrirEscolhaDeProtagonista(dados, 'troca'),
      aoIrParaOBairroAtual: () => irPara(PAGINAS.inicio),
    });
    // ?trocar=protagonista vem do menu da conta no histórico: abre a troca e tira o parâmetro da URL.
    const pediuTroca = parametros.get('trocar') === 'protagonista';
    if (pediuTroca) {
      parametros.delete('trocar');
      const resto = parametros.toString();
      history.replaceState(null, '', `${window.location.pathname}${resto ? `?${resto}` : ''}`);
    }
    if (dados.usuario.escolheuProtagonista === false) abrirEscolhaDeProtagonista(dados, 'inicial');
    else if (pediuTroca) abrirEscolhaDeProtagonista(dados, 'troca');
  })
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    // Um bairro que ainda não abriu (ou não existe) no ?nivel=: volta para a rua do nível atual.
    if (erro instanceof NivelNaoAlcancadoErro) {
      irPara(PAGINAS.inicio);
      return;
    }
    raiz.innerHTML = montarPaginaDeErro('A rua não abriu', `Não foi possível carregar a rua: ${erro.message}. Confira se a API está rodando em http://localhost:5100.`);
  });
