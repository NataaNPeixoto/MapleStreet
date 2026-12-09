import { ajudaCompleta } from '../api/ajuda';
import { obterInicio, registrarTentativa } from '../api/cliente';
import type { Ajuda, Emocao, Fala, Historia, RespostaEnviada } from '../api/tipos';
import { rotuloDoDegrau } from '../util/degraus';
import { escaparHtml } from '../util/html';
import { ICONES } from '../util/icones';
import { montarAvisoDeRejogar } from './aviso';
import { montarDefinicoesDaRua } from '../rua/predios';
import { montarElencoAnimado } from '../telas/elenco-animado';
import { formatarRelogio } from '../visual/hora';
import { montarAbertura, montarFala, montarInteracao, montarNarracao, type InteracaoMontada, type LadoDaFala } from './elementos';
import { Narrador } from './fala';
import { ehInteracao, MotorDaHistoria, textoDaFala, type Interacao } from './motor';
import { Palco } from './palco';
import { PrecargaDeAudios } from './precarga';
import { elencoDaHistoria } from './elenco';
import { montarResumo, type DadosDoResumo } from './resumo';
import { tocarSomDeAcerto, tocarSomDeErro } from './sons';

type EstadoDoRodape = 'neutro' | 'acertou' | 'errou';

/** Cliques no botão principal logo depois de ele mudar de papel são ignorados (ex.: o 2º clique de um duplo clique em "Verificar" pularia o resultado). */
const MS_DE_PROTECAO_DO_BOTAO = 350;

export interface OpcoesDaTela {
  /** Aberta pelo tema (não pelo Histórico): avisa antes de começar se a história já foi jogada. */
  avisarSeJaJogada?: boolean;
  /** Embaralha as opções das interações (a página passa `Math.random`; sem ele, a ordem do conteúdo). */
  sorteio?: () => number;
}

/** A tela de uma história: palco, histórico de falas e rodapé, conduzidos pelo motor. */
export class TelaDaHistoria {
  private readonly historia: Historia;
  private readonly motor: MotorDaHistoria;
  private readonly precarga = new PrecargaDeAudios();
  private readonly narrador = new Narrador(this.precarga);
  private readonly palco: Palco;
  private readonly historico: HTMLElement;
  private readonly rodape: HTMLElement;
  private readonly mensagem: HTMLElement;
  private readonly botaoPrincipal: HTMLButtonElement;
  private readonly rotuloDoPrincipal: HTMLElement;
  private readonly barraDeProgresso: HTMLElement;
  private readonly progresso: HTMLElement;
  private readonly traducao: HTMLElement;
  private lento = false;
  private aoClicarNoPrincipal: () => void = () => {};
  private falaAtual?: HTMLElement;
  private momentoDaUltimaTroca = 0;
  private falasEmAndamento = 0;
  private aoSilenciar: (() => void)[] = [];
  private iniciadaEm?: Date;
  private resumoAtual?: HTMLElement;
  private readonly raiz: HTMLElement;
  private readonly opcoes: OpcoesDaTela;
  private avisoAberto = false;
  private resumoAberto = false;
  /**
   * A ajuda do nível da história (ADR 018 e 019): tradução escondida ou só no resumo, Devagar só depois de ouvir,
   * escuta da frase ou da fala inteira, narração em inglês. Sem `ajuda` (resposta antiga), a ajuda de sempre (A2).
   */
  private readonly ajuda: Required<Ajuda>;
  private readonly botaoDevagar: HTMLButtonElement;
  /** Com `devagarSoDepoisDeOuvir`: o Devagar fica travado até a fala (ou o áudio da escuta) tocar uma vez. */
  private devagarTravado = false;

