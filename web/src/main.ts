import './visual/base.css';
import './rua/rua.css';
import './telas/inicio.css';
import { avancarNivel, exigirSessao, NivelNaoAlcancadoErro, obterInicio, SemSessaoErro, sair } from './api/cliente';
import { ligarTelaInicial, montarTelaInicial } from './telas/inicio';
import { montarPaginaDeErro } from './telas/erro';
import { irPara, PAGINAS } from './util/navegar';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();
// ?nivel=A2 revisita um bairro anterior; sem ele, a rua do nível atual.
const nivel = new URLSearchParams(window.location.search).get('nivel') ?? undefined;

// Sem sessão, exigirSessao (ou a própria /api/inicio) manda para /bem-vindo.html.
Promise.all([exigirSessao(), obterInicio(nivel)])
  .then(([, dados]) => {
    document.title = `${dados.nivel.bairro} · ${dados.nivel.codigo}`;
    raiz.innerHTML = montarTelaInicial(dados, relogio.hora, relogio.modo);
    // Depois da mudança, a rua recarrega no bairro novo (o nível atual, sem ?nivel=).
    ligarTelaInicial(raiz, dados, { relogio, aoSair: sair, avancar: avancarNivel, aoMudar: () => irPara(PAGINAS.inicio) });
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
