import './visual/base.css';
import './historia/historia.css';
import { exigirSessao, obterHistoria, obterProximaHistoria, SemSessaoErro } from './api/cliente';
import { TelaDaHistoria } from './historia/tela';
import { fachadaDaObra, montarDefinicoesDaRua } from './rua/predios';
import { escaparHtml } from './util/html';
import { RelogioDaRua } from './visual/hora';
import { montarMarca } from './visual/marca';

// Script de módulo: só executa depois que o documento inteiro foi analisado, então #historia
// já está anexado e visível aqui — condição exigida pelo Palco (ver TelaDaHistoria).
const raiz = document.querySelector<HTMLElement>('#historia')!;
const parametros = new URLSearchParams(window.location.search);
const id = parametros.get('id');
// A hora do dia (?hora=, a escolha guardada na rua ou o relógio) acende as luzes do interior e pinta o céu da janela.
new RelogioDaRua().iniciar();

// Sem sessão, exigirSessao (ou a busca da história) manda para /bem-vindo.html.
Promise.all([exigirSessao(), id ? obterHistoria(Number(id)) : obterProximaHistoria(parametros.get('tema') ?? 'cafe')])
  // Pelo Histórico (?id=) o aluno escolheu rejogar: sem o aviso de "já jogada".
  .then(([, historia]) => new TelaDaHistoria(raiz, historia, { avisarSeJaJogada: !id, sorteio: Math.random }).iniciar())
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = `${montarDefinicoesDaRua()}<main class="erro-pagina erro-da-historia">
      ${montarMarca('/', 'Maple Street, voltar pra rua')}
      <div class="erro-obra">${fachadaDaObra()}</div>
      <h1>Esta loja não abriu</h1>
      <p>Não foi possível abrir a história: ${escaparHtml(erro.message)}.</p>
      <a class="botao" href="/">Voltar pra rua</a>
    </main>`;
  });