  constructor(raiz: HTMLElement, historia: Historia, opcoes: OpcoesDaTela = {}) {
    // O Palco mede os pontos de giro dos personagens a partir do SVG já renderizado:
    // a raiz precisa estar anexada e visível no documento antes de montá-lo.
    if (!raiz.isConnected) {
      throw new Error('A raiz da tela da história precisa estar anexada ao documento antes de montar o palco.');
    }
    // Uma história guardada com um falante que saiu do tema continua jogável (ADR 020).
    this.historia = elencoDaHistoria(historia);
    this.raiz = raiz;
    this.opcoes = opcoes;
    this.ajuda = ajudaCompleta(historia.ajuda);
    this.motor = new MotorDaHistoria(historia.conteudo, opcoes.sorteio);
    raiz.classList.add('tela-historia');
    raiz.innerHTML = `
      <header class="barra-superior">
        <a class="botao-sair" href="/" aria-label="Sair da história e voltar pra rua">${ICONES.x}</a>
        <div class="barra-meio">
          <p class="barra-lugar"><b>${escaparHtml(historia.tema.nome)}</b> · ${escaparHtml(rotuloDoDegrau(historia.degrau, historia.tema.totalDeDegraus))}</p>
          <div class="progresso" role="progressbar" aria-label="Progresso da história" aria-valuemin="0" aria-valuemax="100" aria-valuenow="0"><i></i></div>
        </div>
        <button type="button" class="botao-devagar" aria-pressed="false">${ICONES.devagar}Devagar</button>
        <span class="sr-only" id="dica-devagar">Ouça a fala uma vez para liberar o Devagar.</span>
      </header>
      <section class="palco" aria-label="Cena: ${escaparHtml(descreverCena(this.historia))}"></section>
      <main class="historico" aria-live="polite"></main>
      <footer class="rodape">
        <div class="rodape-mensagem" role="status"></div>
        <button type="button" class="botao botao-principal"><span class="rotulo-principal">Começar</span><span class="seta-circ" aria-hidden="true">${ICONES.seta}</span></button>
      </footer>
      <div class="traducao" role="tooltip"></div>
      ${montarDefinicoesDaRua()}`;

    this.historico = raiz.querySelector('.historico')!;
    this.rodape = raiz.querySelector('.rodape')!;
    this.mensagem = raiz.querySelector('.rodape-mensagem')!;
    this.botaoPrincipal = raiz.querySelector('.botao-principal')!;
    this.rotuloDoPrincipal = raiz.querySelector('.rotulo-principal')!;
    this.progresso = raiz.querySelector('.progresso')!;
    this.barraDeProgresso = this.progresso.querySelector('i')!;
    this.traducao = raiz.querySelector('.traducao')!;
    this.palco = new Palco(raiz.querySelector('.palco')!, this.historia.personagens, this.historia.tema.codigo);

    this.botaoPrincipal.addEventListener('click', () => {
      if (this.botaoPrincipal.disabled || performance.now() - this.momentoDaUltimaTroca < MS_DE_PROTECAO_DO_BOTAO) return;
      this.aoClicarNoPrincipal();
    });
    this.botaoDevagar = raiz.querySelector<HTMLButtonElement>('.botao-devagar')!;
    this.botaoDevagar.addEventListener('click', () => {
      if (this.devagarTravado) return;
      this.lento = !this.lento;
      this.botaoDevagar.setAttribute('aria-pressed', String(this.lento));
    });
    this.travarDevagar();
    // Enter aciona o botão principal (inclusive de dentro do campo do "Completar"); botões e links mantêm o próprio Enter.
    // Página de uma tela só: os ouvintes em `document` vivem tanto quanto a página.
    document.addEventListener('keydown', evento => {
      const alvo = document.activeElement?.tagName;
      if (this.avisoAberto || this.resumoAberto || evento.key !== 'Enter' || evento.repeat || alvo === 'BUTTON' || alvo === 'A' || this.botaoPrincipal.disabled) return;
      evento.preventDefault();
      this.botaoPrincipal.click();
    });
    this.ligarTraducao();
  }

