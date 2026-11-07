import './estilos.css';
import { obterInicio } from './api/cliente';
import { montarTelaInicial } from './telas/inicio';
import { escaparHtml } from './util/html';

const app = document.querySelector<HTMLDivElement>('#app')!;

obterInicio()
  .then(dados => {
    app.innerHTML = montarTelaInicial(dados);
  })
  .catch((erro: Error) => {
    app.innerHTML = `<p class="erro">Não foi possível carregar o início: ${escaparHtml(erro.message)}.
      Confira se a API está rodando em http://localhost:5100.</p>`;
  });
