import './estilos.css';
import './historia/historia.css';
import { obterProximaHistoria } from './api/cliente';
import { TelaDaHistoria } from './historia/tela';
import { escaparHtml } from './util/html';

// Script de módulo: só executa depois que o documento inteiro foi analisado, então #historia
// já está anexado e visível aqui — condição exigida pelo Palco (ver TelaDaHistoria).
const raiz = document.querySelector<HTMLElement>('#historia')!;
const codigoDoTema = new URLSearchParams(window.location.search).get('tema') ?? 'cafe';

obterProximaHistoria(codigoDoTema)
  .then(historia => new TelaDaHistoria(raiz, historia).iniciar())
  .catch((erro: Error) => {
    raiz.innerHTML = `<p class="erro">Não foi possível abrir a história: ${escaparHtml(erro.message)}.
      <a href="/">Voltar ao início</a></p>`;
  });