  iniciar(): void {
    this.precarregarAudios();
    this.historico.append(montarAbertura(this.historia.conteudo.tituloPt, this.historia.tema.nome, this.historia.nivel?.bairro, this.ajuda));
    this.definirRodape('neutro', 'Começar', true);
    this.aoClicarNoPrincipal = () => this.proximo();
    this.atualizarProgresso();
    if (this.opcoes.avisarSeJaJogada && this.historia.jaJogada) this.mostrarAvisoDeRejogar();
  }

  /**
   * Antes de começar uma história já jogada: diálogo modal com "Jogar de novo" (fecha e segue para o Começar)
   * e "Voltar à rua". Enquanto aberto, o resto da tela fica `inert` (fora do foco e dos cliques); Esc = jogar de novo.
   */
  private mostrarAvisoDeRejogar(): void {
    const aviso = montarAvisoDeRejogar(this.historia);
    const fundo = [...this.raiz.children] as HTMLElement[];
    fundo.forEach(elemento => { elemento.inert = true; });
    this.avisoAberto = true;
    const fechar = () => {
      document.removeEventListener('keydown', aoTeclar);
      aviso.remove();
      fundo.forEach(elemento => { elemento.inert = false; });
      this.avisoAberto = false;
      this.momentoDaUltimaTroca = performance.now();
      this.botaoPrincipal.focus();
    };
    const aoTeclar = (evento: KeyboardEvent) => {
      if (evento.key !== 'Escape') return;
      evento.preventDefault();
      fechar();
    };
    aviso.querySelector('.aviso-rejogar-jogar')!.addEventListener('click', fechar);
    document.addEventListener('keydown', aoTeclar);
    this.raiz.append(aviso);
    aviso.querySelector<HTMLButtonElement>('.aviso-rejogar-jogar')!.focus();
  }

  private proximo(): void {
    if (!this.motor.comecou) {
      this.iniciadaEm = new Date();
    }
    const passo = this.motor.avancar();
    this.atualizarProgresso();
    if (!passo) {
      this.finalizar();
      return;
    }
    if (passo.tipo === 'narracao') {
      this.adicionar(montarNarracao(passo.texto, this.ajuda.narracaoEmIngles));
      this.definirRodape('neutro', 'Continuar', true);
      this.aoClicarNoPrincipal = () => this.proximo();
    } else if (passo.tipo === 'fala') {
      this.definirRodape('neutro', 'Continuar', false);
      this.aoClicarNoPrincipal = () => this.proximo();
      void this.encenar(passo).then(() => this.quandoSilenciar()).then(() => {
        if (this.motor.passoAtual === passo) this.botaoPrincipal.disabled = false;
      });
    } else if (ehInteracao(passo)) {
      this.mostrarInteracao(passo);
    }
  }

  /** Mostra a fala no histórico e a faz ser dita no palco. O botão de ouvir repete a fala. */
  private encenar(fala: Fala): Promise<void> {
    const participante = this.historia.personagens.find(p => p.codigo === fala.falante);
    const lado: LadoDaFala = participante?.protagonista ? 'esquerda' : 'direita';
    const montada = montarFala(fala, participante?.nome ?? fala.falante, lado, {
      traducaoEscondida: this.ajuda.traducaoEscondida, traducaoSoNoResumo: this.ajuda.traducaoSoNoResumo,
    });
    const dizer = () => this.falar(fala.falante, textoDaFala(fala), fala.emocao, montada.marcarPalavraDita);
    montada.botaoOuvir.addEventListener('click', () => void dizer());
    this.falaAtual?.classList.remove('fala-atual');
    montada.elemento.classList.add('fala-atual');
    this.falaAtual = montada.elemento;
    this.adicionar(montada.elemento);
    // Fala nova: o Devagar (se a ajuda pedir) volta a travar até ela tocar uma vez inteira.
    this.travarDevagar();
    return dizer().then(() => this.destravarDevagar());
  }

  /** Trava o Devagar (só com `devagarSoDepoisDeOuvir`): o botão fica `aria-disabled` e a fala toca na velocidade normal. */
  private travarDevagar(): void {
    if (!this.ajuda.devagarSoDepoisDeOuvir) return;
    this.devagarTravado = true;
    this.botaoDevagar.setAttribute('aria-disabled', 'true');
    this.botaoDevagar.setAttribute('aria-describedby', 'dica-devagar');
    this.botaoDevagar.title = 'Ouça a fala uma vez para liberar o Devagar';
  }

