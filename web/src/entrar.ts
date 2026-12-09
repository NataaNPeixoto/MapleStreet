import './visual/base.css';
import './telas/entrar.css';
import { consultarSessao, criarConta, entrar } from './api/cliente';
import { montarElencoAnimado } from './telas/elenco-animado';
import { ligarTelaDeEntrada, modoDaUrl, montarTelaDeEntrada, type Modo } from './telas/entrar';
import { irPara, PAGINAS } from './util/navegar';
import { ligarControles } from './visual/controles';
import { RelogioDaRua } from './visual/hora';

const TITULOS: Record<Modo, string> = { cadastro: 'Maple Street · Criar conta', entrar: 'Maple Street · Entrar' };

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const relogio = new RelogioDaRua().iniciar();
const modo = modoDaUrl(window.location.search);
document.title = TITULOS[modo];
raiz.innerHTML = montarTelaDeEntrada(modo);
ligarControles(raiz, { relogio });

// A Lia e o Noah, de pé na calçada (só no desktop), olham para o formulário e acenam.
const protagonistas = montarElencoAnimado(raiz, { olhar: { lia: [3, 0], noah: [3, 0] } });
const acenar = (espera: number) => protagonistas.forEach((ator, indice) => ator.acenarDepoisDe(espera + indice * 450, 'direito'));
acenar(700);

ligarTelaDeEntrada(raiz, {
  criarConta,
  entrar,
  aoConcluir: () => irPara(PAGINAS.inicio),
  aoTrocarDeModo: novo => {
    document.title = TITULOS[novo];
    const url = new URL(window.location.href);
    url.searchParams.set('modo', novo);
    history.replaceState(null, '', url);
    acenar(150);
  },
});

// Quem já tem sessão não precisa entrar de novo.
void consultarSessao().then(sessao => { if (sessao) irPara(PAGINAS.inicio); });
