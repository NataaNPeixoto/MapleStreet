import { gsap } from 'gsap';
import { calcularPoseDoBraco, COMPRIMENTO_DO_BRACO, type Ombro, type Ponto, type PoseDoBraco } from './cinematica';
import { resolverExpressoes } from './expressoes';
import { ALTURA_DA_CENA, ALTURA_DO_OMBRO, LARGURA_DA_CENA, montarMarcacaoDoPersonagem } from './marcacao';
import type { EfeitoVisual, Expressao, FichaDePersonagem, FormaDaBoca, Lado, NomeDaExpressao, Visema } from './tipos';
import { sequenciaDeVisemas } from './visemas';

interface EstadoDoBraco extends PoseDoBraco {
  ombroNoSvg: Ombro;
  repouso: PoseDoBraco;
  elementoDoBraco: SVGGElement;
  elementoDoAntebraco: SVGGElement;
}

const CORES_DO_CONFETE = ['#F3B947', '#6E95D6', '#4FA59A', '#F28AA0'];

/** Um personagem montado num `<svg>`: monta a marcação uma vez e anima as peças com GSAP. */
export class Personagem {
  readonly ficha: FichaDePersonagem;
  /** Braço usado nos gestos de fala; depende do lado em que o personagem está no palco. */
  bracoQueGesticula: Lado = 'direito';

  private readonly raiz: SVGSVGElement;
  private readonly expressoes: Record<NomeDaExpressao, Expressao>;
  private readonly bracos: Record<Lado, EstadoDoBraco>;
  private expressaoAtual: NomeDaExpressao = 'neutra';
  private olharPadrao: [number, number] = [0, 0];
  private falando = false;
  private destruido = false;
  private efeitoMostrado: EfeitoVisual | null = null;
  private temporizadorDaPiscada?: ReturnType<typeof setTimeout>;
  private linhaDaPalavra?: gsap.core.Timeline;
  private linhaDoGesto?: gsap.core.Timeline;
  private linhaDoPulo?: gsap.core.Timeline;

  constructor(raiz: SVGSVGElement, ficha: FichaDePersonagem, prefixo = ficha.codigo) {
    this.raiz = raiz;
    this.ficha = ficha;
    if (!raiz.hasAttribute('viewBox')) {
      raiz.setAttribute('viewBox', `0 0 ${LARGURA_DA_CENA} ${ALTURA_DA_CENA}`);
    }
    raiz.innerHTML = montarMarcacaoDoPersonagem(ficha, prefixo);
    this.expressoes = resolverExpressoes(ficha);

    const [ombroEsquerdo, ombroDireito] = ficha.bracos.ombros;
    this.bracos = {
      esquerdo: this.criarEstadoDoBraco('esquerdo', { x: ombroEsquerdo, y: ALTURA_DO_OMBRO, lado: 1 }, { ombro: 8, cotovelo: -4 }),
      direito: this.criarEstadoDoBraco('direito', { x: ombroDireito, y: ALTURA_DO_OMBRO, lado: -1 }, { ombro: -8, cotovelo: 4 }),
    };
    this.aplicarBraco('esquerdo');
    this.aplicarBraco('direito');

    gsap.set(this.parte('cabeca'), { transformOrigin: '50% 95%' });
    gsap.set(this.parte('corpo'), { transformOrigin: '50% 100%' });
    gsap.set(
      [this.parte('olho-esquerdo'), this.parte('olho-direito'), this.parte('sobrancelha-esquerda'),
        this.parte('sobrancelha-direita'), this.parte('efeito-duvida'), this.parte('efeito-espanto')],
      { transformOrigin: '50% 50%' },
    );
    gsap.set(this.partes('palpebra'), { transformOrigin: '50% 0%', scaleY: 0 });
    gsap.to(this.parte('tronco-superior'), { y: -2.5, duration: 1.6 + Math.random() * 0.4, repeat: -1, yoyo: true, ease: 'sine.inOut' });

    this.definirExpressao('neutra');
    this.temporizadorDaPiscada = setTimeout(() => this.piscar(), 1200 + Math.random() * 1500);
  }

  get expressao(): NomeDaExpressao {
    return this.expressaoAtual;
  }

