import './estilos.css';
import { obterHistorico } from './api/cliente';
import { montarTelaDoHistorico } from './telas/historico';
import { escaparHtml } from './util/html';

const raiz = document.querySelector<HTMLDivElement>('#app')!;

obterHistorico()
  .then(dados => {
    raiz.innerHTML = montarTelaDoHistorico(dados);
  })
  .catch((erro: Error) => {
    raiz.innerHTML = `<p class="erro">Não foi possível carregar o histórico: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
