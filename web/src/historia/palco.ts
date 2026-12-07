import type { PersonagemDaHistoria } from '../api/tipos';
import { obterFicha } from '../personagens/fichas';
import { Personagem } from '../personagens/personagem';
import { cenarioDoTema } from './cenarios';

const ESPACO_SVG = 'http://www.w3.org/2000/svg';
/** Recorte do personagem no palco: da cabeça à cintura. */
const RECORTE_DO_PALCO = '20 40 320 345';

interface Ator {
  personagem: Personagem;
  elemento: HTMLElement;
}

/** Os personagens de uma história lado a lado no interior da loja do tema (`cenarios.ts`). */
export class Palco {
  private readonly raiz: HTMLElement;
  private readonly atores = new Map<string, Ator>();
  private readonly codigoDoProtagonista: string;

  constructor(raiz: HTMLElement, participantes: PersonagemDaHistoria[], codigoDoTema: string) {
    this.raiz = raiz;

    // A API já manda protagonista, não figurantes e figurantes nessa ordem; a ordenação estável só garante o protagonista primeiro.
    const ordenados = [...participantes].sort((a, b) => Number(b.protagonista) - Number(a.protagonista));
    // Valida todas as fichas antes de criar qualquer personagem: se uma faltar, nenhum ator fica vivo.
    const fichas = ordenados.map(participante => {
      const ficha = obterFicha(participante.codigo);
      if (!ficha) {
        throw new Error(`O personagem "${participante.codigo}" não tem ficha no kit.`);
      }
      return ficha;
    });

    const cenario = cenarioDoTema(codigoDoTema);
    raiz.classList.add('palco', cenario.classe);
    // O CSS aperta os atores quando há mais de um personagem à direita.
    raiz.dataset.atores = String(ordenados.length);
    raiz.innerHTML = cenario.marcacao;

    ordenados.forEach((participante, indice) => {
      const ficha = fichas[indice];
      const lado = indice === 0 ? 'esquerda' : 'direita';
      const elemento = document.createElement('div');
      elemento.className = `ator ator-${lado}`;
      elemento.dataset.personagem = participante.codigo;
      elemento.style.setProperty('--posicao', String(Math.max(0, indice - 1)));
      // O cenário põe os móveis conforme o lugar: o figurante (último) fica na ponta direita.
      elemento.dataset.lugar = indice === 0 ? 'esquerda' : indice === ordenados.length - 1 ? 'ponta' : 'meio';
      const nome = document.createElement('span');
      nome.className = 'ator-nome';
      nome.textContent = participante.nome;
      const svg = document.createElementNS(ESPACO_SVG, 'svg');
      svg.setAttribute('viewBox', RECORTE_DO_PALCO);
      svg.setAttribute('preserveAspectRatio', 'xMidYMax meet');
      svg.setAttribute('role', 'img');
      svg.setAttribute('aria-label', participante.nome);
      elemento.append(nome, svg);
      raiz.append(elemento);

      const personagem = new Personagem(svg, ficha, `palco-${participante.codigo}`);
      personagem.bracoQueGesticula = lado === 'esquerda' ? 'direito' : 'esquerdo';
      personagem.definirOlharPadrao(lado === 'esquerda' ? [3, 0] : [-3, 0]);
      this.atores.set(participante.codigo, { personagem, elemento });
    });
    this.codigoDoProtagonista = ordenados[0]?.codigo ?? '';
  }

  get protagonista(): Personagem {
    return this.personagem(this.codigoDoProtagonista);
  }

  personagem(codigo: string): Personagem {
    const ator = this.atores.get(codigo);
    if (!ator) {
      throw new Error(`O personagem "${codigo}" não está no palco.`);
    }
    return ator.personagem;
  }

  marcarFalante(codigo: string | null): void {
    for (const [codigoDoAtor, ator] of this.atores) {
      ator.elemento.classList.toggle('falando', codigoDoAtor === codigo);
    }
  }

  destruir(): void {
    for (const ator of this.atores.values()) {
      ator.personagem.destruir();
    }
    this.atores.clear();
    this.raiz.innerHTML = '';
  }
}