  definirExpressao(nome: NomeDaExpressao): void {
    if (this.destruido) return;
    const expressao = this.expressoes[nome];
    this.expressaoAtual = nome;

    gsap.to(this.parte('sobrancelha-esquerda'), { y: expressao.sobrancelhaEsquerda.y, rotation: expressao.sobrancelhaEsquerda.rotacao, duration: 0.3, ease: 'power2.out' });
    gsap.to(this.parte('sobrancelha-direita'), { y: expressao.sobrancelhaDireita.y, rotation: expressao.sobrancelhaDireita.rotacao, duration: 0.3, ease: 'power2.out' });
    gsap.to([this.parte('olho-esquerdo'), this.parte('olho-direito')], { scale: expressao.escalaDosOlhos, duration: 0.3, ease: 'back.out(2)' });
    gsap.to(this.partes('palpebra'), { scaleY: expressao.palpebra, duration: 0.25 });
    gsap.to(this.parte('cabeca'), { rotation: expressao.inclinacao, duration: 0.4, ease: 'power2.out' });
    const [olharX, olharY] = expressao.olhar ?? this.olharPadrao;
    gsap.to(this.partes('pupila'), { x: olharX, y: olharY, duration: 0.3, overwrite: 'auto' });
    gsap.to(this.parte('dedo'), { opacity: expressao.gesto === 'queixo' ? 1 : 0, duration: 0.15 });
    if (!this.falando) {
      this.mostrarBoca(expressao.boca);
    }
    this.posicionarBracos(expressao);
    this.mostrarEfeito(expressao);
  }

  /** Olhar usado quando a expressão não define um (ex.: um personagem olhando para o outro no palco). */
  definirOlharPadrao(olhar: [number, number]): void {
    if (this.destruido) return;
    this.olharPadrao = olhar;
    this.definirExpressao(this.expressaoAtual);
  }

  mostrarBoca(forma: FormaDaBoca | `visema-${Visema}`): void {
    if (this.destruido) return;
    this.raiz.querySelectorAll<SVGElement>('[data-boca]').forEach(elemento => {
      elemento.style.opacity = elemento.getAttribute('data-boca') === forma ? '1' : '0';
    });
  }

  animarPalavra(palavra: string, segundosPorLetra: number): void {
    if (this.destruido) return;
    this.linhaDaPalavra?.kill();
    const linha = gsap.timeline();
    for (const mudanca of sequenciaDeVisemas(palavra, segundosPorLetra)) {
      linha.call(() => this.mostrarBoca(`visema-${mudanca.visema}`), [], mudanca.tempo);
    }
    this.linhaDaPalavra = linha;
  }

  comecarAFalar(): void {
    if (this.destruido) return;
    this.pararGesto();
    this.falando = true;
    const gesto = this.expressoes[this.expressaoAtual].gesto;
    const lado = this.bracoQueGesticula;
    if (gesto === 'rosto' || (gesto === 'queixo' && lado === 'esquerdo')) {
      return;
    }
    const braco = this.bracos[lado];
    const sentido = lado === 'direito' ? 1 : -1;
    const ida = calcularPoseDoBraco(braco.ombroNoSvg, { x: braco.ombroNoSvg.x + 44 * sentido, y: 312 }, false);
    const volta = calcularPoseDoBraco(braco.ombroNoSvg, { x: braco.ombroNoSvg.x + 52 * sentido, y: 290 }, false);
    this.linhaDoGesto = gsap.timeline({ repeat: -1, yoyo: true })
      .to(braco, { ombro: ida.ombro, cotovelo: ida.cotovelo, duration: 0.45, ease: 'sine.inOut', onUpdate: () => this.aplicarBraco(lado) })
      .to(braco, { ombro: volta.ombro, cotovelo: volta.cotovelo, duration: 0.45, ease: 'sine.inOut', onUpdate: () => this.aplicarBraco(lado) });
  }

  pararDeFalar(): void {
    if (this.destruido) return;
    this.falando = false;
    this.linhaDaPalavra?.kill();
    this.linhaDaPalavra = undefined;
    this.pararGesto();
    this.definirExpressao(this.expressaoAtual);
  }

