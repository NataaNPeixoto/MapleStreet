import './visual/base.css';
import './telas/historico.css';
import { exigirSessao, obterHistorico, SemSessaoErro, sair } from './api/cliente';
import { montarPaginaDeErro } from './telas/erro';
import { montarTelaDoHistorico } from './telas/historico';
import { ligarControles } from './visual/controles';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();

Promise.all([exigirSessao(), obterHistorico()])
  .then(([sessao, dados]) => {
    raiz.innerHTML = montarTelaDoHistorico(dados, new Date(), sessao.nome);
    ligarControles(raiz, { relogio, aoSair: sair });
  })
  .catch((erro: Error) => {
    if (erro instanceof SemSessaoErro) return;
    raiz.innerHTML = montarPaginaDeErro('O caderninho não abriu', `Não foi possível carregar os passeios: ${erro.message}. Confira se a API está rodando em http://localhost:5100.`);
  });
