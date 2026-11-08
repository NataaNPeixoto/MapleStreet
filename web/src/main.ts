import './estilos.css';
import { obterInicio } from './api/cliente';
import { montarAvatares } from './telas/avatares';
import { montarTelaInicial } from './telas/inicio';
import { escaparHtml } from './util/html';

const raiz = document.querySelector<HTMLDivElement>('#app')!;

obterInicio()
  .then(dados => {
    raiz.innerHTML = montarTelaInicial(dados);
    montarAvatares(raiz);
  })
  .catch((erro: Error) => {
    raiz.innerHTML = `<p class="erro">Não foi possível carregar o início: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
