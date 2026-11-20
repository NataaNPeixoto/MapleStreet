import { prepararAudio, VozIndisponivelErro } from '../api/cliente';
import type { AudioPreparado } from '../api/tipos';

type PedirAudio = (texto: string, personagem: string, lento: boolean) => Promise<AudioPreparado>;

interface Pedido {
  chave: string;
  texto: string;
  personagem: string;
  lento: boolean;
  /** Pré-carga pura (ninguém está esperando): pode ser descartada se a voz estiver indisponível. */
  soPrecarga: boolean;
  resolver: (audio: AudioPreparado) => void;
  rejeitar: (erro: unknown) => void;
}

/** Depois de um 503, a pré-carga espera este tempo antes de voltar a pedir áudios ao servidor. */
const MS_DE_PAUSA_COM_A_VOZ_INDISPONIVEL = 10_000;

/**
 * Pede os áudios das falas ao servidor um por vez (ele sintetiza um por vez) e guarda as respostas.
 * `enfileirar` pré-carrega sem ninguém esperar; `obter` é para a fala que vai tocar agora e passa à frente da fila.
 */
export class PrecargaDeAudios {
  private readonly audios = new Map<string, Promise<AudioPreparado>>();
  private fila: Pedido[] = [];
  private ocupada = false;
  private pausadaAte = 0;

  constructor(
    private readonly pedir: PedirAudio = prepararAudio,
    private readonly agora: () => number = () => Date.now(),
  ) {}

  obter(texto: string, personagem: string, lento: boolean): Promise<AudioPreparado> {
    const chave = PrecargaDeAudios.chave(texto, personagem, lento);
    const enfileirado = this.fila.find(pedido => pedido.chave === chave);
    if (enfileirado) {
      // Já estava na fila de pré-carga: agora alguém espera por ele, então vai para a frente.
      this.fila = [enfileirado, ...this.fila.filter(pedido => pedido !== enfileirado)];
      enfileirado.soPrecarga = false;
    }
    return this.audios.get(chave) ?? this.criar(chave, texto, personagem, lento, false);
  }

  enfileirar(texto: string, personagem: string, lento: boolean): void {
    if (this.agora() < this.pausadaAte) return;
    const chave = PrecargaDeAudios.chave(texto, personagem, lento);
    if (this.audios.has(chave)) return;
    // Ninguém espera esta promessa: o erro já é tratado na fila e o próximo `obter` tenta de novo.
    this.criar(chave, texto, personagem, lento, true).catch(() => {});
  }

  private static chave(texto: string, personagem: string, lento: boolean): string {
    return `${personagem}|${lento ? 'lento' : 'normal'}|${texto}`;
  }

  private criar(chave: string, texto: string, personagem: string, lento: boolean, soPrecarga: boolean): Promise<AudioPreparado> {
    const promessa = new Promise<AudioPreparado>((resolver, rejeitar) => {
      const pedido: Pedido = { chave, texto, personagem, lento, soPrecarga, resolver, rejeitar };
      if (soPrecarga) this.fila.push(pedido);
      else this.fila.unshift(pedido);
    });
    this.audios.set(chave, promessa);
    void this.processar();
    return promessa;
  }

  private async processar(): Promise<void> {
    if (this.ocupada) return;
    this.ocupada = true;
    try {
      let pedido: Pedido | undefined;
      while ((pedido = this.fila.shift())) {
        try {
          pedido.resolver(await this.pedir(pedido.texto, pedido.personagem, pedido.lento));
        } catch (erro) {
          this.audios.delete(pedido.chave);
          pedido.rejeitar(erro);
          if (erro instanceof VozIndisponivelErro) this.pausar(erro);
        }
      }
    } finally {
      this.ocupada = false;
    }
  }

  /** A voz do servidor ainda não está pronta: descarta a pré-carga pendente (cada uma daria 503) e pausa a fila. */
  private pausar(erro: VozIndisponivelErro): void {
    this.pausadaAte = this.agora() + MS_DE_PAUSA_COM_A_VOZ_INDISPONIVEL;
    const descartados = this.fila.filter(pedido => pedido.soPrecarga);
    this.fila = this.fila.filter(pedido => !pedido.soPrecarga);
    for (const pedido of descartados) {
      this.audios.delete(pedido.chave);
      pedido.rejeitar(erro);
    }
  }
}
