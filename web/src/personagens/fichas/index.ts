import type { FichaDePersonagem } from '../tipos';
import { bilheteiro } from './bilheteiro';
import { caixa } from './caixa';
import { chefe } from './chefe';
import { colega } from './colega';
import { enfermeira } from './enfermeira';
import { entrevistador } from './entrevistador';
import { farmaceutico } from './farmaceutico';
import { garcom } from './garcom';
import { grace } from './grace';
import { lia } from './lia';
import { marcus } from './marcus';
import { oliver } from './oliver';
import { priya } from './priya';
import { proprietario } from './proprietario';
import { recepcionista } from './recepcionista';
import { theo } from './theo';

/** Os seis personagens fixos, os figurantes da Maple Street (A2) e os da Maple Avenue (B1). */
export const ELENCO: FichaDePersonagem[] = [
  lia, oliver, grace, theo, priya, marcus,
  garcom, farmaceutico, colega, chefe, caixa, bilheteiro,
  recepcionista, entrevistador, enfermeira, proprietario,
];

export function obterFicha(codigo: string): FichaDePersonagem | undefined {
  return ELENCO.find(ficha => ficha.codigo === codigo);
}
