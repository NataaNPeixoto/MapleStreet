import './estilos.css';
import './historia/historia.css';
import { exigirSessao, obterHistoria, obterProximaHistoria, SemSessaoErro } from './api/cliente';
import { TelaDaHistoria } from './historia/tela';
import { montarObra } from './telas/fachadas';
import { escaparHtml } from './util/html';

// Script de módulo: só executa depois que o documento inteiro foi analisado, então #historia
// já está anexado e visível aqui — condição exigida pelo Palco (ver TelaDaHistoria).
const raiz = document.querySelector<HTMLElement>('#historia')!;
const parametros = new URLSearchParams(window.location.search);
const id = parametros.get('id');

// Sem sessão, exigirSessao (ou a busca da história) manda para /bem-vindo.html.
Promise.all([exigirSessao(), id ? obterHistoria(Number(id)) : obterProximaHistoria(parametros.get('tema') ?? 'cafe')])
  // Pelo Histórico (?id=) o aluno escolheu rejogar: sem o aviso de "já jogada".
  .then(([, historia]) => new TelaDaHistoria(raiz, historia, { avisarSeJaJogada: !id }).iniciar())
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = `<div class="erro-da-pagina">
      ${montarObra()}
      <h1>Esta loja não abriu</h1>
      <p>Não foi possível abrir a história: ${escaparHtml(erro.message)}.</p>
      <a class="botao botao-voltar" href="/">Voltar ao início</a>
    </div>`;
  });
