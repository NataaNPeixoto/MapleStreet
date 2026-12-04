import './estilos.css';
import './publico.css';
import { consultarSessao } from './api/cliente';
import { montarApresentacao } from './telas/bem-vindo';
import { montarElencoAnimado } from './telas/elenco-animado';
import { irPara, PAGINAS } from './util/navegar';

const raiz = document.querySelector<HTMLDivElement>('#app')!;
raiz.innerHTML = montarApresentacao();

// Lia (à esquerda) olha para o Marcus e acena com o braço de dentro; o Marcus responde em seguida.
const elenco = montarElencoAnimado(raiz, { olhar: { lia: [3, 0], marcus: [-3, 0] } });
const [lia, marcus] = elenco;
lia?.acenarDepoisDe(900, 'direito');
marcus?.acenarDepoisDe(2600, 'esquerdo');
raiz.querySelectorAll<SVGSVGElement>('.cena-personagem').forEach((svg, indice) => {
  svg.addEventListener('pointerenter', () => elenco[indice]?.acenarDepoisDe(0, indice === 0 ? 'direito' : 'esquerdo'));
});

// Quem já tem sessão vai direto para a rua.
void consultarSessao().then(sessao => { if (sessao) irPara(PAGINAS.inicio); });