  comemorar(): void {
    if (this.destruido) return;
    this.linhaDoPulo?.kill();
    this.pararGesto();
    this.definirExpressao('feliz');
    this.lancarConfete();
    const { esquerdo, direito } = this.bracos;
    this.moverBracoPara('esquerdo', { x: esquerdo.ombroNoSvg.x - 36, y: 166 }, false, 0.25, 'back.out(2)');
    this.moverBracoPara('direito', { x: direito.ombroNoSvg.x + 36, y: 166 }, false, 0.25, 'back.out(2)');
    const corpo = this.parte('corpo');
    this.linhaDoPulo = gsap.timeline()
      .to(corpo, { scaleY: 0.92, scaleX: 1.05, duration: 0.1 })
      .to(corpo, { y: -30, scaleY: 1.03, scaleX: 0.98, duration: 0.24, ease: 'power2.out' })
      .to(corpo, { y: 0, scaleY: 1, scaleX: 1, duration: 0.24, ease: 'power2.in' })
      .to(corpo, { scaleY: 0.95, scaleX: 1.03, duration: 0.07 })
      .to(corpo, { scaleY: 1, scaleX: 1, duration: 0.35, ease: 'elastic.out(1, .4)' })
      .call(() => { if (this.expressaoAtual === 'feliz') this.definirExpressao('feliz'); });
  }

  /** Ergue a mão do `lado` ao lado da cabeça, balança o antebraço algumas vezes e volta à pose da expressão. */
  acenar(lado: Lado = this.bracoQueGesticula): void {
    if (this.destruido || this.falando) return;
    this.pararGesto();
    const braco = this.bracos[lado];
    const sentido = lado === 'direito' ? 1 : -1;
    const erguido = calcularPoseDoBraco(braco.ombroNoSvg, { x: braco.ombroNoSvg.x + 68 * sentido, y: 170 }, false);
    const aplicar = () => this.aplicarBraco(lado);
    this.linhaDoGesto = gsap.timeline({
      onComplete: () => {
        this.linhaDoGesto = undefined;
        this.posicionarBracos(this.expressoes[this.expressaoAtual]);
      },
    })
      .to(braco, { ombro: erguido.ombro, cotovelo: erguido.cotovelo, duration: 0.35, ease: 'back.out(1.6)', onUpdate: aplicar })
      .to(braco, { cotovelo: erguido.cotovelo - 26 * sentido, duration: 0.2, ease: 'sine.inOut', repeat: 5, yoyo: true, onUpdate: aplicar });
  }

  lamentar(): void {
    if (this.destruido) return;
    this.definirExpressao('triste');
    gsap.to(this.parte('cabeca'), { keyframes: { x: [0, -7, 7, -5, 5, 0] }, duration: 0.55, ease: 'none' });
  }

  destruir(): void {
    this.destruido = true;
    clearTimeout(this.temporizadorDaPiscada);
    this.linhaDaPalavra?.kill();
    this.linhaDoGesto?.kill();
    this.linhaDoPulo?.kill();
    gsap.killTweensOf([this.bracos.esquerdo, this.bracos.direito]);
    gsap.killTweensOf(this.raiz.querySelectorAll('*'));
    this.raiz.innerHTML = '';
  }

  private criarEstadoDoBraco(lado: Lado, ombroNoSvg: Ombro, repouso: PoseDoBraco): EstadoDoBraco {
    return {
      ...repouso,
      ombroNoSvg,
      repouso,
      elementoDoBraco: this.parte(`braco-${lado}`) as SVGGElement,
      elementoDoAntebraco: this.parte(`antebraco-${lado}`) as SVGGElement,
    };
  }

  private parte(nome: string): Element {
    const elemento = this.raiz.querySelector(`[data-parte="${nome}"]`);
    if (!elemento) {
      throw new Error(`Peça "${nome}" não encontrada no personagem ${this.ficha.codigo}.`);
    }
    return elemento;
  }

  private partes(nome: string): NodeListOf<Element> {
    return this.raiz.querySelectorAll(`[data-parte="${nome}"]`);
  }

  private aplicarBraco(lado: Lado): void {
    const braco = this.bracos[lado];
    const { x, y } = braco.ombroNoSvg;
    braco.elementoDoBraco.setAttribute('transform', `rotate(${braco.ombro} ${x} ${y})`);
    braco.elementoDoAntebraco.setAttribute('transform', `rotate(${braco.cotovelo} ${x} ${y + COMPRIMENTO_DO_BRACO})`);
  }