  private destravarDevagar(): void {
    if (!this.devagarTravado) return;
    this.devagarTravado = false;
    this.botaoDevagar.removeAttribute('aria-disabled');
    this.botaoDevagar.removeAttribute('aria-describedby');
    this.botaoDevagar.removeAttribute('title');
  }

  private async falar(codigo: string, texto: string, emocao?: Emocao, aoMudarDePalavra?: (posicao: number) => void): Promise<void> {
    const personagem = this.palco.personagem(codigo);
    if (emocao) personagem.definirExpressao(emocao);
    this.palco.marcarFalante(codigo);
    this.falasEmAndamento++;
    try {
      await this.narrador.falar(personagem, texto, { lento: this.lento && !this.devagarTravado, codigoDoFalante: codigo, aoMudarDePalavra });
    } finally {
      // Uma fala interrompida por outra (ex.: "ouvir de novo") termina depois que a nova já começou:
      // só desmarca o falante e avisa o silêncio quando nenhuma fala segue em andamento.
      this.falasEmAndamento--;
      if (this.falasEmAndamento === 0) {
        this.palco.marcarFalante(null);
        const avisar = this.aoSilenciar;
        this.aoSilenciar = [];
        avisar.forEach(aviso => aviso());
      }
    }
  }

  /** Pede ao servidor, em fila e na ordem da história, os áudios de todas as falas (velocidade normal; o "Devagar" é gerado sob demanda). */
  private precarregarAudios(): void {
    for (const passo of this.historia.conteudo.passos) {
      if (passo.tipo === 'fala') {
        this.precarga.enfileirar(textoDaFala(passo), passo.falante, false);
      } else if (passo.tipo === 'suaVez' || passo.tipo === 'completar') {
        this.precarga.enfileirar(textoDaFala(passo.falaSeguinte), passo.falaSeguinte.falante, false);
      } else if (passo.tipo === 'escuta') {
        this.precarga.enfileirar(passo.audio, passo.falante, false);
      }
    }
  }

  /** Resolve quando nenhuma fala está em andamento: o "Continuar" não libera enquanto o "ouvir de novo" de outra fala toca por cima da atual. */
  private quandoSilenciar(): Promise<void> {
    return this.falasEmAndamento === 0 ? Promise.resolve() : new Promise(resolver => this.aoSilenciar.push(resolver));
  }

  private mostrarInteracao(interacao: Interacao): void {
    this.definirRodape('neutro', 'Verificar', false);
    // Na escuta, o Devagar (se a ajuda pedir) espera o áudio tocar uma vez.
    if (interacao.tipo === 'escuta') this.travarDevagar();
    const ouvir = interacao.tipo === 'escuta'
      ? () => { void this.falar(interacao.falante, interacao.audio).then(() => this.destravarDevagar()); }
      : undefined;
    const montada: InteracaoMontada = montarInteracao(
      interacao,
      () => { this.botaoPrincipal.disabled = montada.obterResposta() === null; },
      ouvir,
      this.ajuda,
    );
    this.adicionar(montada.elemento);
    montada.focar();
    if (ouvir) setTimeout(ouvir, 300);
    this.aoClicarNoPrincipal = () => this.verificar(interacao, montada);
  }

