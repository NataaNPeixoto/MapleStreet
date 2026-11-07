let contexto: AudioContext | null = null;

function tocarNotas(frequencias: number[], forma: OscillatorType, duracao: number, volume: number): void {
  try {
    contexto ??= new AudioContext();
    if (contexto.state === 'suspended') {
      void contexto.resume();
    }
    frequencias.forEach((frequencia, indice) => {
      const oscilador = contexto!.createOscillator();
      const ganho = contexto!.createGain();
      const inicio = contexto!.currentTime + indice * 0.09;
      oscilador.type = forma;
      oscilador.frequency.value = frequencia;
      ganho.gain.setValueAtTime(0.0001, inicio);
      ganho.gain.exponentialRampToValueAtTime(volume, inicio + 0.02);
      ganho.gain.exponentialRampToValueAtTime(0.0001, inicio + duracao);
      oscilador.connect(ganho).connect(contexto!.destination);
      oscilador.start(inicio);
      oscilador.stop(inicio + duracao + 0.05);
    });
  } catch {
    // Sem áudio disponível (ex.: navegador bloqueou): o feedback visual basta.
  }
}

export function tocarSomDeAcerto(): void {
  tocarNotas([660, 880, 1320], 'sine', 0.28, 0.16);
}

export function tocarSomDeErro(): void {
  tocarNotas([220, 175], 'triangle', 0.22, 0.18);
}
