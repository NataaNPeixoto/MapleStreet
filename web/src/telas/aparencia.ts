export interface AparenciaDoTema {
  sigla: string;
  cor: string;
}

const APARENCIAS: Record<string, AparenciaDoTema> = {
  cafe: { sigla: 'CAF', cor: '#5E8F4E' },
  restaurante: { sigla: 'RES', cor: '#C9572A' },
  saude: { sigla: 'SAÚ', cor: '#3E9E8E' },
  trabalho: { sigla: 'TRA', cor: '#4F7FCF' },
};

export function aparenciaDoTema(codigo: string): AparenciaDoTema {
  return APARENCIAS[codigo] ?? { sigla: codigo.slice(0, 3).toUpperCase(), cor: '#8E5BB5' };
}
