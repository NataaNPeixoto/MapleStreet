import './visual/base.css';
import './rua/rua.css';
import './telas/bem-vindo.css';
import { consultarSessao } from './api/cliente';
import { CenaDaRua } from './rua/cena';
import { comporRua } from './rua/composicao';
import { VidaDosMoradores } from './rua/moradores';
import { montarAvatares } from './telas/avatares';
import { montarApresentacao } from './telas/bem-vindo';
import { prefereMovimentoReduzido } from './telas/elenco-animado';
import { irPara, PAGINAS } from './util/navegar';
import { ligarControles } from './visual/controles';
import { RelogioDaRua } from './visual/hora';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();
const reduzido = prefereMovimentoReduzido();
raiz.innerHTML = montarApresentacao();

// A cena da apresentação é só ilustração: mede a escala, fica centrada no café e os vizinhos cumprimentam.
const cena = new CenaDaRua(raiz.querySelector<HTMLElement>('.cena')!, comporRua(['cafe', 'restaurante', 'saude', 'trabalho'], 'B1'), { movimentoReduzido: reduzido });
requestAnimationFrame(() => cena.centralizar('cafe'));
new VidaDosMoradores(cena.elemento, relogio, reduzido).iniciar();
montarAvatares(raiz.querySelector('.vizinhos')!);
ligarControles(raiz, { relogio });

// Quem já tem sessão vai direto para a rua.
void consultarSessao().then(sessao => { if (sessao) irPara(PAGINAS.inicio); });