  private verificar(interacao: Interacao, montada: InteracaoMontada): void {
    const resposta = montada.obterResposta();
    if (!resposta) return;
    const resultado = this.motor.responder(resposta);
    montada.mostrarResultado(resultado, resposta);
    if (resultado.correta) {
      this.palco.protagonista.comemorar();
      tocarSomDeAcerto();
    } else {
      this.palco.protagonista.lamentar();
      tocarSomDeErro();
    }
    this.definirRodape(
      resultado.correta ? 'acertou' : 'errou',
      'Continuar',
      false,
      resultado.correta ? 'Muito bem!' : 'Quase!',
      resultado.correta ? 'Essa ficou certinha.' : `Resposta certa: “${resultado.respostaCerta}” — essa volta nas próximas histórias.`,
    );
    this.aoClicarNoPrincipal = () => this.proximo();
    const liberarContinuar = () => {
      if (this.motor.passoAtual === interacao) this.botaoPrincipal.disabled = false;
    };
    const seguinte = resultado.falaSeguinte;
    if (seguinte) {
      setTimeout(() => {
        void this.encenar(seguinte).then(() => this.quandoSilenciar()).then(liberarContinuar);
      }, 700);
    } else {
      // Sem fala seguinte, o "Continuar" ainda espera o que estiver tocando (ex.: o áudio da escuta) terminar.
      void this.quandoSilenciar().then(liberarContinuar);
    }
  }

  private finalizar(): void {
    this.palco.protagonista.comemorar();
    void this.salvarTentativa();
  }

  /** Confere de novo no servidor o que vale para o progresso; o "Tentar de novo" do resumo chama este mesmo método. */
  private async salvarTentativa(): Promise<void> {
    this.definirRodape('neutro', 'Salvando…', false);
    const respostas: RespostaEnviada[] = this.motor.respostas.map(resposta => ({
      indiceDoPasso: resposta.indiceDoPasso,
      opcao: resposta.resposta.tipo === 'opcao' ? this.motor.indiceOriginal(resposta.indiceDoPasso, resposta.resposta.indice) : null,
      texto: resposta.resposta.tipo === 'texto' ? resposta.resposta.valor : null,
    }));
    const hora = formatarRelogio(new Date());

    try {
      const resultado = await registrarTentativa(this.historia.id, {
        iniciadaEm: (this.iniciadaEm ?? new Date()).toISOString(),
        respostas,
      });
      // O cartão fidelidade usa o XP total da conta, se a tela inicial responder; senão, só o XP desta história.
      const xpTotal = await Promise.resolve().then(() => obterInicio()).then(inicio => inicio.xpTotal, () => null);
      this.definirRodape('acertou', 'Voltar ao início', true, 'História concluída!');
      this.aoClicarNoPrincipal = () => { window.location.href = '/'; };
      this.mostrarResumo({
        historia: this.historia, acertos: resultado.acertos, total: resultado.totalDeInteracoes,
        termosErrados: resultado.termosErrados, xpGanho: resultado.xpGanho, xpTotal, hora,
        avanco: { degrauConcluido: resultado.degrauConcluido, proximoDegrau: resultado.proximoDegrau, lugarConcluido: resultado.lugarConcluido },
      });
    } catch {
      this.definirRodape('errou', 'Tentar de novo', true, 'Não foi possível salvar o resultado.');
      this.aoClicarNoPrincipal = () => void this.salvarTentativa();
      this.mostrarResumo(
        { historia: this.historia, acertos: this.motor.acertos, total: this.motor.totalDeInteracoes, termosErrados: this.motor.termosErrados, hora },
        () => void this.salvarTentativa(),
      );
    }
  }

  /**
   * Mostra o resumo por cima da tela (a página continua sem rolar; o resumo rola por dentro), deixando o resto
   * `inert`. Troca um resumo anterior sem duplicar (a tentativa pode ser salva mais de uma vez em "Tentar de novo").
   */
  private mostrarResumo(dados: DadosDoResumo, aoTentarDeNovo?: () => void): void {
    this.resumoAtual?.remove();
    const resumo = montarResumo(dados, aoTentarDeNovo && (() => {
      const botao = resumo.querySelector<HTMLButtonElement>('.resumo-tentar');
      if (botao?.getAttribute('aria-disabled') === 'true') return;
      botao?.setAttribute('aria-disabled', 'true');
      botao?.replaceChildren('Salvando…');
      aoTentarDeNovo();
    }));
    this.resumoAtual = resumo;
    [...this.raiz.children].forEach(elemento => { (elemento as HTMLElement).inert = true; });
    this.resumoAberto = true;
    this.raiz.append(resumo);
    resumo.querySelector<HTMLElement>('#resumo-titulo')?.focus({ preventScroll: true });
    const dupla = montarElencoAnimado(resumo);
    dupla.forEach(({ personagem }) => personagem.definirExpressao('feliz'));
    dupla.at(-1)?.acenarDepoisDe(900);
  }

