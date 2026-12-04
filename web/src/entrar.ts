import './estilos.css';
import './publico.css';
import { consultarSessao, criarConta, entrar } from './api/cliente';
import { montarElencoAnimado } from './telas/elenco-animado';
import { ligarTelaDeEntrada, modoDaUrl, montarTelaDeEntrada, type Modo } from './telas/entrar';
import { irPara, PAGINAS } from './util/navegar';

const TITULOS: Record<Modo, string> = { cadastro: 'Idioma · Criar conta', entrar: 'Idioma · Entrar' };

const raiz = document.querySelector<HTMLDivElement>('#app')!;
const modo = modoDaUrl(window.location.search);
document.title = TITULOS[modo];
raiz.innerHTML = montarTelaDeEntrada(modo);

const [lia] = montarElencoAnimado(raiz, { olhar: { lia: [-3, 0] } });
lia?.acenarDepoisDe(700);

ligarTelaDeEntrada(raiz, {
  criarConta,
  entrar,
  aoConcluir: () => irPara(PAGINAS.inicio),
  aoTrocarDeModo: novo => {
    document.title = TITULOS[novo];
    const url = new URL(window.location.href);
    url.searchParams.set('modo', novo);
    history.replaceState(null, '', url);
    lia?.acenarDepoisDe(150);
  },
});

// Quem já tem sessão não precisa entrar de novo.
void consultarSessao().then(sessao => { if (sessao) irPara(PAGINAS.inicio); });
