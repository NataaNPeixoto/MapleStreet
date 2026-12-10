import './visual/base.css';
import './rua/rua.css';
import './telas/bem-vindo.css';
import { consultarSessao } from './api/cliente';
import { CenaDaRua } from './rua/cena';
import { comporRua } from './rua/composicao';
import { VidaDosMoradores } from './rua/moradores';
import { montarAvatares } from './telas/avatares';
import { montarApresentacao, TEMAS_DA_VITRINE } from './telas/bem-vindo';
import { montarElencoAnimado, prefereMovimentoReduzido } from './telas/elenco-animado';
import { irPara, PAGINAS } from './util/navegar';
import { ligarControles } from './visual/controles';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();
const reduzido = prefereMovimentoReduzido();
raiz.innerHTML = montarApresentacao();

// A cena da apresentação é só ilustração: mede a escala, fica centrada no café e os vizinhos cumprimentam.
const cena = new CenaDaRua(raiz.querySelector<HTMLElement>('.cena')!, comporRua(TEMAS_DA_VITRINE, 'B1'), { movimentoReduzido: reduzido });
requestAnimationFrame(() => cena.centralizar('cafe'));
new VidaDosMoradores(cena.elemento, relogio, reduzido).iniciar();
montarAvatares(raiz.querySelector('.vizinhos')!);
// A Lia e o Noah, lado a lado, olham um para o outro e acenam.
montarElencoAnimado(raiz.querySelector('.protagonistas-lista')!, { olhar: { lia: [3, 0], noah: [-3, 0] }, movimentoReduzido: reduzido })
  .forEach((ator, indice) => ator.acenarDepoisDe(900 + indice * 700, indice === 0 ? 'direito' : 'esquerdo'));
ligarControles(raiz, { relogio });

// Quem já tem sessão vai direto para a rua.
void consultarSessao().then(sessao => { if (sessao) irPara(PAGINAS.inicio); });
