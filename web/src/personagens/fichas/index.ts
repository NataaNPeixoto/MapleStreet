import type { FichaDePersonagem } from '../tipos';
import { bilheteiro } from './bilheteiro';
import { caixa } from './caixa';
import { chefe } from './chefe';
import { colega } from './colega';
import { farmaceutico } from './farmaceutico';
import { garcom } from './garcom';
import { grace } from './grace';
import { lia } from './lia';
import { marcus } from './marcus';
import { oliver } from './oliver';
import { priya } from './priya';
import { theo } from './theo';

/** Os seis personagens fixos e, depois deles, os figurantes de cada tema. */
export const ELENCO: FichaDePersonagem[] = [lia, oliver, grace, theo, priya, marcus, garcom, farmaceutico, colega, chefe, caixa, bilheteiro];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
