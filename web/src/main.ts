import './estilos.css';
import { exigirSessao, obterInicio, SemSessaoErro, sair } from './api/cliente';
import { montarAvatares } from './telas/avatares';
import { montarTelaInicial } from './telas/inicio';
import { ligarMenuDaConta } from './telas/navegacao';
import { escaparHtml } from './util/html';

const raiz = document.querySelector<HTMLDivElement>('#app')!;

// Sem sessão, exigirSessao (ou a própria /api/inicio) manda para /bem-vindo.html.
Promise.all([exigirSessao(), obterInicio()])
  .then(([, dados]) => {
    raiz.innerHTML = montarTelaInicial(dados);
    montarAvatares(raiz);
    ligarMenuDaConta(raiz, sair);
  })
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = `<p class="erro">Não foi possível carregar o início: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