  /** O rodapé (a "bandeja"): estado de cor, rótulo do botão principal e a mensagem — título e, opcional, um detalhe. */
  private definirRodape(estado: EstadoDoRodape, rotulo: string, habilitado: boolean, titulo = '', texto = ''): void {
    this.rodape.className = estado === 'neutro' ? 'rodape' : `rodape rodape-${estado}`;
    this.rotuloDoPrincipal.textContent = rotulo;
    this.botaoPrincipal.disabled = !habilitado;
    this.mensagem.replaceChildren();
    if (titulo) {
      const forte = document.createElement('strong');
      forte.textContent = titulo;
      this.mensagem.append(forte);
      if (texto) {
        const detalhe = document.createElement('span');
        detalhe.textContent = texto;
        this.mensagem.append(detalhe);
      }
    }
    this.momentoDaUltimaTroca = performance.now();
    // A mensagem pode mudar a altura do rodapé (no celular ela ocupa uma linha própria) e encolher o histórico.
    this.rolarParaOFim();
  }

  private adicionar(elemento: HTMLElement): void {
    this.historico.append(elemento);
    this.rolarParaOFim();
  }

  private rolarParaOFim(): void {
    requestAnimationFrame(() => { this.historico.scrollTop = this.historico.scrollHeight; });
  }

  private atualizarProgresso(): void {
    const porcentagem = Math.round(this.motor.progresso * 100);
    this.barraDeProgresso.style.width = `${porcentagem}%`;
    this.progresso.setAttribute('aria-valuenow', String(porcentagem));
  }

  /** Tradução do trecho ao passar o mouse (desktop) ou tocar (celular). */
  private ligarTraducao(): void {
    const mostrar = (trecho: HTMLElement) => {
      const area = trecho.getBoundingClientRect();
      this.traducao.textContent = trecho.dataset.traducao ?? '';
      // Mantém o balão inteiro dentro da tela, mesmo com traduções longas perto das bordas.
      const metade = this.traducao.offsetWidth / 2 + 8;
      this.traducao.style.left = `${Math.min(window.innerWidth - metade, Math.max(metade, area.left + area.width / 2))}px`;
      this.traducao.style.top = `${area.top}px`;
      this.traducao.classList.add('visivel');
    };
    const esconder = () => this.traducao.classList.remove('visivel');
    // Só os trechos com tradução (com a tradução escondida do B1, os trechos não têm `data-traducao`).
    const trechoDoEvento = (evento: Event) => (evento.target as HTMLElement).closest<HTMLElement>('.trecho[data-traducao]');
    this.historico.addEventListener('mouseover', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('mouseout', evento => { if (trechoDoEvento(evento)) esconder(); });
    this.historico.addEventListener('click', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('focusin', evento => { const trecho = trechoDoEvento(evento); if (trecho) mostrar(trecho); });
    this.historico.addEventListener('focusout', esconder);
    this.historico.addEventListener('scroll', esconder, { passive: true });
    document.addEventListener('pointerdown', evento => { if (!trechoDoEvento(evento)) esconder(); });
  }
}

/** "Café, com Noah e Marcus": o nome acessível do palco (o protagonista da história em primeiro). */
export function descreverCena(historia: Historia): string {
  const nomes = historia.personagens.map(personagem => personagem.nome);
  const juntos = nomes.length > 1 ? `${nomes.slice(0, -1).join(', ')} e ${nomes.at(-1)}` : (nomes[0] ?? '');
  return `${historia.tema.nome}, com ${juntos}`;
}
