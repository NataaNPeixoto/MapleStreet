import './estilos.css';
import { exigirSessao, obterHistorico, SemSessaoErro, sair } from './api/cliente';
import { montarTelaDoHistorico } from './telas/historico';
import { ligarMenuDaConta } from './telas/navegacao';
import { escaparHtml } from './util/html';

const raiz = document.querySelector<HTMLDivElement>('#app')!;

Promise.all([exigirSessao(), obterHistorico()])
  .then(([sessao, dados]) => {
    raiz.innerHTML = montarTelaDoHistorico(dados, new Date(), sessao.nome);
    ligarMenuDaConta(raiz, sair);
  })
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = `<p class="erro">Não foi possível carregar o histórico: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
