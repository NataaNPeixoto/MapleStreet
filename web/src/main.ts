import './visual/base.css';
import './rua/rua.css';
import './telas/inicio.css';
import { exigirSessao, obterInicio, SemSessaoErro, sair } from './api/cliente';
import { ligarTelaInicial, montarTelaInicial } from './telas/inicio';
import { montarPaginaDeErro } from './telas/erro';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();

// Sem sessão, exigirSessao (ou a própria /api/inicio) manda para /bem-vindo.html.
Promise.all([exigirSessao(), obterInicio()])
  .then(([, dados]) => {
    raiz.innerHTML = montarTelaInicial(dados, relogio.hora, relogio.modo);
    ligarTelaInicial(raiz, dados, { relogio, aoSair: sair });
  })
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = montarPaginaDeErro('A rua não abriu', `Não foi possível carregar a Maple Street: ${erro.message}. Confira se a API está rodando em http://localhost:5100.`);
  });