  private moverBraco(lado: Lado, pose: PoseDoBraco, duracao = 0.35, suavizacao = 'power2.out'): void {
    gsap.to(this.bracos[lado], {
      ombro: pose.ombro,
      cotovelo: pose.cotovelo,
      duration: duracao,
      ease: suavizacao,
      overwrite: true,
      onUpdate: () => this.aplicarBraco(lado),
    });
  }

  private moverBracoPara(lado: Lado, alvo: Ponto, cotoveloParaDentro: boolean, duracao: number, suavizacao: string): void {
    this.moverBraco(lado, calcularPoseDoBraco(this.bracos[lado].ombroNoSvg, alvo, cotoveloParaDentro), duracao, suavizacao);
  }

  /** Encerra a linha do gesto de fala, se houver uma em andamento. */
  private pararGesto(): void {
    this.linhaDoGesto?.kill();
    this.linhaDoGesto = undefined;
  }

  private posicionarBracos(expressao: Expressao): void {
    const gesticulando = (lado: Lado) => this.falando && this.linhaDoGesto !== undefined && this.bracoQueGesticula === lado;
    if (expressao.gesto === 'queixo') {
      if (this.bracoQueGesticula === 'esquerdo') this.pararGesto();
      this.moverBracoPara('esquerdo', { x: 168, y: 238 }, true, 0.4, 'back.out(1.4)');
      if (!gesticulando('direito')) this.moverBraco('direito', this.bracos.direito.repouso, 0.4, 'power2.inOut');
    } else if (expressao.gesto === 'rosto') {
      this.pararGesto();
      this.moverBracoPara('esquerdo', { x: 142, y: 206 }, false, 0.4, 'back.out(1.6)');
      this.moverBracoPara('direito', { x: 218, y: 206 }, false, 0.4, 'back.out(1.6)');
    } else {
      for (const lado of ['esquerdo', 'direito'] as const) {
        if (!gesticulando(lado)) this.moverBraco(lado, this.bracos[lado].repouso, 0.4, 'power2.inOut');
      }
    }
  }

  private mostrarEfeito(expressao: Expressao): void {
    if (expressao.efeito === this.efeitoMostrado) {
      return;
    }
    for (const [parte, efeito] of [['efeito-duvida', 'duvida'], ['efeito-espanto', 'espanto']] as const) {
      const elemento = this.parte(parte);
      if (expressao.efeito === efeito) {
        gsap.fromTo(elemento, { opacity: 0, scale: 0.4 }, { opacity: 1, scale: 1, duration: 0.35, ease: 'back.out(3)' });
      } else {
        gsap.to(elemento, { opacity: 0, duration: 0.15 });
      }
    }
    this.efeitoMostrado = expressao.efeito;
  }

  private lancarConfete(): void {
    const camada = this.parte('confete');
    CORES_DO_CONFETE.concat(CORES_DO_CONFETE, CORES_DO_CONFETE).forEach((cor, indice, todas) => {
      const ponto = document.createElementNS('http://www.w3.org/2000/svg', 'circle');
      ponto.setAttribute('cx', '180');
      ponto.setAttribute('cy', '130');
      ponto.setAttribute('r', String(3 + Math.random() * 4));
      ponto.setAttribute('fill', cor);
      camada.append(ponto);
      const angulo = (indice / todas.length) * Math.PI * 2;
      const alcance = 90 + Math.random() * 40;
      gsap.fromTo(ponto, { x: 0, y: 0, opacity: 1 }, {
        x: Math.cos(angulo) * alcance, y: Math.sin(angulo) * alcance, opacity: 0,
        duration: 0.85, ease: 'power2.out', onComplete: () => ponto.remove(),
      });
    });
  }

  private piscar(): void {
    if (this.destruido) {
      return;
    }
    const abertura = this.expressoes[this.expressaoAtual].palpebra;
    gsap.timeline()
      .to(this.partes('palpebra'), { scaleY: 1, duration: 0.07 })
      .to(this.partes('palpebra'), { scaleY: abertura, duration: 0.09 });
    this.temporizadorDaPiscada = setTimeout(() => this.piscar(), 1800 + Math.random() * 3200);
  }
}
