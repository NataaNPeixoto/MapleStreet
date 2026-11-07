import type { FichaDePersonagem } from '../tipos';
import { grace } from './grace';
import { lia } from './lia';
import { marcus } from './marcus';
import { oliver } from './oliver';
import { priya } from './priya';
import { theo } from './theo';

export const ELENCO: FichaDePersonagem[] = [lia, oliver, grace, theo, priya, marcus];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
